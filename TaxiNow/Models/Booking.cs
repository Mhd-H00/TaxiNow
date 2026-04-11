using System;
using TaxiNow.Interfaces;
using TaxiNow.Enums;

namespace TaxiNow.Models
{
    public class Booking : IBookable
    {
        // Private fields for encapsulation
        private string _pickupLocation;
        private string _destination;
        private int _numberOfPassengers;
        private Customer _customer;
        private decimal _estimatedPrice;
        private int _estimatedWaitMinutes;

        // Properties
        public int Id { get; set; }
        
        // Validated property - Customer (cannot be null)
        public Customer Customer
        {
            get => _customer;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value), "Customer cannot be null.");
                _customer = value;
            }
        }

        public Driver AssignedDriver { get; set; }
        //public Vehicle AssignedVehicle { get; set; }
        public TaxiType TaxiType { get; set; }
        public BookingStatus Status { get; set; }
        
        // Validated property - PickupLocation (cannot be null or empty)
        public string PickupLocation
        {
            get => _pickupLocation;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value));
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Pickup location cannot be empty.", nameof(value));
                _pickupLocation = value;
            }
        }

        // Validated property - Destination (cannot be null or empty)
        public string Destination
        {
            get => _destination;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value));
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination cannot be empty.", nameof(value));
                _destination = value;
            }
        }

        // Validated property - EstimatedPrice (must be >= 0)
        public decimal EstimatedPrice
        {
            get => _estimatedPrice;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Estimated price cannot be negative.", nameof(value));
                _estimatedPrice = value;
            }
        }

        public decimal? ActualPrice { get; set; }
        public DateTime BookedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        
        // Validated property - EstimatedWaitMinutes (must be >= 0)
        public int EstimatedWaitMinutes
        {
            get => _estimatedWaitMinutes;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Estimated wait minutes cannot be negative.", nameof(value));
                _estimatedWaitMinutes = value;
            }
        }
        
        // Validated property - NumberOfPassengers (minimum 1)
        public int NumberOfPassengers
        {
            get => _numberOfPassengers;
            set
            {
                if (value < 1)
                    throw new ArgumentException("Number of passengers must be at least 1.", nameof(value));
                _numberOfPassengers = value;
            }
        }

        public DateTime? ScheduledTime { get; set; }
        public bool IsPreScheduled { get; set; }
        //public Trip Trip { get; set; }

        // Constructor
        public Booking()
        {
            BookedAt = DateTime.Now;
            //Status = BookingStatus.Pending;
        }

        // IBookable interface implementation
        public bool Cancel()
        {
            if (Status == BookingStatus.Completed || Status == BookingStatus.Cancelled)
            {
                return false; // Cannot cancel completed or already cancelled bookings
            }

            Status = BookingStatus.Cancelled;
            return true;
        }

        // IBookable interface implementation
        public string GetBookingSummary()
        {
            return $"Booking #{Id}\n" +
                   $"Customer: {Customer?.Name ?? "N/A"}\n" +
                   $"From: {PickupLocation}\n" +
                   $"To: {Destination}\n" +
                   $"Passengers: {NumberOfPassengers}\n" +
                   $"Taxi Type: {TaxiType}\n" +
                   $"Status: {Status}\n" +
                   $"Estimated Price: {EstimatedPrice:C}\n" +
                   $"Booked At: {BookedAt:yyyy-MM-dd HH:mm}\n" +
                   (IsPreScheduled ? $"Scheduled For: {ScheduledTime:yyyy-MM-dd HH:mm}\n" : "") +
                   $"Estimated Wait: {EstimatedWaitMinutes} minutes";
        }

        // Additional method - GetReceipt
        public string GetReceipt()
        {
            if (Status != BookingStatus.Completed)
            {
                return "Receipt not available - booking not completed";
            }

            return $"========== RECEIPT ==========\n" +
                   $"Booking ID: {Id}\n" +
                   $"Date: {CompletedAt:yyyy-MM-dd HH:mm}\n" +
                   $"Customer: {Customer?.Name ?? "N/A"}\n" +
                   $"Driver: {AssignedDriver?.Name ?? "N/A"}\n" +
                   //$"Vehicle: {AssignedVehicle?.LicensePlate ?? "N/A"}\n" +
                   $"----------------------------\n" +
                   $"From: {PickupLocation}\n" +
                   $"To: {Destination}\n" +
                   $"Passengers: {NumberOfPassengers}\n" +
                   $"Taxi Type: {TaxiType}\n" +
                   $"----------------------------\n" +
                   $"Estimated Price: {EstimatedPrice:C}\n" +
                   $"Actual Price: {ActualPrice:C}\n" +
                   $"============================\n" +
                   $"Thank you for your business!";
        }
    }
}