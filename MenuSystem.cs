using System;
using SmartVehicleRental.Data;
using SmartVehicleRental.Models;
using SmartVehicleRental.Services;
using SmartVehicleRental.Reports;
using SmartVehicleRental.Utilities;
using SmartVehicleRental.Interfaces;
using System.Linq;
namespace SmartVehicleRental
{
    public class MenuSystem
    {
        private readonly AuthService     _auth;
        private readonly CustomerService _customerSvc;
        private readonly VehicleService  _vehicleSvc;
        private readonly RentalService   _rentalSvc;
        private readonly PaymentService  _paymentSvc;
        private readonly ReportService   _reportSvc;

        public MenuSystem()
        {
            _auth        = new AuthService();
            _customerSvc = new CustomerService();
            _vehicleSvc  = new VehicleService();
            _rentalSvc   = new RentalService(_customerSvc, _vehicleSvc);
            _paymentSvc  = new PaymentService();
            _reportSvc   = new ReportService();
        }

        // ═══════════════════════════════════════════════════════════════════════
        // ENTRY POINT
        // ═══════════════════════════════════════════════════════════════════════
        public void Run()
        {
            ShowSplash();
            while (true)
            {
                try
                {
                    if (!_auth.IsLoggedIn)
                    {
                        ShowLoginMenu();
                    }
                    else if (_auth.IsAdmin())
                    {
                        ShowAdminMenu();
                    }
                    else
                    {
                        ShowEmployeeMenu();
                    }
                }
                catch (Exception ex)
                {
                    ConsoleUI.Error(ex.Message);
                    ConsoleUI.Pause();
                }
            }
        }

        private void ShowSplash()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
  ╔══════════════════════════════════════════════════════════╗
  ║        SMART VEHICLE RENTAL MANAGEMENT SYSTEM           ║
  ║                  Version 1.0 — 2024                     ║
  ╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("\n  Developed using C# | OOP | File Persistence | Reports");
            Console.WriteLine("  Default Admin: admin / admin123");
            Console.WriteLine("  Default Employee: employee1 / emp123\n");
            ConsoleUI.Pause();
        }

