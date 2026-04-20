using System;
using System.Collections.Generic;
using TaxiNow.Enums;
using TaxiNow.Models;
 
namespace TaxiNow.Models
{
    public enum IncidentReportStatus
    {
        Open,
        UnderReview,
        Resolved,
        Closed
    }
 
    public class DriverIncidentStatement
    {
        public EmergencyType IncidentType { get; set; }
        public string Description { get; set; } = string.Empty;
        public string PassengerBehavior { get; set; } = string.Empty;
        public string ActionsTaken { get; set; } = string.Empty;
        public DateTime StatementAt { get; set; } = DateTime.UtcNow;
    }
 
    public class CustomerIncidentStatement
    {
        public string Description { get; set; } = string.Empty;
        public string AdditionalInfo { get; set; } = string.Empty;
        public DateTime StatementAt { get; set; } = DateTime.UtcNow;
    }
 
    public class IncidentReport
    {
        private string _resolvedByAdminId = string.Empty;
 
        public int Id { get; set; }
        public int EmergencyAlertId { get; set; }
        public int TripId { get; set; }
        public DriverId DriverId { get; set; }
        public string DriverName { get; set; } = string.Empty;
        public CustomerId CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedAt { get; set; }
        public IncidentReportStatus Status { get; set; }
            = IncidentReportStatus.Open;
 
        public DriverIncidentStatement? DriverStatement { get; set; }
        public CustomerIncidentStatement? CustomerStatement { get; set; }
 
        public string RecordingFilePath { get; set; } = string.Empty;
        public List<string> GPSLog { get; set; } = new List<string>();
        public string AdminNotes { get; set; } = string.Empty;
 
        public string ResolvedByAdminId
        {
            get => _resolvedByAdminId;
            set => _resolvedByAdminId = value ?? string.Empty;
        }
 
        public bool HasDriverStatement
            => DriverStatement != null;
        public bool HasCustomerStatement
            => CustomerStatement != null;
 
        public IncidentReport(int id, int emergencyAlertId,
            int tripId, DriverId driverId, string driverName,
            CustomerId customerId, string customerName)
        {
            Id = id;
            EmergencyAlertId = emergencyAlertId;
            TripId = tripId;
            DriverId = driverId;
            DriverName = driverName;
            CustomerId = customerId;
            CustomerName = customerName;
        }
 
        public override string ToString()
        {
            return $"Report #{Id} | " +
                   $"Alert: #{EmergencyAlertId} | " +
                   $"Driver: {DriverName} | " +
                   $"Customer: {CustomerName} | " +
                   $"Status: {Status} | " +
                   $"Date: {CreatedAt:dd.MM.yyyy HH:mm}";
        }
    }
}