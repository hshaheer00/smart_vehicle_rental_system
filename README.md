# Smart Vehicle Rental Management System
### C# Console Application — BSCS Final Year Project

---

## How to Run

**Prerequisites:** .NET 8.0 SDK or later  
Download: https://dotnet.microsoft.com/download

```bash
cd SmartVehicleRental
dotnet run
```

Or build a release binary:
```bash
dotnet publish -c Release -o ./out
./out/SmartVehicleRental
```

---

## Default Login Credentials

| Role     | Username  | Password  |
|----------|-----------|-----------|
| Admin    | admin     | admin123  |
| Employee | employee1 | emp123    |
| Employee | employee2 | emp123    |

---

## Project Structure

```
SmartVehicleRental/
├── Interfaces/
│   └── IInterfaces.cs        — IRentable, IPayable, IReportable, ILoyaltyTrackable
├── Models/
│   ├── Enums.cs              — All system enumerations
│   ├── Vehicle.cs            — Vehicle (abstract) + Car, Bike, Van, LuxuryCar
│   ├── Person.cs             — Person (abstract) + Customer, Employee, Admin
│   └── RentalPayment.cs      — Rental, Fine, Reservation, Payment hierarchy
├── Services/
│   ├── AuthService.cs        — Login, logout, role check
│   ├── CustomerService.cs    — Customer CRUD, search, loyalty
│   ├── VehicleService.cs     — Vehicle CRUD, filter, search, recommendations
│   ├── RentalService.cs      — Booking, return, fine calc, reservations
│   └── PaymentService.cs     — Payment processing, revenue calculation
├── Reports/
│   └── ReportService.cs      — 8 report types + analytics dashboard
├── Data/
│   └── DataStore.cs          — Singleton in-memory store + JSON seed
├── Utilities/
│   ├── ConsoleUI.cs          — Output helpers, menus, colour formatting
│   └── FileHandler.cs        — JSON save/load with polymorphic wrappers
├── MenuSystem.cs             — All Admin and Employee console menus
├── Program.cs                — Application entry point
└── SmartVehicleRental.csproj — .NET 8.0 project file
```

---

## OOP Concepts

| Concept       | Where Used                                                    |
|---------------|---------------------------------------------------------------|
| Encapsulation | Private fields + validating properties in all Model classes   |
| Inheritance   | Vehicle→Car/Bike/Van/LuxuryCar, Person→Customer/Employee/Admin, Payment→Cash/Card/Wallet |
| Polymorphism  | CalculateRentalCost(), CalculateLateFine(), ProcessPayment() differ by type |
| Abstraction   | abstract Vehicle, abstract Payment, abstract Person; IRentable, IPayable, IReportable interfaces |

---

## Data Persistence

All data is saved automatically to `Data/*.json` files:
- `customers.json`
- `vehicles.json`
- `rentals.json`
- `payments.json`
- `fines.json`
- `reservations.json`
- `employees.json`

Data survives application restarts. Delete the JSON files to reset to demo data.

---

*Developed for KICSIT — Department of Computer Science*
