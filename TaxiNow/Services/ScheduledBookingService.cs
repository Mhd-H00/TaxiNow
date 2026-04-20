using System;
using System.Collections.Generic;
using System.Linq;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;
 
namespace TaxiNow.Services
{
    public class ScheduledBookingService
    {
        private readonly IRepository<Booking> _bookingRepository;
        private readonly BookingService _bookingService;
 
        public ScheduledBookingService(
            IRepository<Booking> bookingRepository,
            BookingService bookingService)
        {
            _bookingRepository = bookingRepository;
            _bookingService = bookingService;
        }
 
        public Booking ScheduleBooking(
            Customer customer,
            Driver driver,
            string pickupLocation,
            string destination,
            TaxiType taxiType,
            DateTime scheduledTime,
            int numberOfPassengers = 1)
        {
            if (scheduledTime <= DateTime.UtcNow)
                throw new ArgumentException(
                    "Scheduled time must be in the future.");
 
            if (scheduledTime > DateTime.UtcNow.AddDays(30))
                throw new ArgumentException(
                    "Cannot schedule more than 30 days in advance.");
 
            var booking = _bookingService.CreateBooking(
                customer,
                driver,
                pickupLocation,
                destination,
                taxiType,
                numberOfPassengers,
                scheduledTime);
 
            Console.WriteLine($"\n✓ Trip scheduled for: " +
                $"{scheduledTime:dd.MM.yyyy HH:mm}");
            Console.WriteLine(booking.GetBookingSummary());
 
            return booking;
        }
 
        public bool CancelScheduledBooking(BookingId id)
        {
            List<Booking> bookings = _bookingRepository.GetAll();
            Booking? booking = bookings.FirstOrDefault(b => b.Id == id);
 
            if (booking == null)
                throw new InvalidOperationException("Booking not found.");
 
            if (!booking.IsPreScheduled)
                throw new InvalidOperationException(
                    "This is not a scheduled booking.");
 
            if (booking.Status == BookingStatus.Completed)
                throw new InvalidOperationException(
                    "Cannot cancel a completed booking.");
 
            bool cancelled = _bookingService.CancelBooking(id);
 
            if (cancelled)
                Console.WriteLine($"✓ Scheduled booking #{id} cancelled.");
 
            return cancelled;
        }
 
        public List<Booking> GetCustomerScheduledBookings(CustomerId customerId)
        {
            return _bookingRepository.GetAll()
                .Where(b => b.CustomerId.Equals(customerId) &&
                            b.IsPreScheduled &&
                            b.Status != BookingStatus.Cancelled)
                .OrderBy(b => b.ScheduledTime)
                .ToList();
        }
 
        public List<Booking> GetAllScheduledBookings()
        {
            return _bookingRepository.GetAll()
                .Where(b => b.IsPreScheduled &&
                            b.Status != BookingStatus.Cancelled &&
                            b.Status != BookingStatus.Completed)
                .OrderBy(b => b.ScheduledTime)
                .ToList();
        }
 
        public List<Booking> GetUpcomingReminders(int withinMinutes = 30)
        {
            DateTime now = DateTime.UtcNow;
            DateTime threshold = now.AddMinutes(withinMinutes);
 
            return _bookingRepository.GetAll()
                .Where(b => b.IsPreScheduled &&
                            b.Status == BookingStatus.Accepted &&
                            b.ScheduledTime.HasValue &&
                            b.ScheduledTime.Value >= now &&
                            b.ScheduledTime.Value <= threshold)
                .OrderBy(b => b.ScheduledTime)
                .ToList();
        }
 
        public void ShowReminderIfNeeded(CustomerId customerId)
        {
            var reminders = GetUpcomingReminders()
                .Where(b => b.CustomerId.Equals(customerId))
                .ToList();
 
            if (!reminders.Any()) return;
 
            Console.WriteLine("\n╔══════════════════════════════════╗");
            Console.WriteLine("║         UPCOMING TRIPS           ║");
            Console.WriteLine("╠══════════════════════════════════╣");
 
            foreach (var booking in reminders)
            {
                TimeSpan timeLeft = booking.ScheduledTime!.Value - DateTime.UtcNow;
                Console.WriteLine($"║ ⏰ Trip in {timeLeft.TotalMinutes:F0} minutes          ║");
                Console.WriteLine($"║ From: {booking.PickupLocation,-27}║");
                Console.WriteLine($"║ To:   {booking.Destination,-27}║");
            }
            Console.WriteLine("╚══════════════════════════════════╝");
        }
 
        public void ShowAllScheduledBookings()
        {
            var bookings = GetAllScheduledBookings();
 
            if (!bookings.Any())
            {
                Console.WriteLine("No scheduled bookings found.");
                return;
            }
 
            Console.WriteLine("\n=== ALL SCHEDULED BOOKINGS ===\n");
            foreach (var booking in bookings)
            {
                Console.WriteLine($"Booking #{booking.Id} | " +
                    $"Customer: {booking.CustomerId} | " +
                    $"Scheduled: {booking.ScheduledTime:dd.MM.yyyy HH:mm} | " +
                    $"{booking.PickupLocation} → {booking.Destination} | " +
                    $"Status: {booking.Status}");
            }
        }
 
        public void ShowCustomerScheduledBookings(CustomerId customerId)
        {
            var bookings = GetCustomerScheduledBookings(customerId);
 
            if (!bookings.Any())
            {
                Console.WriteLine("No scheduled bookings found.");
                return;
            }
 
            Console.WriteLine("\n=== YOUR SCHEDULED TRIPS ===\n");
            foreach (var booking in bookings)
            {
                TimeSpan timeLeft = booking.ScheduledTime!.Value - DateTime.UtcNow;
                Console.WriteLine($"Booking #{booking.Id} | " +
                    $"Scheduled: {booking.ScheduledTime:dd.MM.yyyy HH:mm} | " +
                    $"In: {timeLeft.TotalHours:F1} hours | " +
                    $"{booking.PickupLocation} → {booking.Destination} | " +
                    $"Est: {booking.EstimatedPrice:F2} NOK");
            }
        }
    }
}