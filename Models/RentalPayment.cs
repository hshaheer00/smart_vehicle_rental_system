using System;
using SmartVehicleRental.Interfaces;

namespace SmartVehicleRental.Models
{
    // ─── Rental Model ─────────────────────────────────────────────────────────
    public class Rental
    {
        public string RentalId { get; set; }
        public string CustomerId { get; set; }
        public string VehicleId { get; set; }
        public string EmployeeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpectedReturnDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public decimal BaseCost { get; set; }
        public decimal TotalCost { get; set; }
        public decimal FineAmount { get; set; }
        public RentalStatus Status { get; set; }
        public string Notes { get; set; }
        public bool IsPaid { get; set; }
        public string PaymentId { get; set; }
        public Season SeasonType { get; set; }

        public int RentalDays => (ExpectedReturnDate - StartDate).Days;

        public int OverdueDays
        {
            get
            {
                if (!ActualReturnDate.HasValue) return 0;
                int extra = (ActualReturnDate.Value.Date - ExpectedReturnDate.Date).Days;
                return extra > 0 ? extra : 0;
            }
        }

        public bool IsOverdue => ActualReturnDate.HasValue
            ? ActualReturnDate.Value.Date > ExpectedReturnDate.Date
            : DateTime.Today > ExpectedReturnDate.Date;

        public Rental() { }

        public Rental(string rentalId, string customerId, string vehicleId, string employeeId,
                      DateTime start, DateTime expectedReturn)
        {
            RentalId = rentalId;
            CustomerId = customerId;
            VehicleId = vehicleId;
            EmployeeId = employeeId;
            StartDate = start;
            ExpectedReturnDate = expectedReturn;
            Status = RentalStatus.Active;
            IsPaid = false;
            SeasonType = DetermineSeason(start);
        }

        private static Season DetermineSeason(DateTime date)
        {
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                return Season.Weekend;
            // Pakistan public holidays (simplified)
            if ((date.Month == 3 && date.Day == 23) ||
                (date.Month == 8 && date.Day == 14) ||
                (date.Month == 12 && (date.Day >= 20 && date.Day <= 31)))
                return Season.Holiday;
            return Season.Regular;
        }

        public decimal GetSeasonalMultiplier() => SeasonType switch
        {
            Season.Weekend   => 1.20m,
            Season.Holiday   => 1.30m,
            Season.PeakSeason => 1.50m,
            _                => 1.00m
        };

        public string GenerateReceipt(Customer customer, Vehicle vehicle)
        {
            string line = new string('─', 52);
            return $"\n{line}\n" +
                   $"         SMART VEHICLE RENTAL SYSTEM\n" +
                   $"              BOOKING RECEIPT\n" +
                   $"{line}\n" +
                   $" Rental ID    : {RentalId}\n" +
                   $" Customer     : {customer.FullName} ({customer.PersonId})\n" +
                   $" Vehicle      : {vehicle.Brand} {vehicle.Model}\n" +
                   $" Reg No       : {vehicle.RegistrationNumber}\n" +
                   $" Start Date   : {StartDate:dd-MMM-yyyy}\n" +
                   $" Return Date  : {ExpectedReturnDate:dd-MMM-yyyy}\n" +
                   $" Rental Days  : {RentalDays} day(s)\n" +
                   $" Season       : {SeasonType} ({GetSeasonalMultiplier():P0} rate)\n" +
                   $" Base Cost    : PKR {BaseCost:N2}\n" +
                   $" Loyalty Disc : PKR {(BaseCost * customer.GetDiscount()):N2}\n" +
                   $" Total Cost   : PKR {TotalCost:N2}\n" +
                   $" Status       : {Status}\n" +
                   $"{line}\n" +
                   $" Booked By    : Employee {EmployeeId}\n" +
                   $" Booked On    : {DateTime.Now:dd-MMM-yyyy HH:mm}\n" +
                   $"{line}\n";
        }
    }

    // ─── Reservation Model ────────────────────────────────────────────────────
    public class Reservation
    {
        public string ReservationId { get; set; }
        public string CustomerId { get; set; }
        public string VehicleId { get; set; }
        public DateTime ReservedFrom { get; set; }
        public DateTime ReservedTo { get; set; }
        public bool IsConfirmed { get; set; }
        public DateTime CreatedOn { get; set; }

        public Reservation() { CreatedOn = DateTime.Now; }
    }

