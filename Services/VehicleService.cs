using System;
using System.Collections.Generic;
using System.Linq;
using SmartVehicleRental.Data;
using SmartVehicleRental.Models;
using SmartVehicleRental.Utilities;

namespace SmartVehicleRental.Services
{
    public class VehicleService
    {
        private readonly DataStore _db = DataStore.Instance;

        public void AddVehicle(Vehicle v)
        {
            if (_db.Vehicles.Any(x => x.RegistrationNumber.Equals(v.RegistrationNumber, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Registration number '{v.RegistrationNumber}' is already registered.");
            _db.Vehicles.Add(v);
            _db.SaveAll();
        }

        public Vehicle GetById(string id)
            => _db.Vehicles.FirstOrDefault(v => v.VehicleId.Equals(id, StringComparison.OrdinalIgnoreCase))
               ?? throw new KeyNotFoundException($"Vehicle '{id}' not found.");

        public List<Vehicle> GetAll() => _db.Vehicles;

        public List<Vehicle> GetAvailable() => _db.Vehicles.Where(v => v.Status == VehicleStatus.Available).ToList();

        public List<Vehicle> GetRented() => _db.Vehicles.Where(v => v.Status == VehicleStatus.Rented).ToList();

        public List<Vehicle> GetUnderMaintenance() => _db.Vehicles.Where(v => v.Status == VehicleStatus.UnderMaintenance).ToList();

        public List<Vehicle> Search(string query)
        {
            query = query.ToLower();
            return _db.Vehicles.Where(v =>
                v.Brand.ToLower().Contains(query) ||
                v.Model.ToLower().Contains(query) ||
                v.RegistrationNumber.ToLower().Contains(query) ||
                v.VehicleType.ToString().ToLower().Contains(query)
            ).ToList();
        }

        public List<Vehicle> Filter(VehicleType? type = null, FuelType? fuel = null,
                                     decimal? minPrice = null, decimal? maxPrice = null,
                                     bool? availableOnly = null, int? minPassengers = null)
        {
            return _db.Vehicles.Where(v =>
                (!type.HasValue         || v.VehicleType == type.Value) &&
                (!fuel.HasValue         || v.FuelType == fuel.Value) &&
                (!minPrice.HasValue     || v.RentalPricePerDay >= minPrice.Value) &&
                (!maxPrice.HasValue     || v.RentalPricePerDay <= maxPrice.Value) &&
                (!availableOnly.HasValue || !availableOnly.Value || v.Status == VehicleStatus.Available) &&
                (!minPassengers.HasValue || v.MaxPassengers >= minPassengers.Value)
            ).ToList();
        }

        public void UpdateVehicle(Vehicle updated)
        {
            var existing = GetById(updated.VehicleId);
            int idx = _db.Vehicles.IndexOf(existing);
            _db.Vehicles[idx] = updated;
            _db.SaveAll();
        }

        public void RemoveVehicle(string id)
        {
            var v = GetById(id);
            if (v.Status == VehicleStatus.Rented)
                throw new InvalidOperationException("Cannot remove a currently rented vehicle.");
            _db.Vehicles.Remove(v);
            _db.SaveAll();
        }

        public void MarkUnderMaintenance(string id)
        {
            var v = GetById(id);
            if (v.Status == VehicleStatus.Rented)
                throw new InvalidOperationException("Cannot send a rented vehicle to maintenance.");
            v.Status = VehicleStatus.UnderMaintenance;
            _db.SaveAll();
        }

        public void MarkAvailable(string id)
        {
            var v = GetById(id);
            v.Status = VehicleStatus.Available;
            _db.SaveAll();
        }

        // Smart recommendations
        public Vehicle RecommendCheapest(int passengers = 1)
        {
            return _db.Vehicles
                .Where(v => v.Status == VehicleStatus.Available && v.MaxPassengers >= passengers)
                .OrderBy(v => v.RentalPricePerDay)
                .FirstOrDefault();
        }

        public Vehicle RecommendBestForPassengers(int passengers)
        {
            return _db.Vehicles
                .Where(v => v.Status == VehicleStatus.Available && v.MaxPassengers >= passengers)
                .OrderBy(v => Math.Abs(v.MaxPassengers - passengers))
                .ThenBy(v => v.RentalPricePerDay)
                .FirstOrDefault();
        }

        public List<Vehicle> GetNeedingMaintenance()
            => _db.Vehicles.Where(v => v.NeedsMaintenance && v.Status != VehicleStatus.UnderMaintenance).ToList();

        public Vehicle GetMostRented()
        {
            var counts = _db.Rentals.GroupBy(r => r.VehicleId)
                            .Select(g => new { Id = g.Key, Count = g.Count() })
                            .OrderByDescending(x => x.Count)
                            .FirstOrDefault();
            return counts != null ? GetById(counts.Id) : null;
        }
    }
}
