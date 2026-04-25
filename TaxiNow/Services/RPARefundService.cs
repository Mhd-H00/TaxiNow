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

    var lang = LanguageService.Current;

    request.ProcessedByRPA = true;
    request.ProcessedAt = DateTime.UtcNow;

    double diff = request.PriceDifferencePercent;

    ShowRPAProcessing(request, diff);

    if (diff <= 0)
    {
        request.Status = RefundStatus.Rejected;
        request.ApprovedRefundAmount = 0;
        _lastReason = lang.GetText("rpa_rejected_no_diff");
    }
    else if (diff < PartialRefundThreshold)
    {
        request.Status = RefundStatus.Rejected;
        request.ApprovedRefundAmount = 0;
        _lastReason = $"{lang.GetText("rpa_rejected_small")} ({diff:F1}%)";
    }
    else if (diff < AutoApproveThreshold)
    {
        request.Status = RefundStatus.ApprovedPartial;
        request.ApprovedRefundAmount =
            Math.Round(request.PriceDifference * 0.5, 2);
        _lastReason = $"{lang.GetText("rpa_partial")} ({diff:F1}%)";
    }
    else if (diff < EscalateThreshold)
    {
        request.Status = RefundStatus.ApprovedFull;
        request.ApprovedRefundAmount =
            Math.Round(request.PriceDifference, 2);
        _lastReason = $"{lang.GetText("rpa_full")} ({diff:F1}%)";
    }
    else
    {
        request.Status = RefundStatus.Escalated;
        request.ApprovedRefundAmount = 0;
        _lastReason = $"{lang.GetText("rpa_escalated")} ({diff:F1}%)";
    }

    request.DecisionReason = _lastReason;
    _requests.Add(request);

    ShowDecision(request);
    request.SaveToJson(_dataPath);

    return request.Status == RefundStatus.ApprovedFull ||
           request.Status == RefundStatus.ApprovedPartial;
}

private void ShowRPAProcessing(RefundRequest request, double diff)
{
    var lang = LanguageService.Current;
    Console.WriteLine("\n╔══════════════════════════════════════╗");
    Console.WriteLine($"║  🤖 {lang.GetText("rpa_processing"),-33}║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine($"║ {lang.GetText("rpa_booking"),-12} #{request.BookingId,-24}║");
    Console.WriteLine($"║ {lang.GetText("estimated_price"),-12} {request.EstimatedPrice:F2} NOK{string.Empty,-15}║");
    Console.WriteLine($"║ {lang.GetText("actual_price"),-12} {request.ActualPrice:F2} NOK{string.Empty,-15}║");
    Console.WriteLine($"║ {lang.GetText("rpa_difference"),-12} {request.PriceDifference:F2} NOK{string.Empty,-15}║");
    Console.WriteLine($"║ {lang.GetText("rpa_diff_percent"),-12} {diff:F1}%{string.Empty,-24}║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine($"║ {lang.GetText("rpa_rules"),-38}║");
    Console.WriteLine($"║  < 10%:  {lang.GetText("rpa_rule_rejected"),-29}║");
    Console.WriteLine($"║ 10-20%:  {lang.GetText("rpa_rule_partial"),-29}║");
    Console.WriteLine($"║ 20-50%:  {lang.GetText("rpa_rule_full"),-29}║");
    Console.WriteLine($"║  > 50%:  {lang.GetText("rpa_rule_escalated"),-29}║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    System.Threading.Thread.Sleep(800);
}

private void ShowDecision(RefundRequest request)
{
    var lang = LanguageService.Current;
    string icon = request.Status switch
    {
        RefundStatus.ApprovedFull    => "✅",
        RefundStatus.ApprovedPartial => "🔶",
        RefundStatus.Rejected        => "❌",
        RefundStatus.Escalated       => "📋",
        _                            => "❓"
    };

    Console.WriteLine("\n╔══════════════════════════════════════╗");
    Console.WriteLine($"║  {lang.GetText("rpa_decision"),-36}║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine($"║ {lang.GetText("rpa_status"),-10} {icon} {request.Status,-24}║");
    Console.WriteLine($"║ {lang.GetText("rpa_reason"),-10} {request.DecisionReason,-28}║");

    if (request.ApprovedRefundAmount > 0)
        Console.WriteLine(
            $"║ {lang.GetText("rpa_refund_amount"),-10} {request.ApprovedRefundAmount:F2} NOK{string.Empty,-17}║");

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