using System;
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
        public DriverId OwnerId { get; init; }
        public TaxiType Type { get; init; }

        // License plate can be null or empty, but if provided, it must be exactly 7 characters long
        private string? _licensePlate;
        public string? LicensePlate 
        {
            get => _licensePlate;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _licensePlate = null;
                    return;
                }

                if (value.Length != 7)
                    throw new ArgumentException("LicensePlate should have 7 characters", nameof(value));

                _licensePlate = value;
            }
        }
        public string Model { get; set; } 
        public string Color { get; set; } = string.Empty;

        // Year can be null, but if provided, it must be between 1800 and the current year.
        private int? _year;
        public int? Year
        {
            get => _year;
            set
            {
                if (value is not null && (value < 1800 || value > DateTime.Now.Year))
                    throw new ArgumentException("This year is not valid.", nameof(value));

                _year = value;
            }
        }

        public bool IsAvailable { get; set; } = true;
        
        
        public bool IsSmokeFree { get; set; } = true;
        public bool HasPetHair { get; set; } = false;
        
        public bool HasAirFreshener { get; set; } = false;

        protected Vehicle(DriverId ownerId, string model, TaxiType TaxiType, string licenseplate)
        {
            OwnerId = ownerId;
            Model = model;
            Type = TaxiType;
            LicensePlate = licenseplate;
        }



        public abstract string GetVehicleInfo();
        public abstract decimal CalculatePrice(double km);
        public abstract bool CanAcceptPassengers(int count);
    }
}