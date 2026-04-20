using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Models;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Repositories;

namespace TaxiNow.Services
{
    public class VehicleService
    {
        private readonly IRepository<Vehicle> _vehicleRepository;
        private readonly IRepository<Driver> _driverRepository;
        private List<Vehicle> _vehicles;
        private const string JsonFilePath = "Data/vehicles.json";

        public VehicleService(IRepository<Vehicle> vehicleRepository,
            IRepository<Driver> driverRepository)
        {
            _driverRepository = driverRepository;
            _vehicleRepository = vehicleRepository;
            _vehicles = new List<Vehicle>();
        }

        // Register new vehicle
        public void RegisterVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle), "Vehicle cannot be null.");

            if (_vehicleRepository.GetAll().Any(v => v.LicensePlate == vehicle.LicensePlate))
                throw new InvalidOperationException($"Vehicle with license plate {vehicle.LicensePlate} already exists.");

            _vehicleRepository.Add(vehicle);
        }

        // Assign vehicle to driver
        public bool AssignVehicleToDriver(string licensePlate, Driver driver)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                throw new ArgumentException("License plate cannot be empty.", nameof(licensePlate));

            if (driver == null)
                throw new ArgumentNullException(nameof(driver), "Driver cannot be null.");

            var vehicle = _vehicleRepository.GetAll().FirstOrDefault(v => v.LicensePlate == licensePlate);
            if (vehicle == null)
                return false;

            // You can extend this to store the assignment in a separate collection
            // For now, we just return true if vehicle exists
            return true;
        }

        // Get vehicles by type
        public List<T> GetAvailableVehiclesByType<T>() where T : Vehicle
        {
            return _vehicleRepository.GetAll()
                .OfType<T>()
                .Where(v => v.Owner.IsAvailable == true)
                .ToList();
        }


        // Get all available seven-seaters
        public List<SevenSeaterCar> GetAllAvailableSevenSeaters()
        {
            return _vehicleRepository.GetAll()
                .OfType<SevenSeaterCar>()
                .Where(v => v.Owner.IsAvailable == true)
                .ToList();
        }

        // Get all available mini buses
        public List<MiniBus> GetAllAvailableMiniBuses()
        {
            return _vehicleRepository.GetAll()
                .OfType<MiniBus>()
                .Where(v => v.Owner.IsAvailable ==true)
                .ToList();
        }


        // Get all available mini buses
        public List<StandardCar> GetAllAvailableStandardCars()
        {
            return _vehicleRepository.GetAll()
                .OfType<StandardCar>()
                .Where(v => v.Owner.IsAvailable == true)
                .ToList();
        }

        // Get all available rosa taxies
        public List<Vehicle> GetAllAvailablePinkTaxies()
        {
            return _vehicleRepository.GetAll()
                .Where(v => v.Owner.IsAvailable == true && v.Owner.Gender == Gender.Female)
                .ToList();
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
            if (customerAllergies.Contains(AllergyType.PetHair))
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

            var vehicle = _vehicleRepository.GetAll().FirstOrDefault(v => v.LicensePlate == licensePlate);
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
            return _vehicleRepository.GetAll().ToList();
        }

        // Get vehicle by license plate
        public Vehicle? GetVehicleByLicensePlate(string licensePlate)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                throw new ArgumentException("License plate cannot be empty.", nameof(licensePlate));

            return _vehicleRepository.GetAll().FirstOrDefault(v => v.LicensePlate == licensePlate);
        }

        // Get vehicle count
        public int GetVehicleCount()
        {
            return _vehicleRepository.GetAll().Count;
        }

        // Adds a new Seven seated car with owner
        public void AddSevenSeaterCar(Driver owner, string model)
        {
            var vehicles = _vehicleRepository.GetAll();

            var vehicle = new SevenSeaterCar(owner, model);
            _vehicleRepository.Add(vehicle);
        }

        // Adds a new minibus car with owner
        public void Minibus(Driver owner, string model)
        {
            var vehicles = _vehicleRepository.GetAll();

            var vehicle = new MiniBus(owner, model);
            _vehicleRepository.Add(vehicle);
        }

        // Adds a new car with owner
        public void StandardCar(Driver owner, string model)
        {
            var vehicles = _vehicleRepository.GetAll();

            var vehicle = new StandardCar(owner, model);
            _vehicleRepository.Add(vehicle);
        }


    }
}