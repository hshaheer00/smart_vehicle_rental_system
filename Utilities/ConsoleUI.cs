using System;
using System.Text.RegularExpressions;

namespace SmartVehicleRental.Utilities
{
    public static class ConsoleUI
    {
        private static readonly string Divider = new string('═', 60);
        private static readonly string ThinLine = new string('─', 60);

        public static void Header(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n{Divider}");
            int pad = (60 - title.Length) / 2;
            Console.WriteLine($"{new string(' ', Math.Max(0, pad))}{title}");
            Console.WriteLine(Divider);
            Console.ResetColor();
        }

        public static void Section(string text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n{ThinLine}");
            Console.WriteLine($"  {text}");
            Console.WriteLine(ThinLine);
            Console.ResetColor();
        }

        public static void Success(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  [✓] {msg}");
            Console.ResetColor();
        }

        public static void Error(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  [✗] {msg}");
            Console.ResetColor();
        }

        public static void Warning(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  [!] {msg}");
            Console.ResetColor();
        }

        public static void Info(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"  [i] {msg}");
            Console.ResetColor();
        }

        public static void Print(string msg) => Console.WriteLine($"  {msg}");

        public static string Ask(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"  {prompt}: ");
            Console.ResetColor();
            return Console.ReadLine()?.Trim() ?? "";
        }

        public static string AskPassword(string prompt)
        {
            Console.Write($"  {prompt}: ");
            string pass = "";
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    pass += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
                {
                    pass = pass[..^1];
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return pass;
        }

        public static int MenuChoice(int min, int max)
        {
            while (true)
            {
                Console.Write("  Enter choice: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int choice) && choice >= min && choice <= max)
                    return choice;
                Error($"Invalid choice. Enter a number between {min} and {max}.");
            }
        }

        public static void Pause()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\n  Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey(true);
        }

        public static bool Confirm(string prompt)
        {
            string ans = Ask($"{prompt} (y/n)").ToLower();
            return ans == "y" || ans == "yes";
        }

        public static void MenuItem(int num, string text)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"  [{num}] ");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }

    public static class Validator
    {
        public static bool IsValidCNIC(string cnic)
        {
            string clean = cnic.Replace("-", "").Trim();
            return Regex.IsMatch(clean, @"^\d{13}$");
        }

        public static bool IsValidPhone(string phone)
            => Regex.IsMatch(phone.Trim(), @"^03\d{9}$");

        public static bool IsValidDate(string input, out DateTime date)
            => DateTime.TryParse(input, out date);

        public static bool IsValidDecimal(string input, out decimal value)
            => decimal.TryParse(input, out value) && value >= 0;

        public static bool IsValidInt(string input, out int value)
            => int.TryParse(input, out value) && value >= 0;

        public static DateTime AskDate(string prompt, DateTime? minDate = null)
        {
            while (true)
            {
                string input = ConsoleUI.Ask($"{prompt} (dd/MM/yyyy)");
                if (DateTime.TryParseExact(input, "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime dt))
                {
                    if (minDate.HasValue && dt < minDate.Value)
                    {
                        ConsoleUI.Error($"Date must be on or after {minDate.Value:dd/MM/yyyy}.");
                        continue;
                    }
                    return dt;
                }
                ConsoleUI.Error("Invalid date. Use dd/MM/yyyy format.");
            }
        }

        public static decimal AskDecimal(string prompt, decimal min = 0)
        {
            while (true)
            {
                string input = ConsoleUI.Ask(prompt);
                if (decimal.TryParse(input, out decimal value) && value >= min)
                    return value;
                ConsoleUI.Error($"Enter a valid number >= {min}.");
            }
        }

        public static int AskInt(string prompt, int min = 0, int max = int.MaxValue)
        {
            while (true)
            {
                string input = ConsoleUI.Ask(prompt);
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;
                ConsoleUI.Error($"Enter a valid integer between {min} and {max}.");
            }
        }
    }

    public static class IdGenerator
    {
        private static int _counter = 1000;

        public static string NewCustomerId()  => $"CUST-{++_counter}";
        public static string NewVehicleId()   => $"VEH-{++_counter}";
        public static string NewRentalId()    => $"RNT-{++_counter}";
        public static string NewPaymentId()   => $"PAY-{++_counter}";
        public static string NewFineId()      => $"FIN-{++_counter}";
        public static string NewReservationId() => $"RES-{++_counter}";
        public static string NewEmployeeId()  => $"EMP-{++_counter}";
    }
}
