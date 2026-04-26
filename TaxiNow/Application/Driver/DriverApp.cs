using System;
using System.Linq;
using TaxiNow.Application.Shared;
using TaxiNow.Enums;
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
        private readonly VerificationService _verificationService;
        private readonly EmergencyService _emergencyService;
        private Driver? _currentDriver;

        public DriverApp(
            UserService userService,
            DriverService driverService,
            BookingService bookingService,
            VehicleService vehicleService,
            FatigueMonitoringService fatigueMonitoringService,
            VerificationService verificationService,
            EmergencyService emergencyService)
            : base(userService)
        {
            _driverService = driverService;
            _bookingService = bookingService;
            _vehicleService = vehicleService;
            _fatigueMonitoringService = fatigueMonitoringService;
            _verificationService = verificationService;
            _emergencyService = emergencyService;
        }

        public void DriverMenu(Driver? loggedInDriver = null)
        {
            var lang = LanguageService.Current;

            if (loggedInDriver != null)
                _currentDriver = loggedInDriver;
            else
                _currentDriver = GetDriverById();

            if (_currentDriver == null) return;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n╔══════════════════════════════════════╗");
                Console.WriteLine($"║  🚕 {lang.GetText("driver_menu"),-33}║");
                Console.WriteLine($"║  {lang.GetText("welcome"),-37}║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║  1. {lang.GetText("toggle_shift"),-33}║");
                Console.WriteLine($"║  2. {lang.GetText("view_fatigue"),-33}║");
                Console.WriteLine($"║  3. {lang.GetText("view_bookings"),-33}║");
                Console.WriteLine($"║  4. {lang.GetText("view_vehicle"),-33}║");
                Console.WriteLine($"║  5. {lang.GetText("view_performance"),-33}║");
                Console.WriteLine($"║  6. {lang.GetText("verification_history"),-33}║");
                Console.WriteLine($"║  7. 🚨 {lang.GetText("emergency_btn"),-31}║");
                Console.WriteLine($"║  q. {lang.GetText("logout"),-33}║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write($"\n{lang.GetText("choice")} ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ToggleShift();
                        Console.ReadKey();
                        break;
                    case "2":
                        ViewFatigueStatus();
                        Console.ReadKey();
                        break;
                    case "3":
                        ViewAvailableBookings();
                        Console.ReadKey();
                        break;
                    case "4":
                        ViewVehicleInfo();
                        Console.ReadKey();
                        break;
                    case "5":
                        ViewPerformance();
                        Console.ReadKey();
                        break;
                    case "6":
                        ViewVerificationHistory();
                        Console.ReadKey();
                        break;
                    case "7":
                        ActivateEmergency();
                        Console.ReadKey();
                        break;
                    case "q":
                        Console.WriteLine(lang.GetText("logging_out"));
                        return;
                    default:
                        Console.WriteLine(lang.GetText("invalid_choice"));
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void ToggleShift()
        {
            var lang = LanguageService.Current;
            Console.WriteLine();
            if (_currentDriver is null) return;

            if (_currentDriver.IsOnDuty)
            {
                Console.WriteLine(lang.GetText("shift_ending"));
                _currentDriver.EndWorkDay();
                _driverService.SetDriverAvailability(_currentDriver.Id, false);
                Console.WriteLine("✅ " + lang.GetText("shift_ended"));
            }
            else
            {
                Console.WriteLine(lang.GetText("shift_starting"));

                bool verified = _verificationService
                    .PerformShiftStartVerification(_currentDriver);

                if (!verified)
                {
                    Console.WriteLine("❌ " + lang.GetText("shift_blocked"));
                    return;
                }

                _driverService.SetDriverAvailability(_currentDriver.Id, true);
                Console.WriteLine("✅ " + lang.GetText("shift_started"));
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
            var bookings = _bookingService.GetAllBookings()
                .Where(b => b.AssignedDriverId == null).ToList();
            if (bookings.Count == 0)
            {
                Console.WriteLine(lang.GetText("no_bookings"));
                return;
            }
            Console.WriteLine("📋 " + lang.GetText("view_bookings") + ":");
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
            if (_currentDriver is null)
            {
                Console.WriteLine(lang.GetText("not_found"));
                return;
            }
            var vehicle = _vehicleService.GetAllVehicles()
                .FirstOrDefault(v => v.OwnerId == _currentDriver.Id);
            if (vehicle is not null)
            {
                string colorKey = $"color_{vehicle.Color.ToLower()}";
                string colorText = lang.GetText(colorKey) != $"[{colorKey}]"
                    ? lang.GetText(colorKey)
                    : vehicle.Color;
                Console.WriteLine($"  {vehicle.LicensePlate} | {vehicle.Model} | {colorText} | {vehicle.Year}");
            }
            else
                Console.WriteLine(lang.GetText("no_vehicle"));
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

        private void ViewVerificationHistory()
        {
            if (_currentDriver is null) return;
            _verificationService.ShowVerificationHistory(_currentDriver.Id);
        }

        private void ActivateEmergency()
        {
            var lang = LanguageService.Current;
            if (_currentDriver is null) return;

            Console.WriteLine("\n🚨 " + lang.GetText("emergency"));
            Console.Write(lang.GetText("enter_pickup") + " ");
            string location = Console.ReadLine() ?? "Unknown";

            Console.WriteLine($"\n{lang.GetText("incident_type")}");
            Console.Write(lang.GetText("choice") + " ");
            string? typeInput = Console.ReadLine()?.Trim();

            EmergencyType alertType = typeInput switch
            {
                "1" => EmergencyType.Harassment,
                "2" => EmergencyType.Threat,
                "3" => EmergencyType.Medical,
                _   => EmergencyType.Other
            };

            var alert = _emergencyService.ActivateEmergency(
                0, _currentDriver.Id, location, alertType);

            Console.Write($"\n{lang.GetText("deactivate_alert")} ");
            string? answer = Console.ReadLine()?.Trim().ToLower();

            if (answer == "j" || answer == "y")
            {
                Console.Write(lang.GetText("enter_code") + " ");
                string code = Console.ReadLine() ?? "";
                _emergencyService.DeactivateEmergency(alert.Id, code);
            }
        }
    }
}