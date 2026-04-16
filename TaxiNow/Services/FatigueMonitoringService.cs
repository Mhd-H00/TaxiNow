using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Models;

namespace TaxiNow.Services
{
    public class FatigueMonitoringService
    {
        private readonly DriverService _driverService;
        private List<FatigueLog> _fatigueLogs = new List<FatigueLog>();
        private readonly string _dataPath;
        private int _nextLogId = 1;

        private const double WarningHours = 6.0;
        private const double CriticalHours = 8.0;
        private const double BlockedHours = 10.0;

        public FatigueMonitoringService(
            DriverService driverService,
            string dataPath = "Data")
        {
            _driverService = driverService;
            _dataPath = dataPath;
        }

        public FatigueLevel CheckDriverFatigue(Driver driver)
        {
            if (!driver.IsOnDuty)
                return FatigueLevel.Normal;

            double hoursOnDuty = GetHoursOnDuty(driver);
            FatigueLevel level = DetermineFatigueLevel(hoursOnDuty);

            ShowFatigueStatus(driver, hoursOnDuty, level);

            if (level != FatigueLevel.Normal)
                LogFatigueWarning(driver, hoursOnDuty, level);

            if (level == FatigueLevel.Blocked)
                BlockDriver(driver);

            return level;
        }

        private double GetHoursOnDuty(Driver driver)
        {
            if (driver.StartOfWorkDay == default)
                return 0;

            TimeSpan duration = DateTime.Now - driver.StartOfWorkDay;
            return duration.TotalHours;
        }

        private FatigueLevel DetermineFatigueLevel(double hours)
        {
            if (hours >= BlockedHours) return FatigueLevel.Blocked;
            if (hours >= CriticalHours) return FatigueLevel.Critical;
            if (hours >= WarningHours) return FatigueLevel.Warning;
            return FatigueLevel.Normal;
        }

        public bool CanAcceptNewTrip(Driver driver)
        {
            double hoursOnDuty = GetHoursOnDuty(driver);

            if (hoursOnDuty >= BlockedHours)
            {
                Console.WriteLine("\n🚫 Driver BLOCKED from new trips!");
                Console.WriteLine($"   Hours on duty: {hoursOnDuty:F1}h");
                Console.WriteLine($"   Maximum allowed: {BlockedHours}h");
                Console.WriteLine("   Please end your shift.");
                return false;
            }

            if (hoursOnDuty >= CriticalHours)
            {
                Console.WriteLine("\n⚠️  MANDATORY BREAK RECOMMENDED!");
                Console.WriteLine($"   Hours on duty: {hoursOnDuty:F1}h");
                Console.WriteLine("   Consider ending your shift soon.");
            }

            return true;
        }

        private void ShowFatigueStatus(
            Driver driver, double hours, FatigueLevel level)
        {
            string icon = level switch
            {
                FatigueLevel.Normal   => "✅",
                FatigueLevel.Warning  => "⚠️ ",
                FatigueLevel.Critical => "🔶",
                FatigueLevel.Blocked  => "🚫",
                _                     => "❓"
            };

            string message = level switch
            {
                FatigueLevel.Normal =>
                    "You are within safe working hours.",
                FatigueLevel.Warning =>
                    "Warning! Consider taking a break soon.",
                FatigueLevel.Critical =>
                    "Mandatory break recommended! 8+ hours on duty.",
                FatigueLevel.Blocked =>
                    "BLOCKED! Maximum hours reached. End shift now!",
                _ => string.Empty
            };

            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║          FATIGUE STATUS              ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Driver:   {driver.Name,-29}║");
            Console.WriteLine($"║ Status:   {icon} {level,-26}║");
            Console.WriteLine($"║ On Duty:  {hours:F1} hours{string.Empty,-24}║");
            Console.WriteLine($"║ Warning:  {WarningHours}h | " +
                $"Critical: {CriticalHours}h | " +
                $"Block: {BlockedHours}h      ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ {message,-38}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
        }

        private void BlockDriver(Driver driver)
        {
            driver.IsAvailable = false;
            _driverService.SetDriverAvailability(driver.Id, false);

            Console.WriteLine("\n🚫 Driver has been automatically blocked!");
            Console.WriteLine("   New trips cannot be assigned.");
            Console.WriteLine("   Please end your shift immediately.");
        }

        private void LogFatigueWarning(
            Driver driver, double hoursOnDuty, FatigueLevel level)
        {
            string message = level switch
            {
                FatigueLevel.Warning =>
                    $"Warning at {hoursOnDuty:F1}h - break recommended",
                FatigueLevel.Critical =>
                    $"Critical at {hoursOnDuty:F1}h - mandatory break",
                FatigueLevel.Blocked =>
                    $"Blocked at {hoursOnDuty:F1}h - shift must end",
                _ => string.Empty
            };

            var log = new FatigueLog(
                _nextLogId++,
                driver.Id,
                driver.Name,
                hoursOnDuty,
                level,
                message);

            _fatigueLogs.Add(log);
            SaveFatigueLogsToJson();
        }

        public void ShowDriverFatigueHistory(DriverId driverId)
        {
            var logs = _fatigueLogs
                .Where(l => l.DriverId.Equals(driverId))
                .OrderByDescending(l => l.LoggedAt)
                .ToList();

            Console.WriteLine("\n=== FATIGUE HISTORY ===\n");

            if (!logs.Any())
            {
                Console.WriteLine("No fatigue warnings recorded.");
                return;
            }

            foreach (var log in logs)
                Console.WriteLine(log.ToString());
        }

        public void ShowAllFatigueHistory()
        {
            Console.WriteLine("\n=== ALL DRIVER FATIGUE HISTORY ===\n");

            if (!_fatigueLogs.Any())
            {
                Console.WriteLine("No fatigue warnings recorded.");
                return;
            }

            var grouped = _fatigueLogs
                .GroupBy(l => l.DriverName)
                .OrderBy(g => g.Key);

            foreach (var group in grouped)
            {
                Console.WriteLine($"\n── {group.Key} ──────────────────────");
                foreach (var log in group.OrderByDescending(l => l.LoggedAt))
                    Console.WriteLine($"  {log}");
            }
        }

        public List<Driver> GetFatiguedDrivers()
        {
            var allDrivers = _driverService.GetAvailableDrivers();
            return allDrivers
                .Where(d => GetHoursOnDuty(d) >= WarningHours)
                .ToList();
        }

        public string GetFatigueSummary(Driver driver)
        {
            double hours = GetHoursOnDuty(driver);
            FatigueLevel level = DetermineFatigueLevel(hours);

            return $"Hours: {hours:F1}h | " +
                   $"Status: {level} | " +
                   $"Can Accept: {(CanAcceptNewTrip(driver) ? "Yes" : "No")}";
        }

        private void SaveFatigueLogsToJson()
        {
            try
            {
                Directory.CreateDirectory(_dataPath);
                string path = Path.Combine(_dataPath, "fatigue_logs.json");

                var data = _fatigueLogs.Select(l => new
                {
                    l.Id,
                    DriverId = l.DriverId.ToString(),
                    l.DriverName,
                    l.LoggedAt,
                    l.HoursOnDuty,
                    Level = l.Level.ToString(),
                    l.Message,
                    l.WasBlocked
                });

                File.WriteAllText(path,
                    JsonSerializer.Serialize(data,
                        new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not save fatigue logs: {ex.Message}");
            }
        }
    }
}