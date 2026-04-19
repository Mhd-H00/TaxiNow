using System;
using System.Collections.Generic;
using TaxiNow.Models;
 
namespace TaxiNow.Models
{
    public class DriverDailyReport
    {
        public int Id { get; set; }
        public DriverId DriverId { get; set; }
        public string DriverName { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.UtcNow.Date;
 
        public int TotalTripsToday { get; set; }
        public double TotalEarningsToday { get; set; }
        public double AverageRatingToday { get; set; }
        public double BestTripEarnings { get; set; }
        public string BestTripRoute { get; set; } = string.Empty;
 
        public int TotalTripsAllTime { get; set; }
        public double TotalEarningsAllTime { get; set; }
 
        public double YesterdayEarnings { get; set; }
        public int YesterdayTrips { get; set; }
 
        public double HoursOnDuty { get; set; }
        public double FatiguedHours { get; set; }
 
        public double FuelCost { get; set; }
        public double NetEarnings => TotalEarningsToday - FuelCost;
 
        public double EarningsChange =>
            YesterdayEarnings > 0
                ? ((TotalEarningsToday - YesterdayEarnings)
                    / YesterdayEarnings) * 100
                : 0;
 
        public List<string> TripSummaries { get; set; }
            = new List<string>();
 
        public DriverDailyReport(DriverId driverId, string driverName)
        {
            DriverId = driverId;
            DriverName = driverName;
            Date = DateTime.UtcNow.Date;
        }
    }
}