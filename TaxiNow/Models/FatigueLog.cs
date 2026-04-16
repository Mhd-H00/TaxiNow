using System;
using TaxiNow.Models;

namespace TaxiNow.Models
{
    public enum FatigueLevel
    {
        Normal,
        Warning,
        Critical,
        Blocked
    }

    public class FatigueLog
    {
        public int Id { get; set; }
        public DriverId DriverId { get; set; }
        public string DriverName { get; set; } = string.Empty;
        public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
        public double HoursOnDuty { get; set; }
        public FatigueLevel Level { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool WasBlocked { get; set; }

        public FatigueLog(int id, DriverId driverId,
            string driverName, double hoursOnDuty,
            FatigueLevel level, string message)
        {
            Id = id;
            DriverId = driverId;
            DriverName = driverName;
            LoggedAt = DateTime.UtcNow;
            HoursOnDuty = hoursOnDuty;
            Level = level;
            Message = message;
            WasBlocked = level == FatigueLevel.Blocked;
        }

        public override string ToString()
        {
            return $"[{LoggedAt:dd.MM.yyyy HH:mm}] " +
                   $"Driver: {DriverName} | " +
                   $"Hours: {HoursOnDuty:F1}h | " +
                   $"Level: {Level} | " +
                   $"{Message}";
        }
    }
}