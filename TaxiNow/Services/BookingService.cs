using System;
using System.Collections.Generic;
using System.Linq;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services
{
    public class BookingService
    {
        private readonly IRepository<Booking> _bookingRepository;
        private readonly DriverService _driverService;
        private readonly VehicleService _vehicleService;
        private int _bookingCounter = 1;

        public BookingService(
            IRepository<Booking> bookingRepository,
            DriverService driverService,
            VehicleService vehicleService)
        {
            _bookingRepository = bookingRepository;
            _driverService = driverService;
            _vehicleService = vehicleService;

            var existing = _bookingRepository.GetAll();
            if (existing.Any())
                _bookingCounter = existing.Count + 1;
        }

        public Booking CreateBooking(
            Customer customer,
            Driver driver,
            string pickupLocation,
            string destination,
            TaxiType taxiType,
            int numberOfPassengers = 1,
            DateTime? scheduledTime = null)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (!customer.CanBookTrip())
                throw new InvalidOperationException(
                    "Customer is blacklisted and cannot book.");

            if (scheduledTime.HasValue && scheduledTime.Value <= DateTime.UtcNow)
                throw new ArgumentException(
                    "Scheduled time must be in the future.");

            string bookingIdStr = $"B{_bookingCounter:D3}";
            BookingId.TryParse(bookingIdStr, out var bookingId);
            _bookingCounter++;

            var booking = new Booking(
                bookingId,
                customer.Id,
                driver.Id,
                pickupLocation,
                destination,
                taxiType,
                numberOfPassengers);

            if (scheduledTime.HasValue)
            {
                booking.ScheduledTime = scheduledTime;
                booking.IsPreScheduled = true;
            }

            AssignDriver(booking, taxiType);
            AssignVehicle(booking, numberOfPassengers);
            booking.EstimatedPrice = CalculateEstimatedPrice(
                booking, numberOfPassengers);
            booking.EstimatedWaitMinutes = new Random().Next(3, 15);

            if (booking.AssignedDriverId != null)
                booking.Status = BookingStatus.Accepted;

            _bookingRepository.Add(booking);
            return booking;
        }

        private void AssignDriver(Booking booking, TaxiType taxiType)
        {
            Driver? driver = null;

            if (taxiType == TaxiType.RosaTaxiNow)
            {
                driver = _driverService
                    .GetAvailableRosaTaxiDrivers()
                    .FirstOrDefault();
            }
            else
            {
                driver = _driverService
                    .GetAvailableDrivers()
                    .FirstOrDefault();
            }

            if (driver != null)
            {
                booking.AssignedDriverId = driver.Id;
                booking.AssignedDriverName = driver.Name;
                _driverService.SetDriverAvailability(driver.Id, false);
            }
        }

        private void AssignVehicle(Booking booking, int numberOfPassengers)
        {
            Vehicle? vehicle = null;

            if (numberOfPassengers > 7)
            {
                vehicle = _vehicleService
                    .GetAvailableVehiclesByType<MiniBus>()
                    .FirstOrDefault(v => v.IsAvailable);
            }
            else if (numberOfPassengers > 4)
            {
                vehicle = _vehicleService
                    .GetAvailableVehiclesByType<SevenSeaterCar>()
                    .FirstOrDefault(v => v.IsAvailable);
            }
            else
            {
                vehicle = _vehicleService
                    .GetAvailableVehiclesByType<StandardCar>()
                    .FirstOrDefault(v => v.IsAvailable);
            }

            if (vehicle != null)
            {
                booking.AssignedVehicleLicensePlate = vehicle.LicensePlate;
                vehicle.IsAvailable = false;
            }
        }

        private double CalculateEstimatedPrice(
            Booking booking, int numberOfPassengers)
        {
            double distance = Math.Round(
                new Random().NextDouble() * 20 + 2, 1);

            string? plate = booking.AssignedVehicleLicensePlate;
            if (!string.IsNullOrWhiteSpace(plate))
            {
                var vehicle = _vehicleService.GetVehicleByLicensePlate(plate);
                if (vehicle != null)
                    return (double)vehicle.CalculatePrice(distance);
            }

            return numberOfPassengers switch
            {
                > 7 => Math.Round(distance * 50, 2),
                > 4 => Math.Round(distance * 35, 2),
                _   => Math.Round(distance * 25, 2)
            };
        }

        public bool CancelBooking(BookingId id)
        {
            List<Booking> bookings = _bookingRepository.GetAll();
            Booking? booking = bookings.FirstOrDefault(b => b.Id == id);

            if (booking == null)
                throw new InvalidOperationException("Booking not found.");

            bool cancelled = booking.Cancel();

            if (cancelled)
            {
                if (booking.AssignedDriverId.HasValue)
                    _driverService.SetDriverAvailability(
                        booking.AssignedDriverId.Value, true);

                if (booking.AssignedVehicleLicensePlate != null)
                    _vehicleService.UpdateVehicleAvailability(
                        booking.AssignedVehicleLicensePlate, true);

                _bookingRepository.SaveAll(bookings);
            }
            return cancelled;
        }

        public void CompleteBooking(BookingId id, double actualPrice)
        {
            List<Booking> bookings = _bookingRepository.GetAll();
            Booking? booking = bookings.FirstOrDefault(b => b.Id == id);

            if (booking == null)
                throw new InvalidOperationException("Booking not found.");

            booking.ActualPrice = actualPrice;
            booking.Status = BookingStatus.Completed;
            booking.TripStatus = TripStatus.Completed;
            booking.CompletedAt = DateTime.UtcNow;

            if (booking.AssignedDriverId.HasValue)
                _driverService.SetDriverAvailability(
                    booking.AssignedDriverId.Value, true);

            if (booking.AssignedVehicleLicensePlate != null)
                _vehicleService.UpdateVehicleAvailability(
                    booking.AssignedVehicleLicensePlate, true);

            _bookingRepository.SaveAll(bookings);
        }

        public List<Booking> GetCustomerBookings(CustomerId customerId)
        {
            return _bookingRepository.GetAll()
                .Where(b => b.CustomerId.Equals(customerId))
                .OrderByDescending(b => b.BookedAt)
                .ToList();
        }

        public List<Booking> GetActiveBookings()
        {
            return _bookingRepository.GetAll()
                .Where(b => b.Status == BookingStatus.Accepted ||
                            b.Status == BookingStatus.InProgress)
                .ToList();
        }

        public List<Booking> GetScheduledBookings()
        {
            return _bookingRepository.GetAll()
                .Where(b => b.IsPreScheduled &&
                            b.Status == BookingStatus.Requested)
                .OrderBy(b => b.ScheduledTime)
                .ToList();
        }

        public List<Booking> GetAllBookings()
            => _bookingRepository.GetAll();
    }
}