namespace TaxiNow.Models
{
    public abstract class Vehicle
    
    {
        public int Id { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Year { get; set; }
        public bool IsAvailable { get; set; } = true;
        
        
        public bool IsSmokeFree { get; set; } = true;
        public bool HasPetHair { get; set; } = false;
        
        public bool HasAirFreshener { get; set; } = false;

        public abstract string GetVehicleInfo();
        public abstract decimal CalculatePrice(double km);
        public abstract bool CanAcceptPassengers(int count);
    }
}