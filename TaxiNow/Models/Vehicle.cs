namespace TaxiNow.Models
{
    public abstract class Vehicle
    {
        public int Id { get; set; }
        public string LicensePlate { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public int Year { get; set; }

        public abstract string GetVehicleInfo();
        public abstract decimal CalculatePrice(double km);
        public abstract bool CanAcceptPassengers(int count);
    }
}