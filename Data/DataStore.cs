using System.Collections.Generic;
using SmartVehicleRental.Models;
using SmartVehicleRental.Utilities;

namespace SmartVehicleRental.Data
{
    // Singleton central data store; all services share this reference
    public sealed class DataStore
    {
        private static DataStore _instance;
        private static readonly object _lock = new object();

        public List<Vehicle>     Vehicles     { get; private set; }
        public List<Customer>    Customers    { get; private set; }
        public List<Rental>      Rentals      { get; private set; }
        public List<Payment>     Payments     { get; private set; }
        public List<Fine>        Fines        { get; private set; }
        public List<Reservation> Reservations { get; private set; }
        public List<Employee>    Users        { get; private set; }

        private DataStore() { Load(); }

        public static DataStore Instance
        {
            get
            {
                lock (_lock)
                {
                    return _instance ??= new DataStore();
                }
            }
        }

        public void Load()
        {
            Vehicles     = FileHandler.LoadVehicles();
            Customers    = FileHandler.LoadCustomers();
            Rentals      = FileHandler.LoadRentals();
            Payments     = FileHandler.LoadPayments();
            Fines        = FileHandler.LoadFines();
            Reservations = FileHandler.LoadReservations();
            Users        = FileHandler.LoadUsers();

            // Seed demo data if empty
            if (Vehicles.Count == 0)   SeedVehicles();
            if (Customers.Count == 0)  SeedCustomers();
            if (Users.Count == 0)      SeedUsers();
        }

        public void SaveAll()
        {
            FileHandler.SaveVehicles(Vehicles);
            FileHandler.SaveCustomers(Customers);
            FileHandler.SaveRentals(Rentals);
            FileHandler.SavePayments(Payments);
            FileHandler.SaveFines(Fines);
            FileHandler.SaveReservations(Reservations);
            FileHandler.SaveUsersTyped(Users);
        }

        // ── Sample Data ───────────────────────────────────────────────────────
        private void SeedVehicles()
        {
            Vehicles.AddRange(new List<Vehicle>
            {
                new Car("VEH-001", "Toyota", "Corolla",    "ABC-123", 4500,  FuelType.Petrol,  2021, 4, true,  "White"),
                new Car("VEH-002", "Honda",  "Civic",      "DEF-456", 5500,  FuelType.Petrol,  2022, 4, true,  "Silver"),
                new Car("VEH-003", "Suzuki", "Alto",       "GHI-789", 2800,  FuelType.CNG,     2020, 4, false, "Red"),
                new Car("VEH-004", "Kia",    "Sportage",   "JKL-012", 7500,  FuelType.Petrol,  2023, 4, true,  "Black"),
                new Bike("VEH-005", "Honda",  "CD 70",     "MNO-345", 800,   FuelType.Petrol,  2022, 70,  "Blue"),
                new Bike("VEH-006", "Yamaha", "YBR 125",   "PQR-678", 1200,  FuelType.Petrol,  2023, 125, "Black"),
                new Van("VEH-007",  "Toyota", "Hiace",     "STU-901", 9000,  FuelType.Diesel,  2020, 1.5, "White"),
                new Van("VEH-008",  "Ford",   "Transit",   "VWX-234", 11000, FuelType.Diesel,  2021, 2.0, "Silver"),
                new LuxuryCar("VEH-009", "Mercedes", "E-Class",  "YZA-567", 25000, FuelType.Petrol, 2022, "Leather seats, Sunroof, Premium Audio", false, 2000, "Black"),
                new LuxuryCar("VEH-010", "BMW",      "7 Series", "BCD-890", 35000, FuelType.Hybrid, 2023, "Massage seats, Night Vision, HUD",      true,  3500, "White"),
            });
        }

        private void SeedCustomers()
        {
            Customers.AddRange(new List<Customer>
            {
                new Customer("CUST-001", "Ahmed Khan",    "03001234567", "3520112345671", "House 5, Johar Town, Lahore",   "DL-LHR-001"),
                new Customer("CUST-002", "Sara Malik",    "03451234567", "3520298765432", "Flat 3, F-7, Islamabad",        "DL-ISB-002"),
                new Customer("CUST-003", "Bilal Hussain", "03211234567", "4220388881234", "Plot 10, Gulshan, Karachi",     "DL-KHI-003"),
                new Customer("CUST-004", "Fatima Noor",   "03331234567", "3740411119876", "Street 4, Cantt, Peshawar",    "DL-PWR-004"),
                new Customer("CUST-005", "Usman Tariq",   "03121234567", "3840555544321", "Block B, Bahria Town, Rawalpindi", "DL-RWP-005"),
            });

            // Give first customer some loyalty points
            Customers[0].AddPoints(650);
            Customers[1].AddPoints(1200);
            Customers[2].AddPoints(180);
        }

        private void SeedUsers()
        {
            Users.Add(new Admin("EMP-000", "System Administrator", "03009999999",
                                "3520100000001", "Head Office", "admin", "admin123", "SuperAdmin"));
            Users.Add(new Employee("EMP-001", "Ali Raza", "03119876543",
                                   "3520199999992", "Branch Office", "employee1", "emp123", "Rentals"));
            Users.Add(new Employee("EMP-002", "Hina Shah", "03219876543",
                                   "3520188888883", "Branch Office", "employee2", "emp123", "Accounts"));
        }
    }
}
