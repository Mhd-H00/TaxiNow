using System;
using System.Text.Json.Serialization;
using TaxiNow.Enums;

namespace TaxiNow.Models
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(MiniBus), "minibus")]
    [JsonDerivedType(typeof(StandardCar), "standardcar")]
    [JsonDerivedType(typeof(SevenSeaterCar), "sevenseatercar")]

    public abstract class Vehicle
    {
        public int Id { get; set; }
        public DriverId OwnerId { get; init; }
        public TaxiType Type { get; init; }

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
                    throw new ArgumentException(
                        "LicensePlate should have 7 characters",
                        nameof(value));
                _licensePlate = value;
            }
        }

        private int _year;
        public int Year
        {
            get => _year;
            set
            {
                if (value < 2000 || value > DateTime.Now.Year)
                    throw new ArgumentException(
                        $"Year must be between 2000 and {DateTime.Now.Year}.",
                        nameof(Year));
                _year = value;
            }
        }

        public string Model { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public bool IsSmokeFree { get; set; } = true;
        public bool HasPetHair { get; set; } = false;
        public bool HasAirFreshener { get; set; } = false;

        protected Vehicle(DriverId ownerId, string model,
            TaxiType taxiType, string licenseplate)
        {
            OwnerId = ownerId;
            Model = model;
            Type = taxiType;
            LicensePlate = licenseplate;
        }

        public abstract string GetVehicleInfo();
        public abstract decimal CalculatePrice(double km);
        public abstract bool CanAcceptPassengers(int count);
    }
}