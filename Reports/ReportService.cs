using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SmartVehicleRental.Data;
using SmartVehicleRental.Models;
using SmartVehicleRental.Interfaces;

namespace SmartVehicleRental.Reports
{
    public class ReportService : IReportable
    {
        private readonly DataStore _db = DataStore.Instance;
        private const string Line  = "══════════════════════════════════════════════════════════";
        private const string TLine = "──────────────────────────────────────────────────────────";

        public string GenerateReport() => GetFullReport();

        public string GetSummary()
        {
            int available  = _db.Vehicles.Count(v => v.Status == VehicleStatus.Available);
            int rented     = _db.Vehicles.Count(v => v.Status == VehicleStatus.Rented);
            int maintenance= _db.Vehicles.Count(v => v.Status == VehicleStatus.UnderMaintenance);
            int active     = _db.Rentals.Count(r => r.Status == RentalStatus.Active);
            decimal rev    = _db.Payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.Amount);

            return $"\n{Line}\n" +
                   $"              ANALYTICS DASHBOARD\n" +
                   $"{Line}\n" +
                   $"  Total Vehicles   : {_db.Vehicles.Count,4}  |  Customers       : {_db.Customers.Count}\n" +
                   $"  Available        : {available,4}  |  Active Rentals  : {active}\n" +
                   $"  Rented           : {rented,4}  |  Overdue Rentals : {_db.Rentals.Count(r => r.IsOverdue)}\n" +
                   $"  Under Maintenance: {maintenance,4}  |  Total Revenue   : PKR {rev:N0}\n" +
                   $"{Line}\n";
        }

        // ── Daily Rentals ─────────────────────────────────────────────────────
        public string DailyRentalReport(DateTime date)
        {
            var rentals = _db.Rentals.Where(r => r.StartDate.Date == date.Date).ToList();
            var sb = new StringBuilder();
            sb.AppendLine($"\n{Line}");
            sb.AppendLine($"  DAILY RENTAL REPORT — {date:dd-MMM-yyyy}");
            sb.AppendLine(Line);
            sb.AppendLine($"  Total Rentals: {rentals.Count}");
            sb.AppendLine(TLine);
            foreach (var r in rentals)
            {
                var c = _db.Customers.FirstOrDefault(x => x.PersonId == r.CustomerId);
                var v = _db.Vehicles.FirstOrDefault(x => x.VehicleId == r.VehicleId);
                sb.AppendLine($"  {r.RentalId} | {c?.FullName,-20} | {v?.Brand} {v?.Model,-15} | PKR {r.TotalCost:N0} | {r.Status}");
            }
            sb.AppendLine(Line);
            return sb.ToString();
        }

        // ── Monthly Revenue ───────────────────────────────────────────────────
        public string MonthlyRevenueReport(int month, int year)
        {
            var payments = _db.Payments.Where(p => p.PaymentDate.Month == month && p.PaymentDate.Year == year && p.Status == PaymentStatus.Paid).ToList();
            decimal total = payments.Sum(p => p.Amount);
            decimal fines = _db.Fines.Where(f => f.IssuedOn.Month == month && f.IssuedOn.Year == year).Sum(f => f.TotalFine);

            var sb = new StringBuilder();
            sb.AppendLine($"\n{Line}");
            sb.AppendLine($"  MONTHLY REVENUE — {new DateTime(year, month, 1):MMMM yyyy}");
            sb.AppendLine(Line);
            sb.AppendLine($"  Payments Collected : {payments.Count}");
            sb.AppendLine($"  Rental Revenue     : PKR {total:N2}");
            sb.AppendLine($"  Fines Collected    : PKR {fines:N2}");
            sb.AppendLine($"  TOTAL REVENUE      : PKR {total + fines:N2}");
            sb.AppendLine(TLine);

            // By payment method
            var byCash   = payments.Where(p => p.PaymentMethodName == "Cash").Sum(p => p.Amount);
            var byCard   = payments.Where(p => p.PaymentMethodName == "Card").Sum(p => p.Amount);
            var byWallet = payments.Where(p => p.PaymentMethodName == "Mobile Wallet").Sum(p => p.Amount);
            sb.AppendLine($"  Cash    : PKR {byCash:N2}");
            sb.AppendLine($"  Card    : PKR {byCard:N2}");
            sb.AppendLine($"  Wallet  : PKR {byWallet:N2}");
            sb.AppendLine(Line);
            return sb.ToString();
        }