    // ─── Fine Model ───────────────────────────────────────────────────────────
    public class Fine
    {
        public string FineId { get; set; }
        public string RentalId { get; set; }
        public decimal LateFine { get; set; }
        public decimal FuelCharge { get; set; }
        public decimal CleaningCharge { get; set; }
        public decimal DamageCharge { get; set; }
        public DamageLevel DamageLevel { get; set; }
        public bool FuelPenalty { get; set; }
        public bool RequiresCleaning { get; set; }
        public decimal TotalFine => LateFine + FuelCharge + CleaningCharge + DamageCharge;
        public DateTime IssuedOn { get; set; }

        public Fine() { IssuedOn = DateTime.Now; }

        public string GenerateFineBreakdown()
        {
            string line = new string('─', 40);
            return $"\n{line}\n" +
                   $"       FINE BREAKDOWN\n" +
                   $"{line}\n" +
                   $" Fine ID     : {FineId}\n" +
                   $" Rental ID   : {RentalId}\n" +
                   $" Late Fine   : PKR {LateFine:N2}\n" +
                   $" Fuel Charge : PKR {FuelCharge:N2}\n" +
                   $" Cleaning    : PKR {CleaningCharge:N2}\n" +
                   $" Damage      : PKR {DamageCharge:N2} ({DamageLevel})\n" +
                   $"{line}\n" +
                   $" TOTAL FINE  : PKR {TotalFine:N2}\n" +
                   $"{line}\n";
        }
    }

    // ─── Payment Base Class ───────────────────────────────────────────────────
    public abstract class Payment : IPayable
    {
        public string PaymentId { get; set; }
        public string RentalId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentStatus Status { get; set; }
        public string TransactionReference { get; set; }
        public abstract string PaymentMethodName { get; }

        protected Payment() { PaymentDate = DateTime.Now; Status = PaymentStatus.Pending; }

        public abstract bool ProcessPayment(decimal amount);

        public string GetPaymentReceipt()
        {
            string line = new string('─', 44);
            return $"\n{line}\n" +
                   $"         PAYMENT RECEIPT\n" +
                   $"{line}\n" +
                   $" Payment ID  : {PaymentId}\n" +
                   $" Rental ID   : {RentalId}\n" +
                   $" Method      : {PaymentMethodName}\n" +
                   $" Amount      : PKR {Amount:N2}\n" +
                   $" Date        : {PaymentDate:dd-MMM-yyyy HH:mm}\n" +
                   $" Status      : {Status}\n" +
                   $" Ref         : {TransactionReference}\n" +
                   $"{line}\n";
        }
    }

    // ─── Cash Payment ─────────────────────────────────────────────────────────
    public class CashPayment : Payment
    {
        public override string PaymentMethodName => "Cash";
        public decimal AmountReceived { get; set; }
        public decimal Change => AmountReceived - Amount;

        public CashPayment() { }

        public override bool ProcessPayment(decimal amount)
        {
            Amount = amount;
            if (AmountReceived >= amount)
            {
                Status = PaymentStatus.Paid;
                TransactionReference = $"CASH-{DateTime.Now:yyyyMMddHHmmss}";
                return true;
            }
            Status = PaymentStatus.Failed;
            return false;
        }
    }

    // ─── Card Payment ─────────────────────────────────────────────────────────
    public class CardPayment : Payment
    {
        public override string PaymentMethodName => "Card";
        public string CardLastFour { get; set; }
        public string CardType { get; set; }

        public CardPayment() { }

        public override bool ProcessPayment(decimal amount)
        {
            Amount = amount;
            // Simulate card processing
            Status = PaymentStatus.Paid;
            TransactionReference = $"CARD-{DateTime.Now:yyyyMMddHHmmss}-{CardLastFour}";
            return true;
        }
    }

    // ─── Mobile Wallet Payment ────────────────────────────────────────────────
    public class MobileWalletPayment : Payment
    {
        public override string PaymentMethodName => "Mobile Wallet";
        public string WalletType { get; set; }   // JazzCash, EasyPaisa, etc.
        public string WalletNumber { get; set; }

        public MobileWalletPayment() { }

        public override bool ProcessPayment(decimal amount)
        {
            Amount = amount;
            Status = PaymentStatus.Paid;
            TransactionReference = $"{WalletType?.ToUpper()}-{DateTime.Now:yyyyMMddHHmmss}";
            return true;
        }
    }
}