        // ═══════════════════════════════════════════════════════════════════════
        // LOGIN
        // ═══════════════════════════════════════════════════════════════════════
        private void ShowLoginMenu()
        {
            Console.Clear();
            ConsoleUI.Header("LOGIN");
            string username = ConsoleUI.Ask("Username");
            string password = ConsoleUI.AskPassword("Password");

            if (_auth.Login(username, password))
            {
                ConsoleUI.Success($"Welcome, {_auth.CurrentUser.FullName} ({_auth.CurrentUser.Role})!");
                ConsoleUI.Pause();
            }
            else
            {
                ConsoleUI.Error("Invalid credentials. Please try again.");
                ConsoleUI.Pause();
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // ADMIN MENU
        // ═══════════════════════════════════════════════════════════════════════
        private void ShowAdminMenu()
        {
            Console.Clear();
            ConsoleUI.Header($"ADMIN PANEL — {_auth.CurrentUser.FullName}");
            Console.WriteLine(_reportSvc.GetSummary());

            ConsoleUI.MenuItem(1, "Vehicle Management");
            ConsoleUI.MenuItem(2, "Customer Management");
            ConsoleUI.MenuItem(3, "Rental Management");
            ConsoleUI.MenuItem(4, "Reports & Analytics");
            ConsoleUI.MenuItem(5, "Recommendations & Smart Features");
            ConsoleUI.MenuItem(6, "Reservations");
            ConsoleUI.MenuItem(0, "Logout");

            int choice = ConsoleUI.MenuChoice(0, 6);
            switch (choice)
            {
                case 1: ShowVehicleMenu();      break;
                case 2: ShowCustomerMenu();     break;
                case 3: ShowRentalMenu();       break;
                case 4: ShowReportsMenu();      break;
                case 5: ShowSmartMenu();        break;
                case 6: ShowReservationMenu();  break;
                case 0: Logout();               break;
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // EMPLOYEE MENU
        // ═══════════════════════════════════════════════════════════════════════
        private void ShowEmployeeMenu()
        {
            Console.Clear();
            ConsoleUI.Header($"EMPLOYEE PANEL — {_auth.CurrentUser.FullName}");

            ConsoleUI.MenuItem(1, "Create Rental Booking");
            ConsoleUI.MenuItem(2, "Return Vehicle");
            ConsoleUI.MenuItem(3, "Customer Management");
            ConsoleUI.MenuItem(4, "View Available Vehicles");
            ConsoleUI.MenuItem(5, "Search Vehicle");
            ConsoleUI.MenuItem(6, "View Active Rentals");
            ConsoleUI.MenuItem(7, "Reservations");
            ConsoleUI.MenuItem(0, "Logout");

            int choice = ConsoleUI.MenuChoice(0, 7);
            switch (choice)
            {
                case 1: CreateRentalFlow();        break;
                case 2: ReturnVehicleFlow();       break;
                case 3: ShowCustomerMenu();        break;
                case 4: ViewAvailableVehicles();   break;
                case 5: SearchVehicleFlow();       break;
                case 6: ViewActiveRentals();       break;
                case 7: ShowReservationMenu();     break;
                case 0: Logout();                  break;
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // VEHICLE MANAGEMENT
        // ═══════════════════════════════════════════════════════════════════════
        private void ShowVehicleMenu()
        {
            Console.Clear();
            ConsoleUI.Header("VEHICLE MANAGEMENT");
            ConsoleUI.MenuItem(1, "Add New Vehicle");
            ConsoleUI.MenuItem(2, "View All Vehicles");
            ConsoleUI.MenuItem(3, "View Available Vehicles");
            ConsoleUI.MenuItem(4, "View Rented Vehicles");
            ConsoleUI.MenuItem(5, "Search Vehicle");
            ConsoleUI.MenuItem(6, "Filter Vehicles");
            ConsoleUI.MenuItem(7, "Edit Vehicle");
            ConsoleUI.MenuItem(8, "Remove Vehicle");
            ConsoleUI.MenuItem(9, "Send to Maintenance");
            ConsoleUI.MenuItem(10, "Mark Available");
            ConsoleUI.MenuItem(11, "Maintenance Alerts");
            ConsoleUI.MenuItem(0, "Back");

            int choice = ConsoleUI.MenuChoice(0, 11);
            switch (choice)
            {
                case 1:  AddVehicleFlow();          break;
                case 2:  ListVehicles(_vehicleSvc.GetAll()); break;
                case 3:  ViewAvailableVehicles();   break;
                case 4:  ListVehicles(_vehicleSvc.GetRented(), "RENTED VEHICLES"); break;
                case 5:  SearchVehicleFlow();       break;
                case 6:  FilterVehiclesFlow();      break;
                case 7:  EditVehicleFlow();         break;
                case 8:  RemoveVehicleFlow();       break;
                case 9:  SendToMaintenanceFlow();   break;
                case 10: MarkVehicleAvailableFlow(); break;
                case 11: ShowMaintenanceAlerts();   break;
                case 0:  break;
            }
        }

        private void AddVehicleFlow()
        {
            Console.Clear();
            ConsoleUI.Header("ADD NEW VEHICLE");
            ConsoleUI.Section("Select Vehicle Type");
            ConsoleUI.MenuItem(1, "Car");
            ConsoleUI.MenuItem(2, "Bike");
            ConsoleUI.MenuItem(3, "Van");
            ConsoleUI.MenuItem(4, "Luxury Car");
            int type = ConsoleUI.MenuChoice(1, 4);

            string id    = IdGenerator.NewVehicleId();
            string brand = ConsoleUI.Ask("Brand");
            string model = ConsoleUI.Ask("Model");
            string reg   = ConsoleUI.Ask("Registration Number");
            decimal price= Validator.AskDecimal("Rental Price per Day (PKR)", 1);
            string color = ConsoleUI.Ask("Color");
            int year     = Validator.AskInt("Year", 2000, DateTime.Now.Year);

            ConsoleUI.Section("Fuel Type");
            ConsoleUI.MenuItem(1, "Petrol"); ConsoleUI.MenuItem(2, "Diesel");
            ConsoleUI.MenuItem(3, "CNG");    ConsoleUI.MenuItem(4, "Electric");
            ConsoleUI.MenuItem(5, "Hybrid");
            int fuelChoice = ConsoleUI.MenuChoice(1, 5);
            FuelType fuel = (FuelType)(fuelChoice - 1);

            Vehicle? vehicle = null;
            try
            {
                switch (type)
                {
                    case 1:
                        int doors = Validator.AskInt("Number of Doors", 2, 5);
                        bool ac   = ConsoleUI.Confirm("Has Air Conditioning?");
                        vehicle   = new Car(id, brand, model, reg, price, fuel, year, doors, ac, color);
                        break;
                    case 2:
                        int cc = Validator.AskInt("Engine CC", 50, 1200);
                        vehicle = new Bike(id, brand, model, reg, price, fuel, year, cc, color);
                        break;
                    case 3:
                        double cargo = double.Parse(ConsoleUI.Ask("Cargo Capacity (tons)"));
                        vehicle = new Van(id, brand, model, reg, price, fuel, year, cargo, color);
                        break;
                    case 4:
                        string features = ConsoleUI.Ask("Luxury Features");
                        bool chauffeur  = ConsoleUI.Confirm("Includes Chauffeur?");
                        decimal ins     = Validator.AskDecimal("Insurance Premium per Day (PKR)", 0);
                        vehicle = new LuxuryCar(id, brand, model, reg, price, fuel, year, features, chauffeur, ins, color);
                        break;
                }
                if (vehicle == null)
                {
                    ConsoleUI.Error("Vehicle could not be created.");
                    ConsoleUI.Pause();
                    return;
                }
                _vehicleSvc.AddVehicle(vehicle);
                ConsoleUI.Success($"Vehicle added successfully! ID: {id}");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        private void ListVehicles(System.Collections.Generic.List<Vehicle> vehicles, string title = "ALL VEHICLES")
        {
            Console.Clear();
            ConsoleUI.Header(title);
            if (!vehicles.Any()) { ConsoleUI.Info("No vehicles found."); }
            else foreach (var v in vehicles) ConsoleUI.Print(v.GetDetails());
            ConsoleUI.Pause();
        }

        private void ViewAvailableVehicles()
        {
            ListVehicles(_vehicleSvc.GetAvailable(), "AVAILABLE VEHICLES");
        }

        private void SearchVehicleFlow()
        {
            Console.Clear();
            ConsoleUI.Header("SEARCH VEHICLE");
            string query = ConsoleUI.Ask("Enter brand, model, or registration number");
            var results = _vehicleSvc.Search(query);
            ConsoleUI.Section($"Results ({results.Count} found)");
            foreach (var v in results) ConsoleUI.Print(v.GetDetails());
            ConsoleUI.Pause();
        }

        private void FilterVehiclesFlow()
        {
            Console.Clear();
            ConsoleUI.Header("FILTER VEHICLES");
            VehicleType? type = null; FuelType? fuel = null;
            decimal? minP = null, maxP = null;

            if (ConsoleUI.Confirm("Filter by vehicle type?"))
            {
                ConsoleUI.MenuItem(1,"Car"); ConsoleUI.MenuItem(2,"Bike");
                ConsoleUI.MenuItem(3,"Van"); ConsoleUI.MenuItem(4,"LuxuryCar");
                int t = ConsoleUI.MenuChoice(1,4);
                type = (VehicleType)(t - 1);
            }
            if (ConsoleUI.Confirm("Filter by fuel type?"))
            {
                ConsoleUI.MenuItem(1,"Petrol"); ConsoleUI.MenuItem(2,"Diesel");
                ConsoleUI.MenuItem(3,"CNG");    ConsoleUI.MenuItem(4,"Electric"); ConsoleUI.MenuItem(5,"Hybrid");
                int f = ConsoleUI.MenuChoice(1,5);
                fuel = (FuelType)(f - 1);
            }
            if (ConsoleUI.Confirm("Filter by price range?"))
            {
                minP = Validator.AskDecimal("Minimum Price (PKR)", 0);
                maxP = Validator.AskDecimal("Maximum Price (PKR)", minP.Value);
            }
            bool avail = ConsoleUI.Confirm("Available only?");
            var results = _vehicleSvc.Filter(type, fuel, minP, maxP, avail);
            ConsoleUI.Section($"Filtered Results ({results.Count} vehicles)");
            foreach (var v in results) ConsoleUI.Print(v.GetDetails());
            ConsoleUI.Pause();
        }

        private void EditVehicleFlow()
        {
            Console.Clear();
            ConsoleUI.Header("EDIT VEHICLE");
            string id = ConsoleUI.Ask("Enter Vehicle ID");
            try
            {
                var v = _vehicleSvc.GetById(id);
                ConsoleUI.Print($"Editing: {v.GetDetails()}");
                string newPrice = ConsoleUI.Ask($"New Rental Price (current: PKR {v.RentalPricePerDay:N0}, Enter to skip)");
                if (!string.IsNullOrEmpty(newPrice) && decimal.TryParse(newPrice, out decimal np)) v.RentalPricePerDay = np;
                string newColor = ConsoleUI.Ask($"New Color (current: {v.Color}, Enter to skip)");
                if (!string.IsNullOrEmpty(newColor)) v.Color = newColor;
                _vehicleSvc.UpdateVehicle(v);
                ConsoleUI.Success("Vehicle updated successfully.");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        private void RemoveVehicleFlow()
        {
            Console.Clear();
            ConsoleUI.Header("REMOVE VEHICLE");
            string id = ConsoleUI.Ask("Enter Vehicle ID to remove");
            try
            {
                var v = _vehicleSvc.GetById(id);
                ConsoleUI.Warning($"About to remove: {v.GetDetails()}");
                if (ConsoleUI.Confirm("Are you sure?"))
                {
                    _vehicleSvc.RemoveVehicle(id);
                    ConsoleUI.Success("Vehicle removed.");
                }
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        private void SendToMaintenanceFlow()
        {
            Console.Clear();
            ConsoleUI.Header("SEND TO MAINTENANCE");
            string id = ConsoleUI.Ask("Enter Vehicle ID");
            try { _vehicleSvc.MarkUnderMaintenance(id); ConsoleUI.Success("Vehicle sent to maintenance."); }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        private void MarkVehicleAvailableFlow()
        {
            Console.Clear();
            ConsoleUI.Header("MARK VEHICLE AVAILABLE");
            string id = ConsoleUI.Ask("Enter Vehicle ID");
            try { _vehicleSvc.MarkAvailable(id); ConsoleUI.Success("Vehicle marked as available."); }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        private void ShowMaintenanceAlerts()
        {
            Console.Clear();
            ConsoleUI.Header("MAINTENANCE ALERTS");
            var vehList = _vehicleSvc.GetNeedingMaintenance();
            if (!vehList.Any()) { ConsoleUI.Success("No vehicles currently need maintenance."); }
            else
            {
                ConsoleUI.Warning($"{vehList.Count} vehicle(s) need maintenance:");
                foreach (var v in vehList)
                    ConsoleUI.Print($"  {v.VehicleId} — {v.Brand} {v.Model} | Rentals: {v.TotalRentals} | Mileage: {v.Mileage:N0} km");
            }
            ConsoleUI.Pause();
        }

        // ═══════════════════════════════════════════════════════════════════════
        // CUSTOMER MANAGEMENT
        // ═══════════════════════════════════════════════════════════════════════
        private void ShowCustomerMenu()
        {
            Console.Clear();
            ConsoleUI.Header("CUSTOMER MANAGEMENT");
            ConsoleUI.MenuItem(1, "Add Customer");
            ConsoleUI.MenuItem(2, "View All Customers");
            ConsoleUI.MenuItem(3, "Search Customer");
            ConsoleUI.MenuItem(4, "View Customer Profile");
            ConsoleUI.MenuItem(5, "Update Customer");
            if (_auth.IsAdmin()) ConsoleUI.MenuItem(6, "Delete Customer");
            ConsoleUI.MenuItem(0, "Back");

            int max = _auth.IsAdmin() ? 6 : 5;
            int choice = ConsoleUI.MenuChoice(0, max);
            switch (choice)
            {
                case 1: AddCustomerFlow();       break;
                case 2: ViewAllCustomers();      break;
                case 3: SearchCustomerFlow();    break;
                case 4: ViewCustomerProfile();   break;
                case 5: UpdateCustomerFlow();    break;
                case 6: if (_auth.IsAdmin()) DeleteCustomerFlow(); break;
                case 0: break;
            }
        }

        private void AddCustomerFlow()
        {
            Console.Clear();
            ConsoleUI.Header("ADD CUSTOMER");
            try
            {
                string id      = IdGenerator.NewCustomerId();
                string name    = ConsoleUI.Ask("Full Name");
                string phone   = ConsoleUI.Ask("Phone (03XXXXXXXXX)");
                string cnic    = ConsoleUI.Ask("CNIC (13 digits)");
                string address = ConsoleUI.Ask("Address");
                string license = ConsoleUI.Ask("Driving License Number");

                var c = new Customer(id, name, phone, cnic, address, license);
                _customerSvc.AddCustomer(c);
                ConsoleUI.Success($"Customer added! ID: {id}");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        private void ViewAllCustomers()
        {
            Console.Clear();
            ConsoleUI.Header("ALL CUSTOMERS");
            var list = _customerSvc.GetAll();
            if (!list.Any()) ConsoleUI.Info("No customers registered.");
            else foreach (var c in list) { ConsoleUI.Print(c.GetProfile()); Console.WriteLine(); }
            ConsoleUI.Pause();
        }

        private void SearchCustomerFlow()
        {
            Console.Clear();
            ConsoleUI.Header("SEARCH CUSTOMER");
            string query = ConsoleUI.Ask("Enter name, CNIC, phone, or ID");
            var results = _customerSvc.Search(query);
            ConsoleUI.Section($"{results.Count} result(s) found");
            foreach (var c in results) ConsoleUI.Print(c.GetProfile());
            ConsoleUI.Pause();
        }

        private void ViewCustomerProfile()
        {
            Console.Clear();
            ConsoleUI.Header("CUSTOMER PROFILE");
            string id = ConsoleUI.Ask("Enter Customer ID");
            try
            {
                var c = _customerSvc.GetById(id);
                Console.WriteLine("\n" + c.GetProfile());
                var history = _customerSvc.GetRentalHistory(id);
                ConsoleUI.Section($"Rental History ({history.Count})");
                foreach (var r in history)
                {
                    var v = _vehicleSvc.GetById(r.VehicleId);
                    ConsoleUI.Print($"{r.RentalId} | {v.Brand} {v.Model} | {r.StartDate:dd-MMM-yy} | PKR {r.TotalCost:N0} | {r.Status}");
                }
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        private void UpdateCustomerFlow()
        {
            Console.Clear();
            ConsoleUI.Header("UPDATE CUSTOMER");
            string id = ConsoleUI.Ask("Enter Customer ID");
            try
            {
                var c = _customerSvc.GetById(id);
                ConsoleUI.Print(c.GetProfile());
                string newAddr  = ConsoleUI.Ask($"New Address (Enter to skip)");
                string newPhone = ConsoleUI.Ask($"New Phone (Enter to skip)");
                if (!string.IsNullOrEmpty(newAddr))  c.Address = newAddr;
                if (!string.IsNullOrEmpty(newPhone))  c.Phone   = newPhone;
                _customerSvc.UpdateCustomer(c);
                ConsoleUI.Success("Customer updated.");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        private void DeleteCustomerFlow()
        {
            Console.Clear();
            ConsoleUI.Header("DELETE CUSTOMER");
            string id = ConsoleUI.Ask("Enter Customer ID");
            try
            {
                var c = _customerSvc.GetById(id);
                ConsoleUI.Warning($"About to delete: {c.FullName}");
                if (ConsoleUI.Confirm("Confirm delete?"))
                { _customerSvc.DeleteCustomer(id); ConsoleUI.Success("Customer deleted."); }
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        // ═══════════════════════════════════════════════════════════════════════
        // RENTAL MANAGEMENT
        // ═══════════════════════════════════════════════════════════════════════
        private void ShowRentalMenu()
        {
            Console.Clear();
            ConsoleUI.Header("RENTAL MANAGEMENT");
            ConsoleUI.MenuItem(1, "Create Rental Booking");
            ConsoleUI.MenuItem(2, "Return Vehicle");
            ConsoleUI.MenuItem(3, "View All Rentals");
            ConsoleUI.MenuItem(4, "View Active Rentals");
            ConsoleUI.MenuItem(5, "View Overdue Rentals");
            ConsoleUI.MenuItem(6, "View Rental by ID");
            ConsoleUI.MenuItem(0, "Back");

            int choice = ConsoleUI.MenuChoice(0, 6);
            switch (choice)
            {
                case 1: CreateRentalFlow();    break;
                case 2: ReturnVehicleFlow();   break;
                case 3: ViewAllRentals();      break;
                case 4: ViewActiveRentals();   break;
                case 5: ViewOverdueRentals();  break;
                case 6: ViewRentalById();      break;
                case 0: break;
            }
        }

        private void CreateRentalFlow()
        {
            Console.Clear();
            ConsoleUI.Header("CREATE RENTAL BOOKING");
            try
            {
                string custId = ConsoleUI.Ask("Customer ID");
                var customer  = _customerSvc.GetById(custId);
                ConsoleUI.Print($"Customer: {customer.FullName} | Loyalty: {customer.LoyaltyPoints} pts ({customer.GetLoyaltyTier()}) | Discount: {customer.GetDiscount():P0}");

                string vehId = ConsoleUI.Ask("Vehicle ID");
                var vehicle  = _vehicleSvc.GetById(vehId);
                ConsoleUI.Print($"Vehicle: {vehicle.GetDetails()}");

                if (!vehicle.IsAvailable())
                { ConsoleUI.Error($"Vehicle is not available (Status: {vehicle.Status})."); ConsoleUI.Pause(); return; }

                DateTime start  = Validator.AskDate("Start Date", DateTime.Today);
                DateTime end    = Validator.AskDate("Expected Return Date", start.AddDays(1));

                int days        = (end - start).Days;
                decimal base_   = vehicle.CalculateRentalCost(days);
                decimal seasonal= base_ * (new Rental().GetSeasonalMultiplier() - 1m);
                decimal disc    = (base_ + seasonal) * customer.GetDiscount();
                decimal total   = base_ + seasonal - disc;

                ConsoleUI.Section("BOOKING SUMMARY");
                ConsoleUI.Print($"  Days        : {days}");
                ConsoleUI.Print($"  Base Cost   : PKR {base_:N2}");
                ConsoleUI.Print($"  Seasonal +  : PKR {seasonal:N2}");
                ConsoleUI.Print($"  Discount -  : PKR {disc:N2}");
                ConsoleUI.Print($"  TOTAL COST  : PKR {total:N2}");

                if (!ConsoleUI.Confirm("Confirm booking?")) { ConsoleUI.Info("Booking cancelled."); ConsoleUI.Pause(); return; }

                var rental = _rentalSvc.CreateRental(custId, vehId, _auth.CurrentUser.PersonId, start, end);
                Console.WriteLine(rental.GenerateReceipt(customer, vehicle));

                // Payment
                ConsoleUI.Section("PAYMENT");
                ProcessPaymentFlow(rental.RentalId, rental.TotalCost);

                _customerSvc.AddLoyaltyPoints(custId, rental.TotalCost);
                ConsoleUI.Success("Rental created and payment recorded!");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        private void ReturnVehicleFlow()
        {
            Console.Clear();
            ConsoleUI.Header("RETURN VEHICLE");
            try
            {
                string rentalId = ConsoleUI.Ask("Rental ID");
                var rental      = _rentalSvc.GetById(rentalId);
                var vehicle     = _vehicleSvc.GetById(rental.VehicleId);
                var customer    = _customerSvc.GetById(rental.CustomerId);

                ConsoleUI.Section("RENTAL DETAILS");
                ConsoleUI.Print($"  Customer  : {customer.FullName}");
                ConsoleUI.Print($"  Vehicle   : {vehicle.Brand} {vehicle.Model}");
                ConsoleUI.Print($"  Due Date  : {rental.ExpectedReturnDate:dd-MMM-yyyy}");

                DateTime actualReturn = Validator.AskDate("Actual Return Date", rental.StartDate);

                bool fuelPenalty = ConsoleUI.Confirm("Fuel level low? (charge penalty)");
                bool needsClean  = ConsoleUI.Confirm("Vehicle needs cleaning?");

                ConsoleUI.Section("Damage Assessment");
                ConsoleUI.MenuItem(0, "No Damage");
                ConsoleUI.MenuItem(1, "Minor Damage");
                ConsoleUI.MenuItem(2, "Moderate Damage");
                ConsoleUI.MenuItem(3, "Severe Damage");
                int dmgChoice = ConsoleUI.MenuChoice(0, 3);
                var damage    = (DamageLevel)dmgChoice;

                var (fine, totalCharge) = _rentalSvc.ReturnVehicle(rentalId, actualReturn, fuelPenalty, needsClean, damage);

                if (fine.TotalFine > 0) Console.WriteLine(fine.GenerateFineBreakdown());

                ConsoleUI.Section("TOTAL CHARGES");
                ConsoleUI.Print($"  Rental Cost : PKR {rental.TotalCost:N2}");
                ConsoleUI.Print($"  Fines       : PKR {fine.TotalFine:N2}");
                ConsoleUI.Print($"  TOTAL DUE   : PKR {totalCharge:N2}");

                if (fine.TotalFine > 0)
                    ProcessPaymentFlow(rentalId, fine.TotalFine);

                ConsoleUI.Success("Vehicle returned successfully!");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        private void ProcessPaymentFlow(string rentalId, decimal amount)
        {
            ConsoleUI.Section("SELECT PAYMENT METHOD");
            ConsoleUI.MenuItem(1, "Cash");
            ConsoleUI.MenuItem(2, "Card");
            ConsoleUI.MenuItem(3, "Mobile Wallet (JazzCash/EasyPaisa)");
            int method = ConsoleUI.MenuChoice(1, 3);

            Payment payment = null;
            switch (method)
            {
                case 1:
                    decimal received = Validator.AskDecimal($"Amount Received (PKR {amount:N2} due)", amount);
                    payment = _paymentSvc.ProcessPayment(rentalId, amount, 1, cashReceived: received);
                    var cash = (CashPayment)payment;
                    ConsoleUI.Success($"Cash payment recorded. Change: PKR {cash.Change:N2}");
                    break;
                case 2:
                    string last4    = ConsoleUI.Ask("Last 4 digits of card");
                    string cardType = ConsoleUI.Ask("Card type (Visa/Mastercard/HBL etc.)");
                    payment = _paymentSvc.ProcessPayment(rentalId, amount, 2, cardLast4: last4, cardType: cardType);
                    ConsoleUI.Success("Card payment processed.");
                    break;
                case 3:
                    ConsoleUI.MenuItem(1,"JazzCash"); ConsoleUI.MenuItem(2,"EasyPaisa"); ConsoleUI.MenuItem(3,"Nayapay");
                    int wChoice = ConsoleUI.MenuChoice(1,3);
                    string wType = wChoice == 1 ? "JazzCash" : wChoice == 2 ? "EasyPaisa" : "Nayapay";
                    string wNum = ConsoleUI.Ask("Wallet Number");
                    payment = _paymentSvc.ProcessPayment(rentalId, amount, 3, walletType: wType, walletNum: wNum);
                    ConsoleUI.Success("Wallet payment processed.");
                    break;
            }
            if (payment != null) Console.WriteLine(payment.GetPaymentReceipt());
        }

        private void ViewAllRentals()
        {
            Console.Clear();
            ConsoleUI.Header("ALL RENTALS");
            var list = _rentalSvc.GetAll();
            foreach (var r in list)
            {
                var c = DataStore.Instance.Customers.Find(x => x.PersonId == r.CustomerId);
                var v = DataStore.Instance.Vehicles.Find(x => x.VehicleId == r.VehicleId);
                ConsoleUI.Print($"{r.RentalId} | {c?.FullName,-20} | {v?.Brand} {v?.Model,-15} | {r.StartDate:dd-MMM-yy} → {r.ExpectedReturnDate:dd-MMM-yy} | PKR {r.TotalCost:N0} | {r.Status}");
            }
            ConsoleUI.Pause();
        }

        private void ViewActiveRentals()
        {
            Console.Clear();
            ConsoleUI.Header("ACTIVE RENTALS");
            var list = _rentalSvc.GetActive();
            if (!list.Any()) ConsoleUI.Info("No active rentals.");
            foreach (var r in list)
            {
                var c = DataStore.Instance.Customers.Find(x => x.PersonId == r.CustomerId);
                var v = DataStore.Instance.Vehicles.Find(x => x.VehicleId == r.VehicleId);
                string overdue = r.IsOverdue ? " ⚠ OVERDUE" : "";
                ConsoleUI.Print($"{r.RentalId} | {c?.FullName,-20} | {v?.Brand} {v?.Model,-15} | Due: {r.ExpectedReturnDate:dd-MMM-yy}{overdue}");
            }
            ConsoleUI.Pause();
        }

        private void ViewOverdueRentals()
        {
            Console.Clear();
            ConsoleUI.Header("OVERDUE RENTALS");
            Console.WriteLine(_reportSvc.LateReturnReport());
            ConsoleUI.Pause();
        }

        private void ViewRentalById()
        {
            Console.Clear();
            ConsoleUI.Header("RENTAL DETAILS");
            string id = ConsoleUI.Ask("Enter Rental ID");
            try
            {
                var r = _rentalSvc.GetById(id);
                var c = _customerSvc.GetById(r.CustomerId);
                var v = _vehicleSvc.GetById(r.VehicleId);
                Console.WriteLine(r.GenerateReceipt(c, v));
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.Pause();
        }

        // ═══════════════════════════════════════════════════════════════════════
        // REPORTS
        // ═══════════════════════════════════════════════════════════════════════
        private void ShowReportsMenu()
        {
            Console.Clear();
            ConsoleUI.Header("REPORTS & ANALYTICS");
            ConsoleUI.MenuItem(1,  "Analytics Dashboard");
            ConsoleUI.MenuItem(2,  "Daily Rental Report");
            ConsoleUI.MenuItem(3,  "Monthly Revenue Report");
            ConsoleUI.MenuItem(4,  "Most Rented Vehicle");
            ConsoleUI.MenuItem(5,  "Customer Rental History");
            ConsoleUI.MenuItem(6,  "Available Vehicles Report");
            ConsoleUI.MenuItem(7,  "Maintenance Report");
            ConsoleUI.MenuItem(8,  "Late Returns Report");
            ConsoleUI.MenuItem(9,  "Profit/Loss Report");
            ConsoleUI.MenuItem(10, "Full System Report");
            ConsoleUI.MenuItem(0,  "Back");

            int choice = ConsoleUI.MenuChoice(0, 10);
            switch (choice)
            {
                case 1:  Console.WriteLine(_reportSvc.GetSummary()); ConsoleUI.Pause(); break;
                case 2:
                    DateTime day = Validator.AskDate("Report Date");
                    Console.WriteLine(_reportSvc.DailyRentalReport(day));
                    ConsoleUI.Pause(); break;
                case 3:
                    int month = Validator.AskInt("Month (1-12)", 1, 12);
                    int year  = Validator.AskInt("Year", 2020, DateTime.Now.Year);
                    Console.WriteLine(_reportSvc.MonthlyRevenueReport(month, year));
                    ConsoleUI.Pause(); break;
                case 4:  Console.WriteLine(_reportSvc.MostRentedVehicleReport()); ConsoleUI.Pause(); break;
                case 5:
                    string cid = ConsoleUI.Ask("Customer ID");
                    Console.WriteLine(_reportSvc.CustomerRentalHistoryReport(cid));
                    ConsoleUI.Pause(); break;
                case 6:  Console.WriteLine(_reportSvc.AvailableVehiclesReport()); ConsoleUI.Pause(); break;
                case 7:  Console.WriteLine(_reportSvc.MaintenanceReport()); ConsoleUI.Pause(); break;
                case 8:  Console.WriteLine(_reportSvc.LateReturnReport()); ConsoleUI.Pause(); break;
                case 9:  Console.WriteLine(_reportSvc.ProfitLossReport()); ConsoleUI.Pause(); break;
                case 10: Console.WriteLine(_reportSvc.GetFullReport()); ConsoleUI.Pause(); break;
                case 0:  break;
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // SMART FEATURES
        // ═══════════════════════════════════════════════════════════════════════
        private void ShowSmartMenu()
        {
            Console.Clear();
            ConsoleUI.Header("SMART FEATURES & RECOMMENDATIONS");
            ConsoleUI.MenuItem(1, "Recommend Cheapest Vehicle");
            ConsoleUI.MenuItem(2, "Recommend Best Vehicle by Passengers");
            ConsoleUI.MenuItem(3, "Maintenance Schedule Alerts");
            ConsoleUI.MenuItem(4, "Loyalty Points Overview");
            ConsoleUI.MenuItem(5, "Seasonal Pricing Info");
            ConsoleUI.MenuItem(0, "Back");

            int choice = ConsoleUI.MenuChoice(0, 5);
            switch (choice)
            {
                case 1:
                    int pass = Validator.AskInt("Minimum passengers needed", 1, 15);
                    var cheap = _vehicleSvc.RecommendCheapest(pass);
                    if (cheap != null) { ConsoleUI.Success("Best budget pick:"); ConsoleUI.Print(cheap.GetDetails()); }
                    else ConsoleUI.Info("No available vehicles matching criteria.");
                    ConsoleUI.Pause(); break;
                case 2:
                    int p2 = Validator.AskInt("Number of passengers", 1, 15);
                    var best = _vehicleSvc.RecommendBestForPassengers(p2);
                    if (best != null) { ConsoleUI.Success("Best match:"); ConsoleUI.Print(best.GetDetails()); }
                    else ConsoleUI.Info("No available vehicles matching criteria.");
                    ConsoleUI.Pause(); break;
                case 3:
                    ShowMaintenanceAlerts();
                    break;
                case 4:
                    Console.Clear();
                    ConsoleUI.Header("LOYALTY POINTS OVERVIEW");
                    foreach (var c in _customerSvc.GetAll())
                        ConsoleUI.Print($"{c.FullName,-25} | {c.LoyaltyPoints,5} pts | {c.GetLoyaltyTier(),-8} | Discount: {c.GetDiscount():P0}");
                    ConsoleUI.Pause(); break;
                case 5:
                    Console.Clear();
                    ConsoleUI.Header("SEASONAL PRICING");
                    ConsoleUI.Print("Regular Days  : Standard rate (×1.00)");
                    ConsoleUI.Print("Weekends      : +20% surcharge (×1.20)");
                    ConsoleUI.Print("Holidays      : +30% surcharge (×1.30)");
                    ConsoleUI.Print("Peak Season   : +50% surcharge (×1.50)");
                    ConsoleUI.Print("\nPakistan Public Holidays: 23 Mar, 14 Aug, Eid, Dec 25");
                    ConsoleUI.Pause(); break;
                case 0: break;
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // RESERVATIONS
        // ═══════════════════════════════════════════════════════════════════════
        private void ShowReservationMenu()
        {
            Console.Clear();
            ConsoleUI.Header("RESERVATIONS");
            ConsoleUI.MenuItem(1, "Create Reservation");
            ConsoleUI.MenuItem(2, "View All Reservations");
            ConsoleUI.MenuItem(0, "Back");

            int choice = ConsoleUI.MenuChoice(0, 2);
            switch (choice)
            {
                case 1:
                    try
                    {
                        string cid = ConsoleUI.Ask("Customer ID");
                        _customerSvc.GetById(cid); // validates
                        string vid = ConsoleUI.Ask("Vehicle ID");
                        _vehicleSvc.GetById(vid); // validates
                        DateTime from = Validator.AskDate("Reserved From", DateTime.Today);
                        DateTime to   = Validator.AskDate("Reserved To", from.AddDays(1));
                        var res = _rentalSvc.CreateReservation(cid, vid, from, to);
                        ConsoleUI.Success($"Reservation created: {res.ReservationId}");
                    }
                    catch (Exception ex) { ConsoleUI.Error(ex.Message); }
                    ConsoleUI.Pause(); break;
                case 2:
                    Console.Clear();
                    ConsoleUI.Header("ALL RESERVATIONS");
                    foreach (var r in _rentalSvc.GetReservations())
                    {
                        var c = DataStore.Instance.Customers.Find(x => x.PersonId == r.CustomerId);
                        var v = DataStore.Instance.Vehicles.Find(x => x.VehicleId == r.VehicleId);
                        ConsoleUI.Print($"{r.ReservationId} | {c?.FullName,-20} | {v?.Brand} {v?.Model,-15} | {r.ReservedFrom:dd-MMM-yy} → {r.ReservedTo:dd-MMM-yy}");
                    }
                    ConsoleUI.Pause(); break;
                case 0: break;
            }
        }

        private void Logout()
        {
            _auth.Logout();
            ConsoleUI.Success("Logged out successfully.");
            ConsoleUI.Pause();
        }
    }
}
