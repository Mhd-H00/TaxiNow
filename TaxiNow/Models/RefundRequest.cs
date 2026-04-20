using System;
using System.IO;
using System.Text.Json;
using TaxiNow.Enums;
 
namespace TaxiNow.Models
{
    public class RefundRequest
    {
        private double _estimatedPrice;
        private double _actualPrice;
        private double _approvedRefundAmount;
        private string _evidenceFilePath = string.Empty;
 
        public int Id { get; set; }
        public CustomerId CustomerId { get; set; }
        public BookingId BookingId { get; set; }
        public DateTime SubmittedAt { get; private set; } = DateTime.UtcNow;
        public RefundStatus Status { get; set; } = RefundStatus.Pending;
        public string? DecisionReason { get; set; }
        public bool ProcessedByRPA { get; set; } = false;
        public DateTime? ProcessedAt { get; set; }
 
        public double EstimatedPrice
        {
            get => _estimatedPrice;
            set
            {
                if (value < 0)
                    throw new ArgumentException(
                        "Estimated price cannot be negative.",
                        nameof(EstimatedPrice));
                _estimatedPrice = value;
            }
        }
 
        public double ActualPrice
        {
            get => _actualPrice;
            set
            {
                if (value < 0)
                    throw new ArgumentException(
                        "Actual price cannot be negative.",
                        nameof(ActualPrice));
                _actualPrice = value;
            }
        }
 
        public double ApprovedRefundAmount
        {
            get => _approvedRefundAmount;
            set
            {
                if (value < 0)
                    throw new ArgumentException(
                        "Approved refund amount cannot be negative.",
                        nameof(ApprovedRefundAmount));
                _approvedRefundAmount = value;
            }
        }
 
        public string EvidenceFilePath
        {
            get => _evidenceFilePath;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Evidence file path cannot be empty.",
                        nameof(EvidenceFilePath));
                _evidenceFilePath = value;
            }
        }
 
        public double PriceDifference
            => Math.Round(ActualPrice - EstimatedPrice, 2);
 
        public double PriceDifferencePercent
            => EstimatedPrice > 0
                ? Math.Round((PriceDifference / EstimatedPrice) * 100, 2)
                : 0;
 
        public RefundRequest(int id, CustomerId customerId,
            BookingId bookingId, double estimatedPrice,
            double actualPrice, string evidenceFilePath)
        {
            Id = id;
            CustomerId = customerId;
            BookingId = bookingId;
            EstimatedPrice = estimatedPrice;
            ActualPrice = actualPrice;
            EvidenceFilePath = evidenceFilePath;
            SubmittedAt = DateTime.UtcNow;
        }
 
        public void ShowDetails()
        {
            string statusIcon = Status switch
            {
                RefundStatus.Pending         => "⏳",
                RefundStatus.ApprovedFull    => "✅",
                RefundStatus.ApprovedPartial => "🔶",
                RefundStatus.Rejected        => "❌",
                RefundStatus.Escalated       => "📋",
                _                            => "❓"
            };
 
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║         REFUND REQUEST DETAILS       ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Request ID:   #{Id,-22}║");
            Console.WriteLine($"║ Booking ID:   #{BookingId,-22}║");
            Console.WriteLine($"║ Customer ID:  {CustomerId,-25}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Estimated:    {EstimatedPrice:F2} NOK{string.Empty,-18}║");
            Console.WriteLine($"║ Actual:       {ActualPrice:F2} NOK{string.Empty,-18}║");
            Console.WriteLine($"║ Difference:   {PriceDifference:F2} NOK{string.Empty,-18}║");
            Console.WriteLine($"║ Diff %:       {PriceDifferencePercent:F1}%{string.Empty,-22}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Status:       {statusIcon} {Status,-24}║");
            Console.WriteLine($"║ By RPA:       {(ProcessedByRPA ? "Yes" : "No"),-25}║");
 
            if (ApprovedRefundAmount > 0)
                Console.WriteLine(
                    $"║ Refund:       {ApprovedRefundAmount:F2} NOK{string.Empty,-18}║");
 
            if (!string.IsNullOrEmpty(DecisionReason))
                Console.WriteLine(
                    $"║ Reason:       {DecisionReason,-25}║");
 
            Console.WriteLine($"║ Submitted:    {SubmittedAt:dd.MM.yyyy HH:mm,-25}║");
 
            if (ProcessedAt.HasValue)
                Console.WriteLine(
                    $"║ Processed:    {ProcessedAt:dd.MM.yyyy HH:mm,-25}║");
 
            Console.WriteLine($"║ Evidence:     {EvidenceFilePath,-25}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
        }
 
        public void SaveToJson(string dataPath = "Data")
        {
            try
            {
                Directory.CreateDirectory(dataPath);
                string path = Path.Combine(
                    dataPath, $"refund_request_{Id}.json");
 
                var data = new
                {
                    Id,
                    CustomerId = CustomerId.ToString(),
                    BookingId = BookingId.ToString(),
                    EstimatedPrice,
                    ActualPrice,
                    PriceDifference,
                    PriceDifferencePercent,
                    EvidenceFilePath,
                    SubmittedAt,
                    Status = Status.ToString(),
                    ApprovedRefundAmount,
                    DecisionReason,
                    ProcessedByRPA,
                    ProcessedAt
                };
 
                File.WriteAllText(path,
                    JsonSerializer.Serialize(data,
                        new JsonSerializerOptions
                        { WriteIndented = true }));
 
                Console.WriteLine("💾 Refund request saved to JSON.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not save refund request: {ex.Message}");
            }
        }
 
        public override string ToString()
        {
            return $"Refund #{Id} | " +
                   $"Booking: #{BookingId} | " +
                   $"Est: {EstimatedPrice:F2} NOK | " +
                   $"Actual: {ActualPrice:F2} NOK | " +
                   $"Diff: {PriceDifferencePercent:F1}% | " +
                   $"Status: {Status}";
        }
    }
}