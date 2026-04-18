using System.Text.Json.Serialization;
using TaxiNow.Enums;

namespace TaxiNow.Models
{

    // Added to avoid needing to create and read from multiple vehicle repos for each vehicle type.
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(MiniBus), "minibus")]
    [JsonDerivedType(typeof(StandardCar), "standardcar")]
    [JsonDerivedType(typeof(SevenSeaterCar), "sevenseatercar")]

    public abstract class Vehicle 
    {
        public int Id { get; set; }

        // Refrence to drivers id
        public Driver Owner { get; init; }
        public VehicleType Type { get; init; }
        public string LicensePlate { get; set; } = string.Empty;
        public string Model { get; set; } 
        public string Color { get; set; } = string.Empty;
        public int Year { get; set; }
        public bool IsAvailable { get; set; } = true;
        
        
        public bool IsSmokeFree { get; set; } = true;
        public bool HasPetHair { get; set; } = false;
        
        public bool HasAirFreshener { get; set; } = false;

        protected Vehicle(Driver owner, string model, VehicleType vehicleType)
        {
            Owner = owner;
            Model = model;
            Type = vehicleType;
        }



        public abstract string GetVehicleInfo();
        public abstract decimal CalculatePrice(double km);
        public abstract bool CanAcceptPassengers(int count);
    }
}