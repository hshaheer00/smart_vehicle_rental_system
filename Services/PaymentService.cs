using System;
using System.Collections.Generic;
using System.Linq;
using SmartVehicleRental.Data;
using SmartVehicleRental.Models;
using SmartVehicleRental.Utilities;

namespace SmartVehicleRental.Services
{
    public class PaymentService
    {
        private readonly DataStore _db = DataStore.Instance;

        public Payment ProcessPayment(string rentalId, decimal amount, int methodChoice,
                                       string cardLast4 = null, string cardType = null,
                                       string walletType = null, string walletNum = null,
                                       decimal cashReceived = 0)
        {
            Payment payment;

            switch (methodChoice)
            {
                case 1: // Cash
                    var cash = new CashPayment { AmountReceived = cashReceived };
                    if (!cash.ProcessPayment(amount))
                        throw new InvalidOperationException("Insufficient cash amount.");
                    payment = cash;
                    break;

                case 2: // Card
                    var card = new CardPayment { CardLastFour = cardLast4 ?? "****", CardType = cardType ?? "Unknown" };
                    card.ProcessPayment(amount);
                    payment = card;
                    break;

                case 3: // Mobile Wallet
                    var wallet = new MobileWalletPayment { WalletType = walletType ?? "JazzCash", WalletNumber = walletNum };
                    wallet.ProcessPayment(amount);
                    payment = wallet;
                    break;

                default:
                    throw new ArgumentException("Invalid payment method.");
            }

            payment.PaymentId = IdGenerator.NewPaymentId();
            payment.RentalId  = rentalId;

            // Mark rental as paid
            var rental = _db.Rentals.FirstOrDefault(r => r.RentalId == rentalId);
            if (rental != null) { rental.IsPaid = true; rental.PaymentId = payment.PaymentId; }

            _db.Payments.Add(payment);
            _db.SaveAll();
            return payment;
        }

        public List<Payment> GetAll() => _db.Payments;

        public decimal GetTotalRevenue()
            => _db.Payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.Amount);

        public decimal GetDailyRevenue(DateTime date)
            => _db.Payments.Where(p => p.Status == PaymentStatus.Paid && p.PaymentDate.Date == date.Date).Sum(p => p.Amount);

        public decimal GetMonthlyRevenue(int month, int year)
            => _db.Payments.Where(p => p.Status == PaymentStatus.Paid && p.PaymentDate.Month == month && p.PaymentDate.Year == year).Sum(p => p.Amount);
    }
}
