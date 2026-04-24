using TaxiNow.Enums;

namespace TaxiNow.Models
{
    public class SevenSeaterCar : Vehicle
    {
        public int MaxPassengers { get; set; } = 6;
        public bool HasExtraLuggage { get; set; }

        public SevenSeaterCar(DriverId ownerId, string model, string licenseplate) 
            : base(ownerId, model, TaxiType.SevenSeater, licenseplate)
        {
            MaxPassengers = 6; // 7 seats total: 1 driver + 6 passengers
            
        }

        public override string GetVehicleInfo()
        {
            return $"Seven Seater Car\n" +
                   $"Model: {Model}\n" +
                   $"License Plate: {LicensePlate}\n" +
                   $"Color: {Color}\n" +
                   $"Year: {Year}\n" +
                   $"Max Passengers: {MaxPassengers}\n" +
                   $"Extra Luggage Space: {(HasExtraLuggage ? "Yes" : "No")}";
        }

        public override decimal CalculatePrice(double km)
        {
            const decimal basePrice = 35m; // 35 NOK/km
            return (decimal)km * basePrice;
        }

        public override bool CanAcceptPassengers(int count)
        {
            return count > 0 && count <= MaxPassengers;
        }

        public string GetPassengerCapacityInfo()
        {
            return $"This seven-seater vehicle can accommodate up to {MaxPassengers} passengers" +
                   (HasExtraLuggage ? " with extra luggage space available." : ".");
        }
    }
}