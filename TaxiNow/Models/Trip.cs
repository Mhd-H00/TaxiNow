using System;

namespace TaxiNow.Models
{
    public class Trip
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public double DistanceKm { get; set; }
    }
}