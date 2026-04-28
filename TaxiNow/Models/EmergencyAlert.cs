using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TaxiNow.Enums;
using TaxiNow.Interfaces;

namespace TaxiNow.Models
{
    public class EmergencyAlert : IReportable, IAlertable
    {
        private readonly string _deactivationCode;
        private List<string> _locationLog = new List<string>();

        public int Id { get; set; }
        public int TripId { get; set; }
        public DriverId DriverId { get; set; }
        public DateTime ActivatedAt { get; private set; }
        public DateTime? DeactivatedAt { get; private set; }
        public bool IsActive { get; private set; }
        public string GPSLocation { get; private set; } = string.Empty;
        public string RecordingFilePath { get; private set; } = string.Empty;
        public EmergencyType AlertType { get; set; }
        public bool PoliceNotified { get; private set; }
        public bool ContactsNotified { get; private set; }
        public bool ControlCenterNotified { get; private set; }

        public IReadOnlyList<string> LocationLog => _locationLog.AsReadOnly();

        public EmergencyAlert(int id, int tripId, DriverId driverId, string gpsLocation, EmergencyType alertType = EmergencyType.Other)
        {
            Id = id;
            TripId = tripId;
            DriverId = driverId;
            GPSLocation = gpsLocation;
            AlertType = alertType;
            ActivatedAt = DateTime.UtcNow;
            IsActive = true;

            _deactivationCode = GenerateDeactivationCode();
            RecordingFilePath = Path.Combine("Data", "recordings", $"emergency_{id}_{DateTime.UtcNow:yyyyMMddHHmmss}.mp4");

            _locationLog.Add($"{DateTime.UtcNow:HH:mm:ss} - Initial: {gpsLocation}");
        }

        private string GenerateDeactivationCode()
        {
            Random random = new Random();
            return random.Next(1000, 9999).ToString();
        }

        public string GetDeactivationCode() => _deactivationCode;

        public void Activate()
        {
            if (!IsActive)
                throw new InvalidOperationException("Emergency alert is already deactivated.");

            StartRecording();
            NotifyPolice();
            NotifyControlCenter();
            NotifyContacts();
            SaveToJson();
        }

        private void StartRecording()
        {
            try
            {
                Directory.CreateDirectory(Path.Combine("Data", "recordings"));
                File.WriteAllText(RecordingFilePath, $"[Simulated recording - Emergency #{Id}]");
                Console.WriteLine($"🎥 Recording started: {RecordingFilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Could not start recording: {ex.Message}");
            }
        }

        private void NotifyPolice()
        {
            PoliceNotified = true;
            Console.WriteLine("\n🚨 POLICE NOTIFIED!");
            Console.WriteLine($"   Location: {GPSLocation}");
            Console.WriteLine($"   Alert Type: {AlertType}");
            Console.WriteLine($"   Trip ID: {TripId}");
            Console.WriteLine($"   Time: {ActivatedAt:dd.MM.yyyy HH:mm:ss}");
        }

        private void NotifyControlCenter()
        {
            ControlCenterNotified = true;
            Console.WriteLine("\n📡 CONTROL CENTER NOTIFIED!");
            Console.WriteLine($"   Alert ID: {Id}");
            Console.WriteLine($"   Driver ID: {DriverId}");
            Console.WriteLine($"   Location: {GPSLocation}");
        }

        private void NotifyContacts()
        {
            ContactsNotified = true;
            Console.WriteLine("\n📱 EMERGENCY CONTACTS NOTIFIED!");
            Console.WriteLine("   SMS sent to registered contacts.");
        }

        public void LogGPSLocation(string location)
        {
            if (!IsActive)
                return;

            GPSLocation = location;
            string entry = $"{DateTime.UtcNow:HH:mm:ss} - {location}";
            _locationLog.Add(entry);
            Console.WriteLine($"📍 GPS Updated: {entry}");
            SaveToJson();
        }

        public void SimulateGPSUpdates(int numberOfUpdates = 3)
        {
            string[] locations =
            {
                "Oslo, Storgata 15",
                "Oslo, Karl Johans gate 22",
                "Oslo, Dronningens gate 8",
                "Oslo, Akersveien 4",
                "Oslo, Grensen 5"
            };

            Random random = new Random();
            for (int i = 0; i < numberOfUpdates; i++)
            {
                System.Threading.Thread.Sleep(500);
                string location = locations[random.Next(0, locations.Length)];
                LogGPSLocation(location);
            }
        }

        public bool Deactivate(string code)
        {
            if (!IsActive)
            {
                Console.WriteLine("⚠️  Alert is already deactivated.");
                return false;
            }

            if (code != _deactivationCode)
            {
                Console.WriteLine("❌ Incorrect deactivation code!");
                return false;
            }

            IsActive = false;
            DeactivatedAt = DateTime.UtcNow;

            Console.WriteLine("\n✅ Emergency alert deactivated.");
            Console.WriteLine($"   Duration: {(DeactivatedAt - ActivatedAt)?.TotalMinutes:F1} minutes");

            SaveToJson();
            return true;
        }

        public void ShowAlertDetails()
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║         🚨 EMERGENCY ALERT           ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Alert ID:   {Id,-27}║");
            Console.WriteLine($"║ Trip ID:    {TripId,-27}║");
            Console.WriteLine($"║ Type:       {AlertType,-27}║");
            Console.WriteLine($"║ Location:   {GPSLocation,-27}║");
            Console.WriteLine($"║ Active:     {IsActive,-27}║");
            Console.WriteLine($"║ Activated:  {ActivatedAt:dd.MM.yyyy HH:mm:ss,-27}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Police:     {(PoliceNotified ? "✅ Notified" : "❌ Not notified"),-27}║");
            Console.WriteLine($"║ Control:    {(ControlCenterNotified ? "✅ Notified" : "❌ Not notified"),-27}║");
            Console.WriteLine($"║ Contacts:   {(ContactsNotified ? "✅ Notified" : "❌ Not notified"),-27}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║ GPS Log:                             ║");

            foreach (var entry in _locationLog)
                Console.WriteLine($"║   {entry,-36}║");

            Console.WriteLine("╚══════════════════════════════════════╝");
        }

        private void SaveToJson()
        {
            try
            {
                Directory.CreateDirectory("Data");
                string path = Path.Combine("Data", $"emergency_alert_{Id}.json");

                var data = new
                {
                    Id,
                    TripId,
                    DriverId = DriverId.ToString(),
                    ActivatedAt,
                    DeactivatedAt,
                    IsActive,
                    GPSLocation,
                    RecordingFilePath,
                    AlertType = AlertType.ToString(),
                    PoliceNotified,
                    ContactsNotified,
                    ControlCenterNotified,
                    LocationLog = _locationLog
                };

                File.WriteAllText(path, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
                Console.WriteLine("💾 Emergency alert saved to JSON.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Could not save alert: {ex.Message}");
            }
        }

        public string GenerateReport()
        {
            return $"Emergency Alert #{Id} - Type: {AlertType}, Active: {IsActive}, Location: {GPSLocation}";
        }

        public string GetStatistics()
        {
            return $"Stats for Alert #{Id}: {LocationLog.Count} GPS entries, Police: {PoliceNotified}";
        }

        public void SendAlert(string message)
        {
            Console.WriteLine($"\n[EXTERNAL ALERT]: {message}");
        }

        public void SendEmergencyAlert()
        {
            Activate();
        }
    }
}