using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Interfaces;
using TaxiNow.Models;
 
namespace TaxiNow.Services
{
    public class DriverPerformanceService
    {
        private readonly IRepository<Booking> _bookingRepository;
        private List<DriverDailyReport> _reports
            = new List<DriverDailyReport>();
        private readonly FatigueMonitoringService _fatigueService;
        private readonly string _dataPath;
        private int _nextReportId = 1;
 
        public DriverPerformanceService(
            IRepository<Booking> bookingRepository,
            FatigueMonitoringService fatigueService,
            string dataPath = "Data")
        {
            _bookingRepository = bookingRepository;
            _fatigueService = fatigueService;
            _dataPath = dataPath;
        }
 
        public DriverDailyReport GenerateEndOfShiftReport(
            Driver driver, double fuelCost = 0)
        {
            var report = new DriverDailyReport(driver.Id, driver.Name)
            {
                Id = _nextReportId++
            };
 
            var allBookings = _bookingRepository.GetAll();
 
            CalculateTodayStats(report, driver, allBookings);
            CalculateAllTimeStats(report, driver, allBookings);
            CalculateYesterdayStats(report, driver, allBookings);
            CalculateFatigueStats(report, driver);
 
            report.FuelCost = fuelCost;
 
            _reports.Add(report);
            ShowReport(report);
            SaveReportToJson(report);
 
            return report;
        }
 
        private void CalculateTodayStats(
            DriverDailyReport report, Driver driver,
            List<Booking> allBookings)
        {
            var todayBookings = allBookings
                .Where(b =>
                    b.AssignedDriverId.HasValue &&
                    b.AssignedDriverId.Value.Equals(driver.Id) &&
                    b.CompletedAt.HasValue &&
                    b.CompletedAt.Value.Date == DateTime.UtcNow.Date &&
                    b.Status == Enums.BookingStatus.Completed)
                .ToList();
 
            report.TotalTripsToday = todayBookings.Count;
            report.TotalEarningsToday = todayBookings
                .Sum(b => b.ActualPrice);
 
            report.AverageRatingToday = todayBookings.Any()
                ? Math.Round(todayBookings.Average(b => 4.0), 1)
                : 0;
 
            var bestTrip = todayBookings
                .OrderByDescending(b => b.ActualPrice)
                .FirstOrDefault();
 
            if (bestTrip != null)
            {
                report.BestTripEarnings = bestTrip.ActualPrice;
                report.BestTripRoute =
                    $"{bestTrip.PickupLocation} → {bestTrip.Destination}";
            }
 
            report.TripSummaries = todayBookings
                .Select(b => $"#{b.Id} | " +
                    $"{b.PickupLocation} → {b.Destination} | " +
                    $"{b.ActualPrice:F2} NOK")
                .ToList();
        }
 
        private void CalculateAllTimeStats(
            DriverDailyReport report, Driver driver,
            List<Booking> allBookings)
        {
            var allDriverBookings = allBookings
                .Where(b =>
                    b.AssignedDriverId.HasValue &&
                    b.AssignedDriverId.Value.Equals(driver.Id) &&
                    b.Status == Enums.BookingStatus.Completed)
                .ToList();
 
            report.TotalTripsAllTime = allDriverBookings.Count;
            report.TotalEarningsAllTime = allDriverBookings
                .Sum(b => b.ActualPrice);
        }
 
        private void CalculateYesterdayStats(
            DriverDailyReport report, Driver driver,
            List<Booking> allBookings)
        {
            DateTime yesterday = DateTime.UtcNow.Date.AddDays(-1);
 
            var yesterdayBookings = allBookings
                .Where(b =>
                    b.AssignedDriverId.HasValue &&
                    b.AssignedDriverId.Value.Equals(driver.Id) &&
                    b.CompletedAt.HasValue &&
                    b.CompletedAt.Value.Date == yesterday &&
                    b.Status == Enums.BookingStatus.Completed)
                .ToList();
 
            report.YesterdayTrips = yesterdayBookings.Count;
            report.YesterdayEarnings = yesterdayBookings
                .Sum(b => b.ActualPrice);
        }
 
        private void CalculateFatigueStats(
            DriverDailyReport report, Driver driver)
        {
            if (driver.StartOfWorkDay == default)
                return;
 
            TimeSpan duration = DateTime.Now - driver.StartOfWorkDay;
            report.HoursOnDuty = Math.Round(duration.TotalHours, 1);
 
            report.FatiguedHours = report.HoursOnDuty > 8
                ? Math.Round(report.HoursOnDuty - 8, 1)
                : 0;
        }
 
