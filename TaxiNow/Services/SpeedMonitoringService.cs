using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Models;
 
namespace TaxiNow.Services
{
    public class SpeedMonitoringService
    {
        // ── Delegates and Events (Bonus OOP) ──────────────────────
        public delegate void SpeedWarningHandler(
            SpeedLog log, string message);
        public delegate void CriticalSpeedHandler(
            SpeedLog log, string message);
 
        public event SpeedWarningHandler? OnSpeedWarning;
        public event CriticalSpeedHandler? OnCriticalSpeed;
 
        // ── Constants ──────────────────────────────────────────────
        private const double CitySpeedLimit = 80.0;
        private const double HighwaySpeedLimit = 120.0;
 
        // ── Fields ─────────────────────────────────────────────────
        private List<SpeedLog> _speedLogs = new List<SpeedLog>();
        private readonly string _dataPath;
        private int _nextLogId = 1;
        private readonly Random _random = new Random();
 
        public SpeedMonitoringService(string dataPath = "Data")
        {
            _dataPath = dataPath;
            SubscribeToEvents();
        }
 
        private void SubscribeToEvents()
        {
            OnSpeedWarning += HandleSpeedWarning;
            OnCriticalSpeed += HandleCriticalSpeed;
        }
 
        private void HandleSpeedWarning(SpeedLog log, string message)
        {
            Console.WriteLine($"\n⚠️  SPEED WARNING: {message}");
            Console.WriteLine($"   Current speed: {log.Speed:F0} km/h");
            Console.WriteLine($"   Speed limit:   {log.SpeedLimit:F0} km/h");
            Console.WriteLine($"   Location:      {log.Location}");
        }
 
        private void HandleCriticalSpeed(SpeedLog log, string message)
        {
            Console.WriteLine($"\n🚨 CRITICAL SPEED VIOLATION: {message}");
            Console.WriteLine($"   Speed:    {log.Speed:F0} km/h");
            Console.WriteLine($"   Limit:    {log.SpeedLimit:F0} km/h");
            Console.WriteLine($"   Excess:   {log.Speed - log.SpeedLimit:F0} km/h over limit");
            Console.WriteLine($"   Location: {log.Location}");
            NotifyControlCenter(log);
        }
 
        public void MonitorTripSpeed(int tripId, SpeedZone zone,
            string location)
        {
            double speed = SimulateSpeed(zone);
            double limit = zone == SpeedZone.City
                ? CitySpeedLimit : HighwaySpeedLimit;
 
            SpeedWarningLevel level = DetermineWarningLevel(speed, limit);
 
            var log = new SpeedLog(
                _nextLogId++, tripId, speed,
                limit, zone, level, location);
 
            _speedLogs.Add(log);
            ShowSpeedDisplay(log);
 
            if (level == SpeedWarningLevel.Warning)
                OnSpeedWarning?.Invoke(log,
                    $"Speed exceeds {zone} limit!");
 
            if (level == SpeedWarningLevel.Critical)
                OnCriticalSpeed?.Invoke(log,
                    $"Dangerous speed in {zone} zone!");
 
            if (level != SpeedWarningLevel.Normal)
                SaveSpeedLogsToJson();
        }
 
        public void SimulateTripSpeedMonitoring(
            int tripId, int checkCount = 5)
        {
            Console.WriteLine("\n── Speed Monitoring Started ────────────");
 
            string[] locations =
            {
                "Oslo, Storgata",
                "Oslo, E6 Motorway",
                "Oslo, Ring 3",
                "Oslo, Drammensveien",
                "Oslo, Mosseveien"
            };
 
            SpeedZone[] zones =
            {
                SpeedZone.City,
                SpeedZone.Highway,
                SpeedZone.City,
                SpeedZone.Highway,
                SpeedZone.City
            };
 
            for (int i = 0; i < checkCount; i++)
            {
                string location = locations[i % locations.Length];
                SpeedZone zone = zones[i % zones.Length];
 
                MonitorTripSpeed(tripId, zone, location);
                System.Threading.Thread.Sleep(500);
            }
 
            Console.WriteLine("\n── Speed Monitoring Summary ────────────");
            ShowTripSpeedSummary(tripId);
        }
 
        private double SimulateSpeed(SpeedZone zone)
        {
            double baseSpeed = zone == SpeedZone.City ? 60 : 100;
            double variation = _random.NextDouble() * 60 - 10;
            return Math.Max(0, Math.Round(baseSpeed + variation, 1));
        }
 
