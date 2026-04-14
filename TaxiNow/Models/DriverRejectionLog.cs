using System;
using TaxiNow.Models;
 
namespace TaxiNow.Models
{
    public class DriverRejectionLog
    {
        public DriverId DriverId { get; set; }
        public int RejectionCount { get; set; } = 0;
        public DateTime Date { get; set; } = DateTime.UtcNow.Date;
 
        public DriverRejectionLog(DriverId driverId)
        {
            DriverId = driverId;
        }
 
        public bool HasReachedLimit() => RejectionCount >= 3;
 
        public void AddRejection() => RejectionCount++;
    }
}