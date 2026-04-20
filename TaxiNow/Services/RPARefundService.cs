using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services
{
    public class RPARefundService : IRefundProcessor
    {
        private const double AutoApproveThreshold  = 20.0;
        private const double PartialRefundThreshold = 10.0;
        private const double EscalateThreshold     = 50.0;

        private List<RefundRequest> _requests
            = new List<RefundRequest>();
        private string _lastReason = string.Empty;
        private int _nextId = 1;
        private readonly string _dataPath;

        public RPARefundService(string dataPath = "Data")
        {
            _dataPath = dataPath;
        }

        public bool ProcessRefund(RefundRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            request.ProcessedByRPA = true;
            request.ProcessedAt = DateTime.UtcNow;

            double diff = request.PriceDifferencePercent;

            ShowRPAProcessing(request, diff);

            if (diff <= 0)
            {
                request.Status = RefundStatus.Rejected;
                request.ApprovedRefundAmount = 0;
                _lastReason =
                    "Actual price is not higher than estimated.";
            }
            else if (diff < PartialRefundThreshold)
            {
                request.Status = RefundStatus.Rejected;
                request.ApprovedRefundAmount = 0;
                _lastReason =
                    $"Difference of {diff:F1}% is within " +
                    "acceptable range (under 10%).";
            }
            else if (diff < AutoApproveThreshold)
            {
                request.Status = RefundStatus.ApprovedPartial;
                request.ApprovedRefundAmount =
                    Math.Round(request.PriceDifference * 0.5, 2);
                _lastReason =
                    $"Partial refund (50%) approved. " +
                    $"Difference was {diff:F1}%.";
            }
            else if (diff < EscalateThreshold)
            {
                request.Status = RefundStatus.ApprovedFull;
                request.ApprovedRefundAmount =
                    Math.Round(request.PriceDifference, 2);
                _lastReason =
                    $"Full refund approved. Price exceeded " +
                    $"estimate by {diff:F1}%.";
            }
            else
            {
                request.Status = RefundStatus.Escalated;
                request.ApprovedRefundAmount = 0;
                _lastReason =
                    $"Difference of {diff:F1}% too large for " +
                    "auto-processing. Escalated to admin.";
            }

            request.DecisionReason = _lastReason;
            _requests.Add(request);

            ShowDecision(request);
            request.SaveToJson(_dataPath);

            return request.Status == RefundStatus.ApprovedFull ||
                   request.Status == RefundStatus.ApprovedPartial;
        }

        private void ShowRPAProcessing(
            RefundRequest request, double diff)
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║        🤖 RPA PROCESSING...          ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Booking:    #{request.BookingId,-24}║");
            Console.WriteLine($"║ Estimated:  {request.EstimatedPrice:F2} NOK{string.Empty,-18}║");
            Console.WriteLine($"║ Actual:     {request.ActualPrice:F2} NOK{string.Empty,-18}║");
            Console.WriteLine($"║ Difference: {request.PriceDifference:F2} NOK{string.Empty,-18}║");
            Console.WriteLine($"║ Diff %:     {diff:F1}%{string.Empty,-24}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║ Applying rules:                      ║");
            Console.WriteLine($"║  < 10%:  Rejected{string.Empty,-21}║");
            Console.WriteLine($"║ 10-20%:  Partial refund (50%){string.Empty,-10}║");
            Console.WriteLine($"║ 20-50%:  Full refund{string.Empty,-18}║");
            Console.WriteLine($"║  > 50%:  Escalated to admin{string.Empty,-12}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            System.Threading.Thread.Sleep(800);
        }

        private void ShowDecision(RefundRequest request)
        {
            string icon = request.Status switch
            {
                RefundStatus.ApprovedFull    => "✅",
                RefundStatus.ApprovedPartial => "🔶",
                RefundStatus.Rejected        => "❌",
                RefundStatus.Escalated       => "📋",
                _                            => "❓"
            };

            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║           RPA DECISION               ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Status:  {icon} {request.Status,-26}║");
            Console.WriteLine($"║ Reason:  {request.DecisionReason,-28}║");

            if (request.ApprovedRefundAmount > 0)
                Console.WriteLine(
                    $"║ Refund:  {request.ApprovedRefundAmount:F2} NOK{string.Empty,-20}║");

            Console.WriteLine("╚══════════════════════════════════════╝");
        }

        public string GetDecisionReason() => _lastReason;

        public RefundRequest CreateRefundRequest(
            CustomerId customerId, BookingId bookingId,
            double estimated, double actual,
            string evidencePath)
        {
            return new RefundRequest(
                _nextId++, customerId, bookingId,
                estimated, actual, evidencePath);
        }

        public List<RefundRequest> GetAllRequests()
            => _requests;

        public List<RefundRequest> GetEscalatedRequests()
        {
            return _requests
                .Where(r => r.Status == RefundStatus.Escalated)
                .ToList();
        }

        public List<RefundRequest> GetApprovedRequests()
        {
            return _requests
                .Where(r =>
                    r.Status == RefundStatus.ApprovedFull ||
                    r.Status == RefundStatus.ApprovedPartial)
                .ToList();
        }
    }
}