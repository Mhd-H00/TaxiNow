using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Enums;
using TaxiNow.Models;
 
namespace TaxiNow.Services
{
    public class EmergencyService
    {
        private List<EmergencyAlert> _activeAlerts = new List<EmergencyAlert>();
        private List<EmergencyAlert> _allAlerts = new List<EmergencyAlert>();
        private readonly string _dataPath;
        private int _nextAlertId = 1;
 
        public EmergencyService(string dataPath = "Data")
        {
            _dataPath = dataPath;
        }
 
        public EmergencyAlert ActivateEmergency(
            int tripId,
            DriverId driverId,
            string gpsLocation,
            EmergencyType alertType = EmergencyType.Other)
        {
            ShowEmergencyHeader();
 
            var alert = new EmergencyAlert(
                _nextAlertId++,
                tripId,
                driverId,
                gpsLocation,
                alertType);
 
            alert.Activate();
 
            _activeAlerts.Add(alert);
            _allAlerts.Add(alert);
 
            ShowDeactivationCodeToDriver(alert);
            SimulateGPSTracking(alert);
            GenerateIncidentReport(alert);
 
            return alert;
        }
 
        private void ShowEmergencyHeader()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║      🚨 EMERGENCY ACTIVATED! 🚨      ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  All emergency services notified.    ║");
            Console.WriteLine("║  GPS tracking started.               ║");
            Console.WriteLine("║  Recording started.                  ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();
        }
 
        private void ShowDeactivationCodeToDriver(EmergencyAlert alert)
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║        DRIVER DEACTIVATION CODE      ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║  Code: {alert.GetDeactivationCode(),-31}║");
            Console.WriteLine("║  Keep this code safe!                ║");
            Console.WriteLine("║  Use it to deactivate the alert.     ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
        }
 
        private void SimulateGPSTracking(EmergencyAlert alert)
        {
            Console.WriteLine("\n📍 Starting GPS tracking...");
            alert.SimulateGPSUpdates(3);
        }
 
        public bool DeactivateEmergency(int alertId, string code)
        {
            var alert = _activeAlerts
                .FirstOrDefault(a => a.Id == alertId);
 
            if (alert == null)
            {
                Console.WriteLine($"❌ Alert #{alertId} not found.");
                return false;
            }
 
            bool deactivated = alert.Deactivate(code);
 
            if (deactivated)
            {
                _activeAlerts.Remove(alert);
                Console.WriteLine("\n✅ Emergency successfully resolved.");
                Console.WriteLine("   All services have been notified.");
                GenerateIncidentReport(alert);
            }
 
            return deactivated;
        }
 
        public List<EmergencyAlert> GetActiveAlerts()
            => new List<EmergencyAlert>(_activeAlerts);
 
        public List<EmergencyAlert> GetAllAlerts()
            => new List<EmergencyAlert>(_allAlerts);
 
        public List<EmergencyAlert> GetAlertsByDriver(DriverId driverId)
        {
            return _allAlerts
                .Where(a => a.DriverId.Equals(driverId))
                .OrderByDescending(a => a.ActivatedAt)
                .ToList();
        }
 
        public List<EmergencyAlert> GetAlertsByType(EmergencyType type)
        {
            return _allAlerts
                .Where(a => a.AlertType == type)
                .OrderByDescending(a => a.ActivatedAt)
                .ToList();
        }
 
        public void ShowActiveAlerts()
        {
            Console.WriteLine("\n=== ACTIVE EMERGENCY ALERTS ===\n");
 
            if (!_activeAlerts.Any())
            {
                Console.WriteLine("✅ No active emergency alerts.");
                return;
            }
 
            foreach (var alert in _activeAlerts)
                alert.ShowAlertDetails();
        }
 
        public void ShowAllAlerts()
        {
            Console.WriteLine("\n=== ALL EMERGENCY ALERTS ===\n");
 
            if (!_allAlerts.Any())
            {
                Console.WriteLine("No emergency alerts recorded.");
                return;
            }
 
            Console.WriteLine($"Total alerts: {_allAlerts.Count}");
            Console.WriteLine($"Active:       {_activeAlerts.Count}");
            Console.WriteLine($"Resolved:     " +
                $"{_allAlerts.Count - _activeAlerts.Count}\n");
 
            foreach (var alert in _allAlerts
                .OrderByDescending(a => a.ActivatedAt))
            {
                Console.WriteLine($"Alert #{alert.Id} | " +
                    $"Type: {alert.AlertType} | " +
                    $"Active: {alert.IsActive} | " +
                    $"Location: {alert.GPSLocation} | " +
                    $"Time: {alert.ActivatedAt:dd.MM.yyyy HH:mm}");
            }
        }
 
        public void GenerateIncidentReport(EmergencyAlert alert)
        {
            try
            {
                Directory.CreateDirectory(_dataPath);
                string path = Path.Combine(
                    _dataPath,
                    $"incident_report_{alert.Id}_{DateTime.UtcNow:yyyyMMddHHmmss}.json");
 
                var report = new
                {
                    ReportId = alert.Id,
                    GeneratedAt = DateTime.UtcNow,
                    TripId = alert.TripId,
                    DriverId = alert.DriverId.ToString(),
                    AlertType = alert.AlertType.ToString(),
                    ActivatedAt = alert.ActivatedAt,
                    DeactivatedAt = alert.DeactivatedAt,
                    IsResolved = !alert.IsActive,
                    Duration = alert.DeactivatedAt.HasValue
                        ? (alert.DeactivatedAt.Value - alert.ActivatedAt)
                            .TotalMinutes.ToString("F1") + " minutes"
                        : "Still active",
                    FinalLocation = alert.GPSLocation,
                    RecordingFile = alert.RecordingFilePath,
                    Notifications = new
                    {
                        PoliceNotified = alert.PoliceNotified,
                        ControlCenterNotified = alert.ControlCenterNotified,
                        ContactsNotified = alert.ContactsNotified
                    },
                    GPSLog = alert.LocationLog
                };
 
                File.WriteAllText(path,
                    JsonSerializer.Serialize(report,
                        new JsonSerializerOptions
                        { WriteIndented = true }));
 
                Console.WriteLine($"\n📋 Incident report generated:");
                Console.WriteLine($"   {path}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not generate report: {ex.Message}");
            }
        }
 
        public void ShowEmergencyStatistics()
        {
            Console.WriteLine("\n=== EMERGENCY STATISTICS ===\n");
 
            if (!_allAlerts.Any())
            {
                Console.WriteLine("No emergency data available.");
                return;
            }
 
            Console.WriteLine($"Total alerts:     {_allAlerts.Count}");
            Console.WriteLine($"Active:           {_activeAlerts.Count}");
            Console.WriteLine($"Resolved:         " +
                $"{_allAlerts.Count(a => !a.IsActive)}");
 
            Console.WriteLine("\nBy type:");
            foreach (EmergencyType type in Enum.GetValues<EmergencyType>())
            {
                int count = _allAlerts
                    .Count(a => a.AlertType == type);
                if (count > 0)
                    Console.WriteLine($"  {type,-15}: {count}");
            }
        }
    }
}