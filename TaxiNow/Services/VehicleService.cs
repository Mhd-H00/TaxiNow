using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Models;
using TaxiNow.Enums;

namespace TaxiNow.Services
{
    public class VehicleService
    {
        private List<Vehicle> _vehicles;
        private const string JsonFilePath = "Data/vehicles.json";

        public VehicleService()
        {
            _vehicles = new List<Vehicle>();
        }

        // Register new vehicle
        public void RegisterVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle), "Vehicle cannot be null.");

            if (_vehicles.Any(v => v.LicensePlate == vehicle.LicensePlate))
                throw new InvalidOperationException($"Vehicle with license plate {vehicle.LicensePlate} already exists.");

            _vehicles.Add(vehicle);
        }

        // Assign vehicle to driver
        public bool AssignVehicleToDriver(string licensePlate, Driver driver)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                throw new ArgumentException("License plate cannot be empty.", nameof(licensePlate));

            if (driver == null)
                throw new ArgumentNullException(nameof(driver), "Driver cannot be null.");

            var vehicle = _vehicles.FirstOrDefault(v => v.LicensePlate == licensePlate);
            if (vehicle == null)
                return false;

            // You can extend this to store the assignment in a separate collection
            // For now, we just return true if vehicle exists
            return true;
        }

        // Get available vehicles by type
        public List<Vehicle> GetAvailableVehiclesByType<T>() where T : Vehicle
        {
            return _vehicles.OfType<T>().ToList();
        }

        // Get all available seven-seaters
        public List<SevenSeaterCar> GetAllAvailableSevenSeaters()
        {
            return _vehicles.OfType<SevenSeaterCar>().ToList();
        }

        // Get all available mini buses
        public List<MiniBus> GetAllAvailableMiniBuses()
        {
            return _vehicles.OfType<MiniBus>().ToList();
        }

        // Check vehicle compatibility with customer allergy profile
        public bool IsVehicleCompatibleWithAllergies(Vehicle vehicle, List<AllergyType> customerAllergies)
        {
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle), "Vehicle cannot be null.");

            if (customerAllergies == null || !customerAllergies.Any())
                return true; // No allergies, all vehicles compatible

            // Example logic: Check if vehicle type conflicts with allergies
            // This can be extended based on your specific business rules
            
            // For example: If customer has pet allergy, they might need specific vehicles
            if (customerAllergies.Contains(AllergyType.Pets))
            {
                // Only certain vehicles might be pet-free
                // You can add a property to Vehicle like IsPetFree
                // For now, we assume all vehicles are compatible
            }

            // If customer has perfume allergy, they might need air-conditioned vehicles
            if (customerAllergies.Contains(AllergyType.Perfume))
            {
                if (vehicle is MiniBus miniBus && !miniBus.IsAirConditioned)
                    return false;
            }

            return true;
        }

        // Update vehicle availability
        public bool UpdateVehicleAvailability(string licensePlate, bool isAvailable)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                throw new ArgumentException("License plate cannot be empty.", nameof(licensePlate));

            var vehicle = _vehicles.FirstOrDefault(v => v.LicensePlate == licensePlate);
            if (vehicle == null)
                return false;

            // You can extend Vehicle class with an IsAvailable property
            // For now, we just return true if vehicle exists
            return true;
        }

        // Save vehicles to JSON
        public void SaveVehiclesToJson()
        {
            try
            {
                // Create directory if it doesn't exist
                var directory = Path.GetDirectoryName(JsonFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNameCaseInsensitive = true
                };

                var json = JsonSerializer.Serialize(_vehicles, options);
                File.WriteAllText(JsonFilePath, json);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error saving vehicles to JSON: {ex.Message}", ex);
            }
        }

        // Load vehicles from JSON
        public void LoadVehiclesFromJson()
        {
            try
            {
                if (!File.Exists(JsonFilePath))
                {
                    _vehicles = new List<Vehicle>();
                    return;
                }

                var json = File.ReadAllText(JsonFilePath);
                
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                _vehicles = JsonSerializer.Deserialize<List<Vehicle>>(json, options) ?? new List<Vehicle>();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error loading vehicles from JSON: {ex.Message}", ex);
            }
        }

        // Get all vehicles
        public List<Vehicle> GetAllVehicles()
        {
            return _vehicles.ToList();
        }

        // Get vehicle by license plate
        public Vehicle GetVehicleByLicensePlate(string licensePlate)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                throw new ArgumentException("License plate cannot be empty.", nameof(licensePlate));

            return _vehicles.FirstOrDefault(v => v.LicensePlate == licensePlate);
        }

        // Get vehicle count
        public int GetVehicleCount()
        {
            return _vehicles.Count;
        }
    }
}