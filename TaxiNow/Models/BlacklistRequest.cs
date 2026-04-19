using System;
using TaxiNow.Models;
 
namespace TaxiNow.Models
{
    public enum BlacklistRequestStatus
    {
        Pending,
        Confirmed,
        Rejected
    }
 
    public class BlacklistRequest
    {
        private string _reason = string.Empty;
 
        public int Id { get; set; }
        public DriverId ReportedByDriverId { get; set; }
        public string ReportedByDriverName { get; set; } = string.Empty;
        public CustomerId ReportedCustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;
        public BlacklistRequestStatus Status { get; set; }
            = BlacklistRequestStatus.Pending;
        public DateTime? ResolvedAt { get; set; }
        public string? ResolvedByAdminId { get; set; }
 
        public string Reason
        {
            get => _reason;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Reason cannot be empty.", nameof(Reason));
                _reason = value;
            }
        }
 
        public BlacklistRequest(int id, DriverId driverId,
            string driverName, CustomerId customerId,
            string customerName, string reason)
        {
            Id = id;
            ReportedByDriverId = driverId;
            ReportedByDriverName = driverName;
            ReportedCustomerId = customerId;
            CustomerName = customerName;
            Reason = reason;
        }
 
        public override string ToString()
        {
            return $"Request #{Id} | " +
                   $"Customer: {CustomerName} | " +
                   $"Driver: {ReportedByDriverName} | " +
                   $"Reason: {Reason} | " +
                   $"Status: {Status} | " +
                   $"Date: {ReportedAt:dd.MM.yyyy HH:mm}";
        }
    }
}