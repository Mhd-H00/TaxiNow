using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Enums;
using TaxiNow.Models;
 
namespace TaxiNow.Services
{
    public class IncidentReportService
    {
        private List<IncidentReport> _reports
            = new List<IncidentReport>();
        private readonly string _dataPath;
        private int _nextId = 1;
 
        public IncidentReportService(string dataPath = "Data")
        {
            _dataPath = dataPath;
        }
 
        public IncidentReport CreateReport(
            EmergencyAlert alert,
            Driver driver,
            Customer customer)
        {
            if (alert == null)
                throw new ArgumentNullException(nameof(alert));
            if (driver == null)
                throw new ArgumentNullException(nameof(driver));
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));
 
            var report = new IncidentReport(
                _nextId++,
                alert.Id,
                alert.TripId,
                driver.Id,
                driver.Name,
                customer.Id,
                customer.Name)
            {
                RecordingFilePath = alert.RecordingFilePath,
                GPSLog = new List<string>(alert.LocationLog)
            };
 
            _reports.Add(report);
 
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║       INCIDENT REPORT CREATED        ║");
            Console.WriteLine($"║  Report ID: #{report.Id,-26}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
 
            CollectDriverStatement(report);
            SaveToJson(report);
 
            return report;
        }
 
        private void CollectDriverStatement(IncidentReport report)
        {
            Console.WriteLine("\n── Driver Statement ────────────────────");
            Console.WriteLine("Please describe the incident.\n");
 
            Console.WriteLine("Incident type:");
            Console.WriteLine("1. Harassment  2. Threat  3. Medical  4. Other");
            Console.Write("Choose: ");
            string? typeInput = Console.ReadLine()?.Trim();
 
            EmergencyType incidentType = typeInput switch
            {
                "1" => EmergencyType.Harassment,
                "2" => EmergencyType.Threat,
                "3" => EmergencyType.Medical,
                _   => EmergencyType.Other
            };
 
            Console.Write("\nDescribe what happened: ");
            string description = Console.ReadLine()
                ?? "No description provided.";
 
            Console.Write("Describe passenger behavior: ");
            string behavior = Console.ReadLine()
                ?? "No behavior described.";
 
            Console.Write("What actions did you take: ");
            string actions = Console.ReadLine()
                ?? "No actions described.";
 
            report.DriverStatement = new DriverIncidentStatement
            {
                IncidentType = incidentType,
                Description = description,
                PassengerBehavior = behavior,
                ActionsTaken = actions,
                StatementAt = DateTime.UtcNow
            };
 
            Console.WriteLine("\n✓ Driver statement recorded.");
        }
 
