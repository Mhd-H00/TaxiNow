using System;
 
namespace TaxiNow.Models
{
    public enum SpeedZone { City, Highway }
    public enum SpeedWarningLevel { Normal, Warning, Critical }
 
    public class SpeedLog
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public double Speed { get; set; }
        public double SpeedLimit { get; set; }
        public SpeedZone Zone { get; set; }
        public SpeedWarningLevel Level { get; set; }
        public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
        public string Location { get; set; } = string.Empty;
        public bool ReportedToControlCenter { get; set; }
 
        public SpeedLog(int id, int tripId, double speed,
            double speedLimit, SpeedZone zone,
            SpeedWarningLevel level, string location)
        {
            Id = id;
            TripId = tripId;
            Speed = speed;
            SpeedLimit = speedLimit;
            Zone = zone;
            Level = level;
            Location = location;
            LoggedAt = DateTime.UtcNow;
        }
 
        public override string ToString()
        {
            return $"[{LoggedAt:HH:mm:ss}] " +
                   $"Speed: {Speed:F0} km/h | " +
                   $"Limit: {SpeedLimit:F0} km/h | " +
                   $"Zone: {Zone} | " +
                   $"Level: {Level} | " +
                   $"Location: {Location}";
        }
    }
}