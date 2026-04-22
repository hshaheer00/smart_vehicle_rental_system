using System;
using System.Collections.Generic;

namespace SmartVehicleRental.Interfaces
{
    // Core rental capability interface
    public interface IRentable
    {
        decimal CalculateRentalCost(int days);
        decimal CalculateLateFine(int extraDays);
        decimal CalculateCleaningCharge();
        decimal CalculateDamageCharge(DamageLevel damage);
        bool IsAvailable();
    }

    // Payment processing interface
    public interface IPayable
    {
        bool ProcessPayment(decimal amount);
        string GetPaymentReceipt();
        string PaymentMethodName { get; }
    }

    // Reporting interface
    public interface IReportable
    {
        string GenerateReport();
        string GetSummary();
    }

    // Search and filter interface
    public interface ISearchable<T>
    {
        List<T> Search(string query);
        List<T> Filter(Func<T, bool> predicate);
    }

    // Loyalty system interface
    public interface ILoyaltyTrackable
    {
        int LoyaltyPoints { get; set; }
        void AddPoints(int points);
        decimal GetDiscount();
    }

    // Damage level enum used across interfaces
    public enum DamageLevel
    {
        None = 0,
        Minor = 1,
        Moderate = 2,
        Severe = 3
    }
}
