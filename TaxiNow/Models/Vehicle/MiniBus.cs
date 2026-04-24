using TaxiNow.Enums;

namespace TaxiNow.Models
{
    public class MiniBus : Vehicle
    {
        public int MaxPassengers { get; set; } = 15;
        public bool HasWheelchairAccess { get; set; }
        public bool HasLuggageCompartment { get; set; }
        public bool IsAirConditioned { get; set; }

        public MiniBus(DriverId ownerId, string model, string licenseplate) 
            : base(ownerId, model, TaxiType.MiniBus, licenseplate)
        {
            MaxPassengers = 15; // 16 seats total: 1 driver + 15 passengers
        }

        public override string GetVehicleInfo()
        {
            return $"Mini Bus\n" +
                   $"Model: {Model}\n" +
                   $"License Plate: {LicensePlate}\n" +
                   $"Color: {Color}\n" +
                   $"Year: {Year}\n" +
                   $"Max Passengers: {MaxPassengers}\n" +
                   $"Wheelchair Access: {(HasWheelchairAccess ? "Yes" : "No")}\n" +
                   $"Luggage Compartment: {(HasLuggageCompartment ? "Yes" : "No")}\n" +
                   $"Air Conditioned: {(IsAirConditioned ? "Yes" : "No")}";
        }

        public override decimal CalculatePrice(double km)
        {
            const decimal basePrice = 50m; // 50 NOK/km
            return (decimal)km * basePrice;
        }

        public override bool CanAcceptPassengers(int count)
        {
            return count > 0 && count <= MaxPassengers;
        }

        public string GetAccessibilityInfo()
        {
            string accessibilityFeatures = "Accessibility Features:\n";
            accessibilityFeatures += $"- Wheelchair Access: {(HasWheelchairAccess ? "Available" : "Not Available")}\n";
            accessibilityFeatures += $"- Luggage Compartment: {(HasLuggageCompartment ? "Available" : "Not Available")}\n";
            accessibilityFeatures += $"- Air Conditioning: {(IsAirConditioned ? "Available" : "Not Available")}";
            
            return accessibilityFeatures;
        }
    }
}