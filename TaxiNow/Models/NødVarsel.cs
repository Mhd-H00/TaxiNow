using System;
using System.Collections.Generic;

namespace TaxiNow.Models
{
    public class NødVarsel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public int TripId { get; set; }
        public DriverId DriverId { get; set; }
        public DateTime ActivatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeactivatedAt { get; set; }
        public bool IsActive { get; set; } = true;
        public string GPSLocation { get; set; } = string.Empty;
        public string RecordingFilePath { get; set; } = string.Empty;
        public List<string> LocationLog { get; set; } = new();
        public string AlertType { get; set; } = string.Empty;
        public bool PoliceNotified { get; set; }
        public bool ContactsNotified { get; set; }
        public bool ControlCenterNotified { get; set; }

        private string DeactivationCode { get; set; } = GenerateCode();

        public NødVarsel()
        {
        }

        public NødVarsel(int tripId, DriverId driverId, string gpsLocation, string alertType)
        {
            TripId = tripId;
            DriverId = driverId;
            GPSLocation = gpsLocation;
            AlertType = alertType;
            ActivatedAt = DateTime.UtcNow;
            IsActive = true;
            LocationLog = new List<string>();
            DeactivationCode = GenerateCode();
        }

        public void StartRecording(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Filsti kan ikke være tom.", nameof(filePath));

            RecordingFilePath = filePath;
        }

        public void AddLocationLog(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
                throw new ArgumentException("Lokasjon kan ikke være tom.", nameof(location));

            GPSLocation = location;
            LocationLog.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {location}");
        }

        public void MarkPoliceNotified()
        {
            PoliceNotified = true;
        }

        public void MarkContactsNotified()
        {
            ContactsNotified = true;
        }

        public void MarkControlCenterNotified()
        {
            ControlCenterNotified = true;
        }

        public bool Deactivate(string code)
        {
            if (!IsActive)
                return false;

            if (string.IsNullOrWhiteSpace(code))
                return false;

            if (code != DeactivationCode)
                return false;

            IsActive = false;
            DeactivatedAt = DateTime.UtcNow;
            return true;
        }

        public string GetDeactivationCode()
        {
            return DeactivationCode;
        }

        private static string GenerateCode()
        {
            return new Random().Next(1000, 9999).ToString();
        }
    }
}