        private SpeedWarningLevel DetermineWarningLevel(
            double speed, double limit)
        {
            if (speed > limit * 1.2) return SpeedWarningLevel.Critical;
            if (speed > limit)      return SpeedWarningLevel.Warning;
            return SpeedWarningLevel.Normal;
        }
 
        private void ShowSpeedDisplay(SpeedLog log)
        {
            string icon = log.Level switch
            {
                SpeedWarningLevel.Normal   => "✅",
                SpeedWarningLevel.Warning  => "⚠️ ",
                SpeedWarningLevel.Critical => "🚨",
                _                          => "❓"
            };
 
            Console.WriteLine($"{icon} Speed: {log.Speed,6:F1} km/h | " +
                              $"Limit: {log.SpeedLimit,3:F0} km/h | " +
                              $"Zone: {log.Zone,-8} | " +
                              $"{log.Location}");
        }
 
        private void NotifyControlCenter(SpeedLog log)
        {
            log.ReportedToControlCenter = true;
            Console.WriteLine("\n📡 CONTROL CENTER NOTIFIED!");
            Console.WriteLine($"   Speed violation at: {log.Location}");
            Console.WriteLine($"   Speed: {log.Speed:F0} km/h " +
                $"(limit: {log.SpeedLimit:F0} km/h)");
            Console.WriteLine($"   Time:  {log.LoggedAt:dd.MM.yyyy HH:mm:ss}");
        }
 
        public void ShowTripSpeedSummary(int tripId)
        {
            var tripLogs = _speedLogs
                .Where(l => l.TripId == tripId)
                .ToList();
 
            if (!tripLogs.Any())
            {
                Console.WriteLine("No speed data for this trip.");
                return;
            }
 
            double avgSpeed = tripLogs.Average(l => l.Speed);
            double maxSpeed = tripLogs.Max(l => l.Speed);
            int warnings = tripLogs.Count(
                l => l.Level == SpeedWarningLevel.Warning);
            int critical = tripLogs.Count(
                l => l.Level == SpeedWarningLevel.Critical);
 
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║        SPEED MONITORING REPORT       ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Trip ID:     {tripId,-25}║");
            Console.WriteLine($"║ Avg Speed:   {avgSpeed:F1} km/h{string.Empty,-19}║");
            Console.WriteLine($"║ Max Speed:   {maxSpeed:F1} km/h{string.Empty,-19}║");
            Console.WriteLine($"║ Warnings:    {warnings,-25}║");
            Console.WriteLine($"║ Critical:    {critical,-25}║");
            Console.WriteLine($"║ Total Checks:{tripLogs.Count,-25}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
        }
 
        public void ShowAllSpeedWarnings()
        {
            Console.WriteLine("\n=== ALL SPEED WARNINGS ===\n");
 
            var warnings = _speedLogs
                .Where(l => l.Level != SpeedWarningLevel.Normal)
                .OrderByDescending(l => l.LoggedAt)
                .ToList();
 
            if (!warnings.Any())
            {
                Console.WriteLine("✅ No speed warnings recorded.");
                return;
            }
 
            foreach (var log in warnings)
                Console.WriteLine(log.ToString());
        }
 
        public List<SpeedLog> GetCriticalViolations()
        {
            return _speedLogs
                .Where(l => l.Level == SpeedWarningLevel.Critical)
                .OrderByDescending(l => l.LoggedAt)
                .ToList();
        }
 
        private void SaveSpeedLogsToJson()
        {
            try
            {
                Directory.CreateDirectory(_dataPath);
                string path = Path.Combine(_dataPath, "speed_logs.json");
 
                var data = _speedLogs
                    .Where(l => l.Level != SpeedWarningLevel.Normal)
                    .Select(l => new
                    {
                        l.Id,
                        l.TripId,
                        l.Speed,
                        l.SpeedLimit,
                        Zone = l.Zone.ToString(),
                        Level = l.Level.ToString(),
                        l.Location,
                        l.LoggedAt,
                        l.ReportedToControlCenter
                    });
 
                File.WriteAllText(path,
                    JsonSerializer.Serialize(data,
                        new JsonSerializerOptions
                        { WriteIndented = true }));
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not save speed logs: {ex.Message}");
            }
        }
    }
}