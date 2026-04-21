using System;
using System.Linq;
using TaxiNow.Application.Shared;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application
{
    public class DriverApp : ApplicationBase
    {
        private readonly DriverService _driverService;
        private readonly BookingService _bookingService;
        private readonly VehicleService _vehicleService;
        private readonly FatigueMonitoringService _fatigueMonitoringService;
        private Driver? _currentDriver;

        public DriverApp(
            UserService userService,
            DriverService driverService,
            BookingService bookingService,
            VehicleService vehicleService,
            FatigueMonitoringService fatigueMonitoringService)
            : base(userService)
        {
            _driverService = driverService;
            _bookingService = bookingService;
            _vehicleService = vehicleService;
            _fatigueMonitoringService = fatigueMonitoringService;
        }

        public void DriverMenu()
        {
            _currentDriver = GetDriverById();
            
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine($"🚕 Driver Menu - Welcome {_currentDriver.Name}");
                Console.WriteLine("""
                1. View Fatigue Status
                2. View Available Bookings
                3. View My Vehicle Info
                4. View My Performance
                5. Start/End Shift
                q. Logout
                """);
                Console.WriteLine();

                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewFatigueStatus();
                        break;

                    case "2":
                        ViewAvailableBookings();
                        break;

                    case "3":
                        ViewVehicleInfo();
                        break;

                    case "4":
                        ViewPerformance();
                        break;

                    case "5":
                        ToggleShift();
                        break;

                    case "q":
                        Console.WriteLine("Logging out...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }

        private void ViewFatigueStatus()
        {
            Console.WriteLine();
            Console.WriteLine("📊 Checking Fatigue Status...");
            if (_currentDriver is not null)
            {
                var fatigueLevel = _fatigueMonitoringService.CheckDriverFatigue(_currentDriver);
                Console.WriteLine($"Current Fatigue Level: {fatigueLevel}");
            }
        }

        private void ViewAvailableBookings()
        {
            Console.WriteLine();
            Console.WriteLine("📋 Available Bookings:");
            
            var allBookings = _bookingService.GetAllBookings();
            var availableBookings = allBookings
                .Where(b => b.AssignedDriverId == null)
                .ToList();

            if (availableBookings.Count == 0)
            {
                Console.WriteLine("No available bookings at the moment.");
                return;
            }

            foreach (var booking in availableBookings)
            {
                Console.WriteLine($"  • Booking #{booking.Id}");
                Console.WriteLine($"    From: {booking.PickupLocation}");
                Console.WriteLine($"    To: {booking.Destination}");
                Console.WriteLine($"    Passengers: {booking.NumberOfPassengers}");
                Console.WriteLine($"    Estimated Price: {booking.EstimatedPrice:C}");
                Console.WriteLine();
            }
        }

        private void ViewVehicleInfo()
        {
            Console.WriteLine();
            Console.WriteLine("🚗 My Vehicle Information:");

            if (_currentDriver is null)
            {
                Console.WriteLine("Unable to retrieve driver information.");
                return;
            }

            var allVehicles = _vehicleService.GetAllVehicles();
            var myVehicle = allVehicles.FirstOrDefault(v => v.Owner.Id == _currentDriver.Id);
            
            if (myVehicle is not null)
            {
                Console.WriteLine($"  License Plate: {myVehicle.LicensePlate}");
                Console.WriteLine($"  Type: {myVehicle.Type}");
                Console.WriteLine($"  Model: {myVehicle.Model}");
                Console.WriteLine($"  Color: {myVehicle.Color}");
                Console.WriteLine($"  Year: {myVehicle.Year}");
                Console.WriteLine($"  Status: {(myVehicle.IsAvailable ? "Available" : "Not Available")}");
            }
            else
            {
                Console.WriteLine("No vehicle assigned to you.");
            }
        }

        private void ViewPerformance()
        {
            Console.WriteLine();
            Console.WriteLine("⭐ My Performance Metrics:");
            if (_currentDriver is not null)
            {
                Console.WriteLine($"  Total Trips Completed: {_currentDriver.TotalTripsCompleted}");
                Console.WriteLine($"  Rating: {_currentDriver.Rating:F1}/5.0");
                Console.WriteLine($"  On Duty: {(_currentDriver.IsOnDuty ? "Yes" : "No")}");
                Console.WriteLine($"  Today's Earnings: {_currentDriver.TodayEarnings:C}");
            }
        }

        private void ToggleShift()
        {
            Console.WriteLine();
            if (_currentDriver is not null)
            {
                if (_currentDriver.IsOnDuty)
                {
                    Console.WriteLine("Ending shift...");
                    _currentDriver.EndWorkDay();
                    Console.WriteLine("✅ Shift ended. See you tomorrow!");
                }
                else
                {
                    Console.WriteLine("Starting shift...");
                    _currentDriver.StartWorkDay();
                    Console.WriteLine("✅ Shift started. Good luck out there!");
                }
            }
        }
    }
}