        // ── Most Rented ───────────────────────────────────────────────────────
        public string MostRentedVehicleReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"\n{Line}");
            sb.AppendLine("  MOST RENTED VEHICLES");
            sb.AppendLine(Line);

            var ranked = _db.Rentals.GroupBy(r => r.VehicleId)
                            .Select(g => new { Id = g.Key, Count = g.Count(), Revenue = g.Sum(x => x.TotalCost) })
                            .OrderByDescending(x => x.Count)
                            .Take(5).ToList();

            int rank = 1;
            foreach (var item in ranked)
            {
                var v = _db.Vehicles.FirstOrDefault(x => x.VehicleId == item.Id);
                sb.AppendLine($"  #{rank++}  {v?.Brand} {v?.Model,-20} | Rentals: {item.Count,3} | Revenue: PKR {item.Revenue:N0}");
            }
            sb.AppendLine(Line);
            return sb.ToString();
        }

        // ── Customer Rental History ───────────────────────────────────────────
        public string CustomerRentalHistoryReport(string customerId)
        {
            var c = _db.Customers.FirstOrDefault(x => x.PersonId == customerId);
            if (c == null) return "Customer not found.";

            var rentals = _db.Rentals.Where(r => r.CustomerId == customerId).ToList();
            var sb = new StringBuilder();
            sb.AppendLine($"\n{Line}");
            sb.AppendLine($"  RENTAL HISTORY — {c.FullName}");
            sb.AppendLine(Line);
            sb.AppendLine($"  CNIC: {c.CNIC} | Loyalty: {c.LoyaltyPoints} pts ({c.GetLoyaltyTier()})");
            sb.AppendLine(TLine);

            foreach (var r in rentals)
            {
                var v = _db.Vehicles.FirstOrDefault(x => x.VehicleId == r.VehicleId);
                sb.AppendLine($"  {r.RentalId} | {v?.Brand} {v?.Model,-15} | {r.StartDate:dd-MMM-yy} → {r.ExpectedReturnDate:dd-MMM-yy} | PKR {r.TotalCost:N0} | {r.Status}");
            }

            sb.AppendLine(TLine);
            sb.AppendLine($"  Total Rentals: {rentals.Count} | Total Spent: PKR {rentals.Sum(r => r.TotalCost):N0}");
            sb.AppendLine(Line);
            return sb.ToString();
        }

        // ── Available Vehicles ────────────────────────────────────────────────
        public string AvailableVehiclesReport()
        {
            var avail = _db.Vehicles.Where(v => v.Status == VehicleStatus.Available).ToList();
            var sb = new StringBuilder();
            sb.AppendLine($"\n{Line}");
            sb.AppendLine($"  AVAILABLE VEHICLES ({avail.Count})");
            sb.AppendLine(Line);

            foreach (var vt in Enum.GetValues<VehicleType>())
            {
                var group = avail.Where(v => v.VehicleType == vt).ToList();
                if (!group.Any()) continue;
                sb.AppendLine($"\n  ── {vt} ({group.Count}) ──");
                foreach (var v in group)
                    sb.AppendLine($"    {v.GetDetails()}");
            }
            sb.AppendLine($"\n{Line}");
            return sb.ToString();
        }

        // ── Maintenance Report ────────────────────────────────────────────────
        public string MaintenanceReport()
        {
            var inMaint = _db.Vehicles.Where(v => v.Status == VehicleStatus.UnderMaintenance).ToList();
            var needMaint = _db.Vehicles.Where(v => v.NeedsMaintenance && v.Status == VehicleStatus.Available).ToList();

            var sb = new StringBuilder();
            sb.AppendLine($"\n{Line}");
            sb.AppendLine("  VEHICLE MAINTENANCE REPORT");
            sb.AppendLine(Line);
            sb.AppendLine($"  Currently Under Maintenance: {inMaint.Count}");
            foreach (var v in inMaint)
                sb.AppendLine($"    {v.VehicleId} — {v.Brand} {v.Model} | Rentals: {v.TotalRentals} | Mileage: {v.Mileage:N0} km");

            sb.AppendLine($"\n  Vehicles Needing Maintenance: {needMaint.Count}");
            foreach (var v in needMaint)
                sb.AppendLine($"    {v.VehicleId} — {v.Brand} {v.Model} | Rentals: {v.TotalRentals} | Mileage: {v.Mileage:N0} km  ⚠");
            sb.AppendLine(Line);
            return sb.ToString();
        }

        // ── Late Returns ──────────────────────────────────────────────────────
        public string LateReturnReport()
        {
            var overdue = _db.Rentals.Where(r => r.Status == RentalStatus.Active && r.IsOverdue).ToList();
            var sb = new StringBuilder();
            sb.AppendLine($"\n{Line}");
            sb.AppendLine($"  OVERDUE RENTALS ({overdue.Count})");
            sb.AppendLine(Line);

            foreach (var r in overdue)
            {
                var c = _db.Customers.FirstOrDefault(x => x.PersonId == r.CustomerId);
                var v = _db.Vehicles.FirstOrDefault(x => x.VehicleId == r.VehicleId);
                int days = (DateTime.Today - r.ExpectedReturnDate.Date).Days;
                sb.AppendLine($"  {r.RentalId} | {c?.FullName,-20} | {v?.Brand} {v?.Model,-15} | {days} days overdue | Due: {r.ExpectedReturnDate:dd-MMM-yy}");
            }
            sb.AppendLine(Line);
            return sb.ToString();
        }

        // ── Profit/Loss ───────────────────────────────────────────────────────
        public string ProfitLossReport()
        {
            decimal revenue = _db.Payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.Amount);
            decimal fineRev = _db.Fines.Sum(f => f.TotalFine);
            // Simplified costs
            decimal opCosts = _db.Vehicles.Count * 5000m; // PKR 5000/vehicle/month estimate
            decimal net     = revenue + fineRev - opCosts;

            var sb = new StringBuilder();
            sb.AppendLine($"\n{Line}");
            sb.AppendLine("  PROFIT / LOSS REPORT");
            sb.AppendLine(Line);
            sb.AppendLine($"  Rental Revenue  : PKR {revenue:N2}");
            sb.AppendLine($"  Fine Revenue    : PKR {fineRev:N2}");
            sb.AppendLine($"  Total Income    : PKR {revenue + fineRev:N2}");
            sb.AppendLine(TLine);
            sb.AppendLine($"  Operating Costs : PKR {opCosts:N2}");
            sb.AppendLine(TLine);
            sb.AppendLine($"  NET {(net >= 0 ? "PROFIT" : "LOSS")}      : PKR {Math.Abs(net):N2}  {(net >= 0 ? "✓" : "✗")}");
            sb.AppendLine(Line);
            return sb.ToString();
        }

        public string GetFullReport()
        {
            return GetSummary() +
                   AvailableVehiclesReport() +
                   MostRentedVehicleReport() +
                   LateReturnReport() +
                   MaintenanceReport() +
                   ProfitLossReport();
        }
    }
}
