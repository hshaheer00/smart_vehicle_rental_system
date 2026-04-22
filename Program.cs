using System;
using SmartVehicleRental;
using SmartVehicleRental.Data;
using SmartVehicleRental.Utilities;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Smart Vehicle Rental Management System";
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        try
        {
            // Initialize data store (loads from JSON or seeds defaults)
            var _ = DataStore.Instance;

            // Launch menu system
            var menu = new MenuSystem();
            menu.Run();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[FATAL ERROR] {ex.Message}");
            Console.WriteLine(ex.StackTrace);
            Console.ResetColor();
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
