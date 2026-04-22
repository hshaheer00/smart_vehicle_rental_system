using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using SmartVehicleRental.Interfaces;

namespace SmartVehicleRental.Models
{
    // ─── Person Base Class ────────────────────────────────────────────────────
    public abstract class Person
    {
        private string _personId;
        private string _fullName;
        private string _phone;
        private string _cnic;

        public string PersonId
        {
            get => _personId;
            set => _personId = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Person ID cannot be empty.");
        }

        public string FullName
        {
            get => _fullName;
            set => _fullName = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Full name cannot be empty.");
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (!Regex.IsMatch(value.Trim(), @"^03\d{9}$"))
                    throw new ArgumentException("Phone must be in format 03XXXXXXXXX.");
                _phone = value.Trim();
            }
        }

        public string CNIC
        {
            get => _cnic;
            set
            {
                string clean = value.Replace("-", "").Trim();
                if (!Regex.IsMatch(clean, @"^\d{13}$"))
                    throw new ArgumentException("CNIC must be 13 digits (with or without dashes).");
                _cnic = clean.Insert(5, "-").Insert(13, "-");
            }
        }

        public string Address { get; set; }
        public DateTime RegisteredOn { get; set; }
        public UserRole Role { get; protected set; }

        protected Person() { RegisteredOn = DateTime.Now; }

        protected Person(string id, string name, string phone, string cnic, string address)
        {
            PersonId = id;
            FullName = name;
            Phone = phone;
            CNIC = cnic;
            Address = address;
            RegisteredOn = DateTime.Now;
        }

        public abstract string GetProfile();
    }

    // ─── Customer ─────────────────────────────────────────────────────────────
    public class Customer : Person, ILoyaltyTrackable
    {
        private string _drivingLicenseNumber;
        private int _loyaltyPoints;

        public string DrivingLicenseNumber
        {
            get => _drivingLicenseNumber;
            set => _drivingLicenseNumber = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Driving license number cannot be empty.");
        }

        public List<string> RentalHistory { get; set; } = new List<string>();

        public int LoyaltyPoints
        {
            get => _loyaltyPoints;
            set => _loyaltyPoints = value >= 0 ? value : 0;
        }

        public int TotalRentals => RentalHistory.Count;

        public Customer() { Role = UserRole.Employee; }

        public Customer(string id, string name, string phone, string cnic,
                        string address, string licenseNo)
            : base(id, name, phone, cnic, address)
        {
            DrivingLicenseNumber = licenseNo;
            Role = UserRole.Employee;
            LoyaltyPoints = 0;
        }

        // ILoyaltyTrackable
        public void AddPoints(int points) => LoyaltyPoints += points;

        public decimal GetDiscount()
        {
            if (LoyaltyPoints >= 1000) return 0.15m; // 15%
            if (LoyaltyPoints >= 500)  return 0.10m; // 10%
            if (LoyaltyPoints >= 200)  return 0.05m; // 5%
            return 0m;
        }

        public string GetLoyaltyTier()
        {
            if (LoyaltyPoints >= 1000) return "Gold";
            if (LoyaltyPoints >= 500)  return "Silver";
            if (LoyaltyPoints >= 200)  return "Bronze";
            return "Standard";
        }

        public override string GetProfile()
        {
            return $"ID: {PersonId} | Name: {FullName} | CNIC: {CNIC} | Phone: {Phone}\n" +
                   $"   License: {DrivingLicenseNumber} | Address: {Address}\n" +
                   $"   Loyalty: {LoyaltyPoints} pts ({GetLoyaltyTier()}) | Total Rentals: {TotalRentals}";
        }
    }

    // ─── Employee ─────────────────────────────────────────────────────────────
    public class Employee : Person
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Department { get; set; }

        public Employee() { Role = UserRole.Employee; }

        public Employee(string id, string name, string phone, string cnic,
                        string address, string username, string password, string dept)
            : base(id, name, phone, cnic, address)
        {
            Username = username;
            PasswordHash = HashPassword(password);
            Department = dept;
            Role = UserRole.Employee;
        }

        public static string HashPassword(string password)
        {
            // Simple hash for demo; in production use BCrypt
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password + "VRSalt2024");
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }

        public bool VerifyPassword(string password) => PasswordHash == HashPassword(password);

        public override string GetProfile()
            => $"ID: {PersonId} | Name: {FullName} | Username: {Username} | Dept: {Department}";
    }

    // ─── Admin ────────────────────────────────────────────────────────────────
    public class Admin : Employee
    {
        public string AdminLevel { get; set; }

        public Admin() { Role = UserRole.Admin; }

        public Admin(string id, string name, string phone, string cnic,
                     string address, string username, string password, string level)
            : base(id, name, phone, cnic, address, username, password, "Management")
        {
            AdminLevel = level;
            Role = UserRole.Admin;
        }

        public override string GetProfile()
            => base.GetProfile() + $" | Admin Level: {AdminLevel}";
    }
}
