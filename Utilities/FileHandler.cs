using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using SmartVehicleRental.Models;

namespace SmartVehicleRental.Utilities
{
    public static class FileHandler
    {
        private static readonly string DataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter(), new VehicleConverter(), new PaymentConverter() }
        };

        static FileHandler()
        {
            if (!Directory.Exists(DataDir)) Directory.CreateDirectory(DataDir);
        }

        private static string Path_(string file) => Path.Combine(DataDir, file);

        public static void Save<T>(T data, string fileName)
        {
            try
            {
                string json = JsonSerializer.Serialize(data, Options);
                File.WriteAllText(Path_(fileName), json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Could not save {fileName}: {ex.Message}");
            }
        }

        public static T Load<T>(string fileName) where T : new()
        {
            string path = Path_(fileName);
            if (!File.Exists(path)) return new T();
            try
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<T>(json, Options) ?? new T();
            }
            catch
            {
                return new T();
            }
        }

        // ── Typed save/load helpers ───────────────────────────────────────────
        public static void SaveCustomers(List<Customer> customers) => Save(customers, "customers.json");
        public static List<Customer> LoadCustomers() => Load<List<Customer>>("customers.json");

        public static void SaveRentals(List<Rental> rentals) => Save(rentals, "rentals.json");
        public static List<Rental> LoadRentals() => Load<List<Rental>>("rentals.json");

        public static void SaveFines(List<Fine> fines) => Save(fines, "fines.json");
        public static List<Fine> LoadFines() => Load<List<Fine>>("fines.json");

        public static void SaveReservations(List<Reservation> res) => Save(res, "reservations.json");
        public static List<Reservation> LoadReservations() => Load<List<Reservation>>("reservations.json");

        // Vehicles and Payments need polymorphic handling
        public static void SaveVehicles(List<Vehicle> vehicles)
        {
            var list = new List<VehicleWrapper>();
            foreach (var v in vehicles)
            {
                list.Add(new VehicleWrapper
                {
                    Type = v.VehicleType.ToString(),
                    Data = JsonSerializer.SerializeToElement(v, v.GetType(), Options)
                });
            }
            Save(list, "vehicles.json");
        }

        public static List<Vehicle> LoadVehicles()
        {
            var wrappers = Load<List<VehicleWrapper>>("vehicles.json");
            var result = new List<Vehicle>();
            foreach (var w in wrappers)
            {
                Vehicle v = w.Type switch
                {
                    "Car"       => w.Data.Deserialize<Car>(Options),
                    "Bike"      => w.Data.Deserialize<Bike>(Options),
                    "Van"       => w.Data.Deserialize<Van>(Options),
                    "LuxuryCar" => w.Data.Deserialize<LuxuryCar>(Options),
                    _           => null
                };
                if (v != null) result.Add(v);
            }
            return result;
        }

        public static void SavePayments(List<Payment> payments)
        {
            var list = new List<PaymentWrapper>();
            foreach (var p in payments)
            {
                list.Add(new PaymentWrapper
                {
                    Type = p.PaymentMethodName,
                    Data = JsonSerializer.SerializeToElement(p, p.GetType(), Options)
                });
            }
            Save(list, "payments.json");
        }

        public static List<Payment> LoadPayments()
        {
            var wrappers = Load<List<PaymentWrapper>>("payments.json");
            var result = new List<Payment>();
            foreach (var w in wrappers)
            {
                Payment p = w.Type switch
                {
                    "Cash"          => w.Data.Deserialize<CashPayment>(Options),
                    "Card"          => w.Data.Deserialize<CardPayment>(Options),
                    "Mobile Wallet" => w.Data.Deserialize<MobileWalletPayment>(Options),
                    _               => null
                };
                if (p != null) result.Add(p);
            }
            return result;
        }

        public static void SaveUsers(List<Employee> employees) => Save(employees, "employees.json");
        public static List<Employee> LoadUsers()
        {
            var wrappers = Load<List<UserWrapper>>("employees.json");
            var result = new List<Employee>();
            foreach (var w in wrappers)
            {
                Employee e = w.Role == "Admin"
                    ? w.Data.Deserialize<Admin>(Options)
                    : w.Data.Deserialize<Employee>(Options);
                if (e != null) result.Add(e);
            }
            return result;
        }

        public static void SaveUsersTyped(List<Employee> emps)
        {
            var list = new List<UserWrapper>();
            foreach (var e in emps)
                list.Add(new UserWrapper { Role = e.Role.ToString(), Data = JsonSerializer.SerializeToElement(e, e.GetType(), Options) });
            Save(list, "employees.json");
        }
    }

    // Wrapper classes for polymorphic JSON
    public class VehicleWrapper { public string Type { get; set; } public JsonElement Data { get; set; } }
    public class PaymentWrapper  { public string Type { get; set; } public JsonElement Data { get; set; } }
    public class UserWrapper     { public string Role { get; set; } public JsonElement Data { get; set; } }

    // Custom converters (pass-through; real polymorphism handled by wrappers)
    public class VehicleConverter : JsonConverter<Vehicle>
    {
        public override Vehicle Read(ref Utf8JsonReader reader, Type t, JsonSerializerOptions o) => null;
        public override void Write(Utf8JsonWriter writer, Vehicle value, JsonSerializerOptions o)
            => JsonSerializer.Serialize(writer, value, value.GetType(), o);
    }

    public class PaymentConverter : JsonConverter<Payment>
    {
        public override Payment Read(ref Utf8JsonReader reader, Type t, JsonSerializerOptions o) => null;
        public override void Write(Utf8JsonWriter writer, Payment value, JsonSerializerOptions o)
            => JsonSerializer.Serialize(writer, value, value.GetType(), o);
    }
}
