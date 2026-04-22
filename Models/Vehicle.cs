using System;
using SmartVehicleRental.Interfaces;

namespace SmartVehicleRental.Models
{
    // ─── Base Vehicle class ───────────────────────────────────────────────────
    public abstract class Vehicle : IRentable
    {
        // Private backing fields (Encapsulation)
        private string _vehicleId;
        private string _brand;
        private string _model;
        private string _registrationNumber;
        private decimal _rentalPricePerDay;
        private VehicleStatus _status;
        private FuelType _fuelType;
        private int _year;
        private int _totalRentals;
        private int _mileage;

        public string VehicleId
        {
            get => _vehicleId;
            set => _vehicleId = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Vehicle ID cannot be empty.");
        }

        public string Brand
        {
            get => _brand;
            set => _brand = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Brand cannot be empty.");
        }

        public string Model
        {
            get => _model;
            set => _model = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Model cannot be empty.");
        }

        public string RegistrationNumber
        {
            get => _registrationNumber;
            set => _registrationNumber = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Registration number cannot be empty.");
        }

        public decimal RentalPricePerDay
        {
            get => _rentalPricePerDay;
            set => _rentalPricePerDay = value > 0 ? value : throw new ArgumentException("Rental price must be positive.");
        }

        public VehicleStatus Status
        {
            get => _status;
            set => _status = value;
        }

        public FuelType FuelType
        {
            get => _fuelType;
            set => _fuelType = value;
        }

        public int Year
        {
            get => _year;
            set => _year = (value >= 2000 && value <= DateTime.Now.Year) ? value : throw new ArgumentException($"Year must be between 2000 and {DateTime.Now.Year}.");
        }

        public int TotalRentals { get => _totalRentals; set => _totalRentals = value; }
        public int Mileage { get => _mileage; set => _mileage = value; }
        public VehicleType VehicleType { get; set; }
        public int MaxPassengers { get; set; }
        public string Color { get; set; }
        public bool NeedsMaintenance => TotalRentals >= 10 || Mileage >= 50000;

        protected Vehicle() { }

        protected Vehicle(string vehicleId, string brand, string model, string regNo,
                          decimal pricePerDay, FuelType fuelType, int year, int maxPassengers, string color)
        {
            VehicleId = vehicleId;
            Brand = brand;
            Model = model;
            RegistrationNumber = regNo;
            RentalPricePerDay = pricePerDay;
            FuelType = fuelType;
            Year = year;
            Status = VehicleStatus.Available;
            MaxPassengers = maxPassengers;
            Color = color;
            TotalRentals = 0;
            Mileage = 0;
        }

        // IRentable implementation (Polymorphism — overridden in subclasses)
        public virtual decimal CalculateRentalCost(int days)
        {
            return RentalPricePerDay * days;
        }

        public abstract decimal CalculateLateFine(int extraDays);
        public abstract decimal CalculateCleaningCharge();

        public virtual decimal CalculateDamageCharge(DamageLevel damage) => damage switch
        {
            DamageLevel.None     => 0m,
            DamageLevel.Minor    => RentalPricePerDay * 1.5m,
            DamageLevel.Moderate => RentalPricePerDay * 3m,
            DamageLevel.Severe   => RentalPricePerDay * 7m,
            _                    => 0m
        };

        public bool IsAvailable() => Status == VehicleStatus.Available;

        public virtual string GetDetails()
        {
            return $"[{VehicleId}] {Year} {Brand} {Model} | Reg: {RegistrationNumber} | " +
                   $"PKR {RentalPricePerDay:N0}/day | Status: {Status} | Fuel: {FuelType} | Passengers: {MaxPassengers}";
        }

        public override string ToString() => GetDetails();
    }

    // ─── Car ──────────────────────────────────────────────────────────────────
    public class Car : Vehicle
    {
        public int Doors { get; set; }
        public bool HasAC { get; set; }

        public Car() { VehicleType = VehicleType.Car; }

        public Car(string vehicleId, string brand, string model, string regNo,
                   decimal pricePerDay, FuelType fuelType, int year, int doors, bool hasAC, string color)
            : base(vehicleId, brand, model, regNo, pricePerDay, fuelType, year, 5, color)
        {
            VehicleType = VehicleType.Car;
            Doors = doors;
            HasAC = hasAC;
        }

        public override decimal CalculateLateFine(int extraDays) => RentalPricePerDay * 1.5m * extraDays;
        public override decimal CalculateCleaningCharge() => 500m;

