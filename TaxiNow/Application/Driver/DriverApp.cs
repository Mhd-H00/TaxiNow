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
            var lang = LanguageService.Current;
            _currentDriver = GetDriverById();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n╔══════════════════════════════════════╗");
                Console.WriteLine($"║  🚕 {lang.GetText("driver_menu"),-33}║");
                Console.WriteLine($"║  {lang.GetText("welcome"),-37}║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║  1. {lang.GetText("view_fatigue"),-33}║");
                Console.WriteLine($"║  2. {lang.GetText("view_bookings"),-33}║");
                Console.WriteLine($"║  3. {lang.GetText("view_vehicle"),-33}║");
                Console.WriteLine($"║  4. {lang.GetText("view_performance"),-33}║");
                Console.WriteLine($"║  5. {lang.GetText("toggle_shift"),-33}║");
                Console.WriteLine($"║  q. {lang.GetText("logout"),-33}║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write($"\n{lang.GetText("choice")} ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": ViewFatigueStatus(); break;
                    case "2": ViewAvailableBookings(); break;
                    case "3": ViewVehicleInfo(); break;
                    case "4": ViewPerformance(); break;
                    case "5": ToggleShift(); break;
                    case "q":
                        Console.WriteLine(lang.GetText("logging_out"));
                        return;
                    default:
                        Console.WriteLine(lang.GetText("invalid_choice"));
                        break;
                }
            }
        }

        private void ViewFatigueStatus()
{
    var lang = LanguageService.Current;
    Console.WriteLine();
    Console.WriteLine("📊 " + lang.GetText("fatigue_checking"));
    if (_currentDriver is not null)
    {
        var level = _fatigueMonitoringService
            .CheckDriverFatigue(_currentDriver);
        Console.WriteLine(lang.GetText("fatigue_level") + $" {level}");
    }
}

private void ViewAvailableBookings()
{
    var lang = LanguageService.Current;
    Console.WriteLine();
    Console.WriteLine("📋 " + lang.GetText("view_bookings") + ":");
    var bookings = _bookingService.GetAllBookings()
        .Where(b => b.AssignedDriverId == null).ToList();
    if (bookings.Count == 0)
    {
        Console.WriteLine(lang.GetText("no_bookings"));
        return;
    }
    foreach (var b in bookings)
    {
        Console.WriteLine($"  #{b.Id} | {b.PickupLocation} → {b.Destination}");
        Console.WriteLine($"  {lang.GetText("passengers")} {b.NumberOfPassengers}");
        Console.WriteLine($"  {lang.GetText("estimated_price")} {b.EstimatedPrice:F2} NOK\n");
    }
}

private void ViewVehicleInfo()
{
    var lang = LanguageService.Current;
    Console.WriteLine();
    if (_currentDriver is null) { Console.WriteLine(lang.GetText("not_found")); return; }
    var vehicle = _vehicleService.GetAllVehicles()
        .FirstOrDefault(v => v.OwnerId == _currentDriver.Id);
    if (vehicle is not null)
    {
        Console.WriteLine($"  {vehicle.LicensePlate} | {vehicle.Model} | {vehicle.Color} | {vehicle.Year}");
        Console.WriteLine($"  {(vehicle.IsAvailable ? lang.GetText("yes_text") : lang.GetText("no_text"))}");
    }
    else Console.WriteLine(lang.GetText("no_vehicle"));
}

private void ViewPerformance()
{
    var lang = LanguageService.Current;
    Console.WriteLine();
    if (_currentDriver is not null)
    {
        Console.WriteLine($"  {lang.GetText("total_trips")} {_currentDriver.TotalTripsCompleted}");
        Console.WriteLine($"  {lang.GetText("rating")} {_currentDriver.Rating:F1}/5.0");
        Console.WriteLine($"  {lang.GetText("on_duty")} {(_currentDriver.IsOnDuty ? lang.GetText("yes_text") : lang.GetText("no_text"))}");
        Console.WriteLine($"  {lang.GetText("today_earnings")} {_currentDriver.TodayEarnings:F2} NOK");
    }
}

private void ToggleShift()
{
    var lang = LanguageService.Current;
    Console.WriteLine();
    if (_currentDriver is not null)
    {
        if (_currentDriver.IsOnDuty)
        {
            Console.WriteLine(lang.GetText("shift_ending"));
            _currentDriver.EndWorkDay();
            Console.WriteLine("✅ " + lang.GetText("shift_ended"));
        }
        else
        {
            Console.WriteLine(lang.GetText("shift_starting"));
            _currentDriver.StartWorkDay();
            Console.WriteLine("✅ " + lang.GetText("shift_started"));
        }
    }
}
    }
}
