using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;
 
namespace TaxiNow.Services
{
    public class TripOfferService
    {
        private readonly IRepository<Booking> _bookingRepository;
        private readonly DriverService _driverService;
        private List<TripOffer> _offers = new List<TripOffer>();
        private List<DriverRejectionLog> _rejectionLogs = new List<DriverRejectionLog>();
        private readonly string _dataPath;
        private int _nextOfferId = 1;
 
        public TripOfferService(
            IRepository<Booking> bookingRepository,
            DriverService driverService,
            string dataPath = "Data")
        {
            _bookingRepository = bookingRepository;
            _driverService = driverService;
            _dataPath = dataPath;
        }
 
        public TripOfferResponse OfferTripToDriver(
            Booking booking, Driver driver)
        {
            if (HasReachedRejectionLimit(driver.Id))
            {
                Console.WriteLine($"\n⚠️  Driver {driver.Name} has reached " +
                    $"max rejections for today.");
                return TripOfferResponse.Rejected;
            }
 
            var offer = new TripOffer(_nextOfferId++, booking.Id, driver.Id);
            _offers.Add(offer);
 
            ShowTripDetails(booking, driver);
 
            var response = WaitForDriverResponse(offer);
            offer.Response = response;
            offer.RespondedAt = DateTime.UtcNow;
 
            if (response == TripOfferResponse.Rejected)
                LogRejection(driver.Id);
 
            SaveOffersToJson();
            return response;
        }
 
        private void ShowTripDetails(Booking booking, Driver driver)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║          NEW TRIP OFFER              ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ From:       {booking.PickupLocation,-27}║");
            Console.WriteLine($"║ To:         {booking.Destination,-27}║");
            Console.WriteLine($"║ Passengers: {booking.NumberOfPassengers,-27}║");
            Console.WriteLine($"║ Est. Price: {booking.EstimatedPrice:F2} NOK{string.Empty,-20}║");
            Console.WriteLine($"║ Type:       {booking.TaxiType,-27}║");
 
            string vehicleType = booking.NumberOfPassengers switch
            {
> 7 => "MiniBus required",
> 4 => "7-Seater required",
                _   => "Standard Car"
            };
            Console.WriteLine($"║ Vehicle:    {vehicleType,-27}║");
 
            if (booking.IsPreScheduled && booking.ScheduledTime.HasValue)
                Console.WriteLine($"║ Scheduled:  " +
                    $"{booking.ScheduledTime:dd.MM.yyyy HH:mm,-27}║");
 
            Console.WriteLine("╠══════════════════════════════════════╣");
 
            int rejectionsLeft = 3 - GetTodayRejections(driver.Id);
            Console.WriteLine($"║ Rejections left today: {rejectionsLeft,-17}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
        }
 
        private TripOfferResponse WaitForDriverResponse(TripOffer offer)
        {
            Console.WriteLine($"\nAccept trip? (A = Accept / R = Reject)");
            Console.WriteLine($"You have {offer.TimeoutSeconds} seconds!");
 
            DateTime deadline = offer.ExpiresAt;
 
            while (DateTime.UtcNow < deadline)
            {
                TimeSpan remaining = deadline - DateTime.UtcNow;
                Console.Write($"\r⏱️  Time remaining: {remaining.Seconds:D2}s | Press A or R: ");
 
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(intercept: true);
 
                    if (key.Key == ConsoleKey.A)
                    {
                        Console.WriteLine("\n✓ Trip ACCEPTED!");
                        return TripOfferResponse.Accepted;
                    }
 
                    if (key.Key == ConsoleKey.R)
                    {
                        Console.WriteLine("\n✗ Trip REJECTED.");
                        return TripOfferResponse.Rejected;
                    }
                }
 
                System.Threading.Thread.Sleep(100);
            }
 
            Console.WriteLine("\n⏰ Time expired — offer REJECTED automatically.");
            return TripOfferResponse.Expired;
        }
 
