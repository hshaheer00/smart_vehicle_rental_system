using System;
using System.Collections.Generic;
using System.Linq;
using SmartVehicleRental.Data;
using SmartVehicleRental.Models;
using SmartVehicleRental.Utilities;

namespace SmartVehicleRental.Services
{
    public class CustomerService
    {
        private readonly DataStore _db = DataStore.Instance;

        public void AddCustomer(Customer c)
        {
            if (_db.Customers.Any(x => x.CNIC == c.CNIC))
                throw new InvalidOperationException($"A customer with CNIC {c.CNIC} already exists.");
            if (_db.Customers.Any(x => x.Phone == c.Phone))
                throw new InvalidOperationException($"A customer with phone {c.Phone} already exists.");
            _db.Customers.Add(c);
            _db.SaveAll();
        }

        public Customer GetById(string id)
            => _db.Customers.FirstOrDefault(c => c.PersonId.Equals(id, StringComparison.OrdinalIgnoreCase))
               ?? throw new KeyNotFoundException($"Customer '{id}' not found.");

        public List<Customer> GetAll() => _db.Customers;

        public List<Customer> Search(string query)
        {
            query = query.ToLower();
            return _db.Customers.Where(c =>
                c.PersonId.ToLower().Contains(query) ||
                c.FullName.ToLower().Contains(query) ||
                c.CNIC.Replace("-","").Contains(query) ||
                c.Phone.Contains(query) ||
                c.DrivingLicenseNumber.ToLower().Contains(query)
            ).ToList();
        }

        public void UpdateCustomer(Customer updated)
        {
            var existing = GetById(updated.PersonId);
            int idx = _db.Customers.IndexOf(existing);
            _db.Customers[idx] = updated;
            _db.SaveAll();
        }

        public void DeleteCustomer(string id)
        {
            var c = GetById(id);
            bool hasActive = _db.Rentals.Any(r =>
                r.CustomerId == id && r.Status == RentalStatus.Active);
            if (hasActive)
                throw new InvalidOperationException("Cannot delete customer with active rentals.");
            _db.Customers.Remove(c);
            _db.SaveAll();
        }

        public List<Rental> GetRentalHistory(string customerId)
            => _db.Rentals.Where(r => r.CustomerId == customerId).ToList();

        public void AddLoyaltyPoints(string customerId, decimal totalPaid)
        {
            var c = GetById(customerId);
            int pts = (int)(totalPaid / 100); // 1 point per PKR 100
            c.AddPoints(pts);
            _db.SaveAll();
        }
    }
}