        private void ShowReport(DriverDailyReport report)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║       END OF SHIFT REPORT            ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Driver:     {report.DriverName,-26}║");
            Console.WriteLine($"║ Date:       {report.Date:dd.MM.yyyy,-26}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║           TODAY'S STATS              ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Trips:      {report.TotalTripsToday,-26}║");
            Console.WriteLine($"║ Earnings:   {report.TotalEarningsToday:F2} NOK{string.Empty,-19}║");
            Console.WriteLine($"║ Avg Rating: {report.AverageRatingToday:F1} / 5.0{string.Empty,-19}║");
 
            if (!string.IsNullOrEmpty(report.BestTripRoute))
            {
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine("║           BEST TRIP TODAY            ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║ Route:      {report.BestTripRoute,-26}║");
                Console.WriteLine($"║ Earnings:   {report.BestTripEarnings:F2} NOK{string.Empty,-19}║");
            }
 
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║         COMPARISON WITH YESTERDAY    ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Yesterday:  {report.YesterdayEarnings:F2} NOK{string.Empty,-19}║");
            Console.WriteLine($"║ Today:      {report.TotalEarningsToday:F2} NOK{string.Empty,-19}║");
 
            string changeIcon = report.EarningsChange >= 0 ? "📈" : "📉";
            string changeText = $"{changeIcon} {Math.Abs(report.EarningsChange):F1}% " +
                (report.EarningsChange >= 0 ? "more" : "less");
            Console.WriteLine($"║ Change:     {changeText,-26}║");
 
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║           FATIGUE & FUEL             ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Hours on duty:  {report.HoursOnDuty:F1}h{string.Empty,-20}║");
 
            if (report.FatiguedHours > 0)
                Console.WriteLine($"║ ⚠️  Fatigued:    {report.FatiguedHours:F1}h{string.Empty,-20}║");
 
            if (report.FuelCost > 0)
            {
                Console.WriteLine($"║ Fuel cost:  {report.FuelCost:F2} NOK{string.Empty,-19}║");
                Console.WriteLine($"║ Net earned: {report.NetEarnings:F2} NOK{string.Empty,-19}║");
            }
 
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║            ALL TIME STATS            ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Total trips:    {report.TotalTripsAllTime,-22}║");
            Console.WriteLine($"║ Total earnings: {report.TotalEarningsAllTime:F2} NOK{string.Empty,-14}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
 
            if (report.TripSummaries.Any())
            {
                Console.WriteLine("\n── Today's Trips ───────────────────────");
                foreach (var summary in report.TripSummaries)
                    Console.WriteLine($"  {summary}");
            }
 
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
 
        public void ShowDriverRanking()
        {
            Console.WriteLine("\n=== DRIVER PERFORMANCE RANKING ===\n");
 
            if (!_reports.Any())
            {
                Console.WriteLine("No performance data available.");
                return;
            }
 
            var ranking = _reports
                .GroupBy(r => r.DriverName)
                .Select(g => new
                {
                    Name = g.Key,
                    TotalEarnings = g.Sum(r => r.TotalEarningsToday),
                    TotalTrips = g.Sum(r => r.TotalTripsToday),
                    AvgRating = g.Average(r => r.AverageRatingToday)
                })
                .OrderByDescending(d => d.TotalEarnings)
                .ToList();
 
            int rank = 1;
            foreach (var driver in ranking)
            {
                string medal = rank switch
                {
                    1 => "🥇",
                    2 => "🥈",
                    3 => "🥉",
                    _ => $"{rank}."
                };
 
                Console.WriteLine($"{medal} {driver.Name,-20} | " +
                    $"Earnings: {driver.TotalEarnings:F2} NOK | " +
                    $"Trips: {driver.TotalTrips} | " +
                    $"Rating: {driver.AvgRating:F1}");
                rank++;
            }
        }
 
        private void SaveReportToJson(DriverDailyReport report)
        {
            try
            {
                Directory.CreateDirectory(_dataPath);
                string path = Path.Combine(
                    _dataPath,
                    $"driver_report_{report.DriverId}_{report.Date:yyyyMMdd}.json");
 
                var data = new
                {
                    report.Id,
                    DriverId = report.DriverId.ToString(),
                    report.DriverName,
                    Date = report.Date.ToString("dd.MM.yyyy"),
                    report.TotalTripsToday,
                    report.TotalEarningsToday,
                    report.AverageRatingToday,
                    report.BestTripEarnings,
                    report.BestTripRoute,
                    report.TotalTripsAllTime,
                    report.TotalEarningsAllTime,
                    report.YesterdayTrips,
                    report.YesterdayEarnings,
                    EarningsChange = $"{report.EarningsChange:F1}%",
                    report.HoursOnDuty,
                    report.FatiguedHours,
                    report.FuelCost,
                    report.NetEarnings,
                    report.TripSummaries
                };
 
                File.WriteAllText(path,
                    JsonSerializer.Serialize(data,
                        new JsonSerializerOptions
                        { WriteIndented = true }));
 
                Console.WriteLine("💾 Daily report saved to JSON.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not save report: {ex.Message}");
            }
        }
    }
}