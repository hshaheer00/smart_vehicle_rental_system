namespace SmartVehicleRental.Models
{
    public enum VehicleStatus
    {
        Available,
        Rented,
        UnderMaintenance,
        Reserved
    }

    public enum VehicleType
    {
        Car,
        Bike,
        Van,
        LuxuryCar
    }

    public enum FuelType
    {
        Petrol,
        Diesel,
        Electric,
        Hybrid,
        CNG
    }

    public enum RentalStatus
    {
        Active,
        Completed,
        Cancelled,
        Overdue
    }

    public enum PaymentStatus
    {
        Pending,
        Paid,
        Refunded,
        Failed
    }

    public enum UserRole
    {
        Admin,
        Employee
    }

    public enum Season
    {
        Regular,
        Weekend,
        Holiday,
        PeakSeason
    }
}