        public bool OfferToNextAvailableDriver(
            Booking booking, TaxiType taxiType)
        {
            List<Driver> drivers = taxiType == TaxiType.RosaTaxiNow
                ? _driverService.GetAvailableRosaTaxiDrivers()
                : _driverService.GetAvailableDrivers();
 
            foreach (var driver in drivers)
            {
                if (HasReachedRejectionLimit(driver.Id))
                    continue;
 
                var response = OfferTripToDriver(booking, driver);
 
                if (response == TripOfferResponse.Accepted)
                {
                    booking.AssignedDriverId = driver.Id;
                    booking.AssignedDriverName = driver.Name;
                    booking.Status = BookingStatus.Accepted;
                    _driverService.SetDriverAvailability(driver.Id, false);
 
                    Console.WriteLine($"\n✓ Trip assigned to {driver.Name}!");
                    SaveOffersToJson();
                    return true;
                }
 
                Console.WriteLine($"Finding next available driver...");
            }
 
            Console.WriteLine("\n❌ No driver accepted the trip.");
            booking.Status = BookingStatus.Cancelled;
            return false;
        }
 
        private void LogRejection(DriverId driverId)
        {
            var log = _rejectionLogs.FirstOrDefault(
                r => r.DriverId.Equals(driverId) &&
                     r.Date == DateTime.UtcNow.Date);
 
            if (log == null)
            {
                log = new DriverRejectionLog(driverId);
                _rejectionLogs.Add(log);
            }
 
            log.AddRejection();
            Console.WriteLine($"⚠️  Rejection logged. " +
                $"Total today: {log.RejectionCount}/3");
        }
 
        public bool HasReachedRejectionLimit(DriverId driverId)
        {
            var log = _rejectionLogs.FirstOrDefault(
                r => r.DriverId.Equals(driverId) &&
                     r.Date == DateTime.UtcNow.Date);
 
            return log?.HasReachedLimit() ?? false;
        }
 
        public int GetTodayRejections(DriverId driverId)
        {
            var log = _rejectionLogs.FirstOrDefault(
                r => r.DriverId.Equals(driverId) &&
                     r.Date == DateTime.UtcNow.Date);
 
            return log?.RejectionCount ?? 0;
        }
 
        public List<TripOffer> GetDriverOfferHistory(DriverId driverId)
        {
            return _offers
                .Where(o => o.DriverId.Equals(driverId))
                .OrderByDescending(o => o.OfferedAt)
                .ToList();
        }
 
        public void ShowDriverOfferHistory(DriverId driverId)
        {
            var history = GetDriverOfferHistory(driverId);
 
            if (!history.Any())
            {
                Console.WriteLine("No offer history found.");
                return;
            }
 
            Console.WriteLine("\n=== YOUR TRIP OFFER HISTORY ===\n");
            foreach (var offer in history)
            {
                Console.WriteLine($"Offer #{offer.Id} | " +
                    $"Booking: #{offer.BookingId} | " +
                    $"Response: {offer.Response} | " +
                    $"Time: {offer.OfferedAt:dd.MM.yyyy HH:mm}");
            }
        }
 
        private void SaveOffersToJson()
        {
            try
            {
                var offersData = _offers.Select(o => new
                {
                    o.Id,
                    BookingId = o.BookingId.ToString(),
                    DriverId = o.DriverId.ToString(),
                    o.OfferedAt,
                    o.ExpiresAt,
                    o.Response,
                    o.RespondedAt
                });
 
                string offersPath = Path.Combine(_dataPath, "trip_offers.json");
                File.WriteAllText(offersPath,
                    JsonSerializer.Serialize(offersData,
                        new JsonSerializerOptions { WriteIndented = true }));
 
                var rejectionsData = _rejectionLogs.Select(r => new
                {
                    DriverId = r.DriverId.ToString(),
                    r.RejectionCount,
                    r.Date
                });
 
                string rejectionsPath = Path.Combine(
                    _dataPath, "rejection_logs.json");
                File.WriteAllText(rejectionsPath,
                    JsonSerializer.Serialize(rejectionsData,
                        new JsonSerializerOptions { WriteIndented = true }));
 
                Console.WriteLine("✓ Offer history saved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not save offers: {ex.Message}");
            }
        }
    }
}