        public void CollectCustomerStatement(
            IncidentReport report, Customer customer)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));
 
            Console.WriteLine("\n── Customer Statement ──────────────────");
            Console.WriteLine("Please add your account of the incident.\n");
 
            Console.Write("Describe what happened from your perspective: ");
            string description = Console.ReadLine()
                ?? "No description provided.";
 
            Console.Write("Any additional information: ");
            string additional = Console.ReadLine()
                ?? string.Empty;
 
            report.CustomerStatement = new CustomerIncidentStatement
            {
                Description = description,
                AdditionalInfo = additional,
                StatementAt = DateTime.UtcNow
            };
 
            Console.WriteLine("\n✓ Customer statement recorded.");
            SaveToJson(report);
        }
 
        public bool MarkAsResolved(int reportId,
            Admin admin, string adminNotes = "")
        {
            if (!admin.CanManageDrivers)
            {
                Console.WriteLine(
                    "❌ You do not have permission to resolve reports.");
                return false;
            }
 
            var report = _reports
                .FirstOrDefault(r => r.Id == reportId);
 
            if (report == null)
            {
                Console.WriteLine($"❌ Report #{reportId} not found.");
                return false;
            }
 
            report.Status = IncidentReportStatus.Resolved;
            report.ResolvedAt = DateTime.UtcNow;
            report.ResolvedByAdminId = admin.Id.ToString();
            report.AdminNotes = adminNotes;
 
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║        ✅ REPORT RESOLVED!            ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Report:   #{reportId,-26}║");
            Console.WriteLine($"║ Admin:    {admin.Name,-27}║");
            Console.WriteLine($"║ Time:     {DateTime.UtcNow:dd.MM.yyyy HH:mm,-27}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
 
            SaveToJson(report);
            return true;
        }
 
        public void ShowReport(IncidentReport report)
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║           INCIDENT REPORT            ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Report ID:  #{report.Id,-24}║");
            Console.WriteLine($"║ Alert ID:   #{report.EmergencyAlertId,-24}║");
            Console.WriteLine($"║ Trip ID:    #{report.TripId,-24}║");
            Console.WriteLine($"║ Status:     {report.Status,-25}║");
            Console.WriteLine($"║ Created:    {report.CreatedAt:dd.MM.yyyy HH:mm,-25}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Driver:     {report.DriverName,-25}║");
            Console.WriteLine($"║ Customer:   {report.CustomerName,-25}║");
 
            if (report.HasDriverStatement)
            {
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine("║         DRIVER STATEMENT             ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║ Type:       {report.DriverStatement!.IncidentType,-25}║");
                Console.WriteLine($"║ Description:{report.DriverStatement.Description,-25}║");
                Console.WriteLine($"║ Behavior:   {report.DriverStatement.PassengerBehavior,-25}║");
                Console.WriteLine($"║ Actions:    {report.DriverStatement.ActionsTaken,-25}║");
            }
 
            if (report.HasCustomerStatement)
            {
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine("║         CUSTOMER STATEMENT           ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║ Description:{report.CustomerStatement!.Description,-25}║");
                Console.WriteLine($"║ Additional: {report.CustomerStatement.AdditionalInfo,-25}║");
            }
 
            if (report.GPSLog.Any())
            {
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine("║              GPS LOG                 ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                foreach (var entry in report.GPSLog)
                    Console.WriteLine($"║  {entry,-36}║");
            }
 
            if (!string.IsNullOrEmpty(report.RecordingFilePath))
            {
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║ Recording:  {report.RecordingFilePath,-25}║");
            }
 
            if (report.ResolvedAt.HasValue)
            {
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║ Resolved:   {report.ResolvedAt:dd.MM.yyyy HH:mm,-25}║");
                if (!string.IsNullOrEmpty(report.AdminNotes))
                    Console.WriteLine($"║ Notes:      {report.AdminNotes,-25}║");
            }
 
            Console.WriteLine("╚══════════════════════════════════════╝");
        }
 
        public void ShowAllReports()
        {
            Console.WriteLine("\n=== ALL INCIDENT REPORTS ===\n");
 
            if (!_reports.Any())
            {
                Console.WriteLine("No incident reports found.");
                return;
            }
 
            Console.WriteLine($"Total:        {_reports.Count}");
            Console.WriteLine($"Open:         " +
                $"{_reports.Count(r => r.Status == IncidentReportStatus.Open)}");
            Console.WriteLine($"Under Review: " +
                $"{_reports.Count(r => r.Status == IncidentReportStatus.UnderReview)}");
            Console.WriteLine($"Resolved:     " +
                $"{_reports.Count(r => r.Status == IncidentReportStatus.Resolved)}\n");
 
            foreach (var report in _reports
                .OrderByDescending(r => r.CreatedAt))
                Console.WriteLine(report.ToString());
        }
 
        public List<IncidentReport> GetOpenReports()
        {
            return _reports
                .Where(r => r.Status == IncidentReportStatus.Open ||
                            r.Status == IncidentReportStatus.UnderReview)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }
 
        public List<IncidentReport> GetReportsByDriver(DriverId driverId)
        {
            return _reports
                .Where(r => r.DriverId.Equals(driverId))
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }
 
        private void SaveToJson(IncidentReport report)
        {
            try
            {
                Directory.CreateDirectory(_dataPath);
                string path = Path.Combine(
                    _dataPath, $"incident_report_{report.Id}.json");
 
                var data = new
                {
                    report.Id,
                    report.EmergencyAlertId,
                    report.TripId,
                    DriverId = report.DriverId.ToString(),
                    report.DriverName,
                    CustomerId = report.CustomerId.ToString(),
                    report.CustomerName,
                    report.CreatedAt,
                    report.ResolvedAt,
                    Status = report.Status.ToString(),
                    DriverStatement = report.HasDriverStatement
                        ? new
                        {
                            IncidentType = report.DriverStatement!
                                .IncidentType.ToString(),
                            report.DriverStatement.Description,
                            report.DriverStatement.PassengerBehavior,
                            report.DriverStatement.ActionsTaken,
                            report.DriverStatement.StatementAt
                        } : null,
                    CustomerStatement = report.HasCustomerStatement
                        ? new
                        {
                            report.CustomerStatement!.Description,
                            report.CustomerStatement.AdditionalInfo,
                            report.CustomerStatement.StatementAt
                        } : null,
                    report.RecordingFilePath,
                    report.GPSLog,
                    report.AdminNotes,
                    report.ResolvedByAdminId
                };
 
                File.WriteAllText(path,
                    JsonSerializer.Serialize(data,
                        new JsonSerializerOptions
                        { WriteIndented = true }));
 
                Console.WriteLine("💾 Incident report saved to JSON.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not save report: {ex.Message}");
            }
        }
    }
}