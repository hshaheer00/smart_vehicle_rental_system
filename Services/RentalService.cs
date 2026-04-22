using System;
using System.Collections.Generic;
using System.Linq;
using SmartVehicleRental.Data;
using SmartVehicleRental.Models;
using SmartVehicleRental.Utilities;
using SmartVehicleRental.Interfaces;

namespace SmartVehicleRental.Services
{
    public class RentalService
    {
        private readonly DataStore _db = DataStore.Instance;
        private readonly CustomerService _customerSvc;
        private readonly VehicleService  _vehicleSvc;

        public RentalService(CustomerService cs, VehicleService vs)
        {
            _customerSvc = cs;
            _vehicleSvc  = vs;
        }

        // ── Create Booking ────────────────────────────────────────────────────
        public Rental CreateRental(string customerId, string vehicleId, string employeeId,
                                    DateTime startDate, DateTime expectedReturn)
        {
            if (startDate >= expectedReturn)
                throw new ArgumentException("Return date must be after start date.");
            if (startDate < DateTime.Today)
                throw new ArgumentException("Start date cannot be in the past.");

            var customer = _customerSvc.GetById(customerId);
            var vehicle  = _vehicleSvc.GetById(vehicleId);

            if (!vehicle.IsAvailable())
                throw new InvalidOperationException($"Vehicle {vehicleId} is not available (Status: {vehicle.Status}).");

            if (HasOverlappingRental(vehicleId, startDate, expectedReturn))
                throw new InvalidOperationException("This vehicle has an overlapping reservation.");

            int days = (expectedReturn - startDate).Days;
            var rental = new Rental(IdGenerator.NewRentalId(), customerId, vehicleId,
                                    employeeId, startDate, expectedReturn);

            decimal baseCost = vehicle.CalculateRentalCost(days);
            decimal seasonal = baseCost * (rental.GetSeasonalMultiplier() - 1m);
            decimal discount = (baseCost + seasonal) * customer.GetDiscount();
            rental.BaseCost  = baseCost + seasonal;
            rental.TotalCost = rental.BaseCost - discount;

            vehicle.Status = VehicleStatus.Rented;
            vehicle.TotalRentals++;
            customer.RentalHistory.Add(rental.RentalId);

            _db.Rentals.Add(rental);
            _db.SaveAll();
            return rental;
        }

        // ── Return Vehicle ────────────────────────────────────────────────────
        public (Fine fine, decimal totalCharge) ReturnVehicle(string rentalId, DateTime actualReturn,
            bool fuelPenalty, bool requiresCleaning, DamageLevel damage)
        {
            var rental  = GetById(rentalId);
            var vehicle = _vehicleSvc.GetById(rental.VehicleId);

            if (rental.Status != RentalStatus.Active)
                throw new InvalidOperationException("This rental is not active.");

            rental.ActualReturnDate = actualReturn;
            rental.Status = rental.IsOverdue ? RentalStatus.Completed : RentalStatus.Completed;

            var fine = new Fine
            {
                FineId          = IdGenerator.NewFineId(),
                RentalId        = rentalId,
                DamageLevel     = damage,
                FuelPenalty     = fuelPenalty,
                RequiresCleaning = requiresCleaning
            };

            if (rental.OverdueDays > 0)
                fine.LateFine = vehicle.CalculateLateFine(rental.OverdueDays);

            if (fuelPenalty)
                fine.FuelCharge = vehicle.VehicleType == VehicleType.LuxuryCar ? 3000m :
                                  vehicle.VehicleType == VehicleType.Van        ? 2000m : 800m;

            if (requiresCleaning)
                fine.CleaningCharge = vehicle.CalculateCleaningCharge();

            if (damage != DamageLevel.None)
                fine.DamageCharge = vehicle.CalculateDamageCharge(damage);

            if (fine.TotalFine > 0)
            {
                rental.FineAmount = fine.TotalFine;
                _db.Fines.Add(fine);
            }

            vehicle.Status = VehicleStatus.Available;
            if (vehicle.NeedsMaintenance)
            {
                vehicle.Status = VehicleStatus.UnderMaintenance;
                Console.WriteLine($"\n  [!] Vehicle {vehicle.VehicleId} sent to maintenance (high rentals/mileage).");
            }

            decimal totalCharge = rental.TotalCost + fine.TotalFine;
            rental.Status = RentalStatus.Completed;
            _db.SaveAll();

            return (fine, totalCharge);
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        public Rental GetById(string id)
            => _db.Rentals.FirstOrDefault(r => r.RentalId.Equals(id, StringComparison.OrdinalIgnoreCase))
               ?? throw new KeyNotFoundException($"Rental '{id}' not found.");

        public List<Rental> GetAll() => _db.Rentals;

        public List<Rental> GetActive() => _db.Rentals.Where(r => r.Status == RentalStatus.Active).ToList();

        public List<Rental> GetOverdue()
            => _db.Rentals.Where(r => r.Status == RentalStatus.Active && r.IsOverdue).ToList();

        public bool HasOverlappingRental(string vehicleId, DateTime start, DateTime end)
        {
            return _db.Rentals.Any(r =>
                r.VehicleId == vehicleId &&
                r.Status == RentalStatus.Active &&
                start < r.ExpectedReturnDate &&
                end   > r.StartDate);
        }

        // ── Reservation ───────────────────────────────────────────────────────
        public Reservation CreateReservation(string customerId, string vehicleId,
                                              DateTime from, DateTime to)
        {
            var vehicle = _vehicleSvc.GetById(vehicleId);
            if (from < DateTime.Today)
                throw new ArgumentException("Reservation start cannot be in the past.");

            var res = new Reservation
            {
                ReservationId = IdGenerator.NewReservationId(),
                CustomerId    = customerId,
                VehicleId     = vehicleId,
                ReservedFrom  = from,
                ReservedTo    = to,
                IsConfirmed   = false
            };
            _db.Reservations.Add(res);
            _db.SaveAll();
            return res;
        }

        public List<Reservation> GetReservations() => _db.Reservations;
    }
}
