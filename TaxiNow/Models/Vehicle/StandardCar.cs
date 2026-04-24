using TaxiNow.Enums;

namespace TaxiNow.Models
{
    public class StandardCar : Vehicle
    {
        public int MaxPassengers { get; set; } = 4;

        public StandardCar(DriverId ownerId, string model, string licenseplate) 
            : base(ownerId, model, TaxiType.Standard, licenseplate)
        {
            MaxPassengers = 4;
        }

        public override string GetVehicleInfo()
        {
            return $"Standard Car - {Type}\n" +
                   $"Model: {Model}\n" +
                   $"License Plate: {LicensePlate}\n" +
                   $"Color: {Color}\n" +
                   $"Year: {Year}\n" +
                   $"Max Passengers: {MaxPassengers}";
        }

        public override decimal CalculatePrice(double km)
        {
            const decimal basePrice = 25m; // 25 NOK/km
            return (decimal)km * basePrice;
        }

        public override bool CanAcceptPassengers(int count)
        {
            return count > 0 && count <= MaxPassengers;
        }
    }
}