        public override string GetDetails()
            => base.GetDetails() + $" | Doors: {Doors} | AC: {(HasAC ? "Yes" : "No")}";
    }

    // ─── Bike ─────────────────────────────────────────────────────────────────
    public class Bike : Vehicle
    {
        public int EngineCC { get; set; }
        public bool HasSidecar { get; set; }

        public Bike() { VehicleType = VehicleType.Bike; }

        public Bike(string vehicleId, string brand, string model, string regNo,
                    decimal pricePerDay, FuelType fuelType, int year, int engineCC, string color)
            : base(vehicleId, brand, model, regNo, pricePerDay, fuelType, year, 2, color)
        {
            VehicleType = VehicleType.Bike;
            EngineCC = engineCC;
        }

        public override decimal CalculateRentalCost(int days)
        {
            // Bikes: discount for rentals > 7 days
            decimal base_ = RentalPricePerDay * days;
            return days > 7 ? base_ * 0.85m : base_;
        }

        public override decimal CalculateLateFine(int extraDays) => RentalPricePerDay * 1.0m * extraDays;
        public override decimal CalculateCleaningCharge() => 150m;

        public override string GetDetails()
            => base.GetDetails() + $" | Engine: {EngineCC}cc";
    }

    // ─── Van ──────────────────────────────────────────────────────────────────
    public class Van : Vehicle
    {
        public double CargoCapacityTons { get; set; }
        public bool HasRefrigeration { get; set; }

        public Van() { VehicleType = VehicleType.Van; }

        public Van(string vehicleId, string brand, string model, string regNo,
                   decimal pricePerDay, FuelType fuelType, int year, double cargoTons, string color)
            : base(vehicleId, brand, model, regNo, pricePerDay, fuelType, year, 10, color)
        {
            VehicleType = VehicleType.Van;
            CargoCapacityTons = cargoTons;
        }

        public override decimal CalculateRentalCost(int days)
        {
            // Vans: bulk discount for 5+ days
            decimal base_ = RentalPricePerDay * days;
            return days >= 5 ? base_ * 0.90m : base_;
        }

        public override decimal CalculateLateFine(int extraDays) => RentalPricePerDay * 1.2m * extraDays;
        public override decimal CalculateCleaningCharge() => 1000m;

        public override string GetDetails()
            => base.GetDetails() + $" | Cargo: {CargoCapacityTons}T | Fridge: {(HasRefrigeration ? "Yes" : "No")}";
    }

    // ─── LuxuryCar ────────────────────────────────────────────────────────────
    public class LuxuryCar : Vehicle
    {
        public string LuxuryFeatures { get; set; }
        public bool HasChauffeur { get; set; }
        public decimal InsurancePremiumPerDay { get; set; }

        public LuxuryCar() { VehicleType = VehicleType.LuxuryCar; }

        public LuxuryCar(string vehicleId, string brand, string model, string regNo,
                         decimal pricePerDay, FuelType fuelType, int year,
                         string features, bool hasChauffeur, decimal insurance, string color)
            : base(vehicleId, brand, model, regNo, pricePerDay, fuelType, year, 5, color)
        {
            VehicleType = VehicleType.LuxuryCar;
            LuxuryFeatures = features;
            HasChauffeur = hasChauffeur;
            InsurancePremiumPerDay = insurance;
        }

        // Luxury cars include mandatory insurance in cost
        public override decimal CalculateRentalCost(int days)
            => (RentalPricePerDay + InsurancePremiumPerDay) * days;

        // Higher late fine for luxury vehicles
        public override decimal CalculateLateFine(int extraDays) => RentalPricePerDay * 2.5m * extraDays;
        public override decimal CalculateCleaningCharge() => 2500m;

        public override decimal CalculateDamageCharge(DamageLevel damage) => damage switch
        {
            DamageLevel.None     => 0m,
            DamageLevel.Minor    => RentalPricePerDay * 3m,
            DamageLevel.Moderate => RentalPricePerDay * 6m,
            DamageLevel.Severe   => RentalPricePerDay * 15m,
            _                    => 0m
        };

        public override string GetDetails()
            => base.GetDetails() + $" | Features: {LuxuryFeatures} | Chauffeur: {(HasChauffeur ? "Yes" : "No")} | Insurance: PKR {InsurancePremiumPerDay:N0}/day";
    }
}
