using System;
using System.Collections.Generic;
using TaxiNow.Enums;

namespace TaxiNow.Models
{
    public class Trip
    {
        private int _customerRating;

        public int Id { get; set; }
        public Booking? Booking { get; set; }
        public TripStatus Status { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal? FinalPrice { get; set; }

        public int CustomerRating
        {
            get => _customerRating;
            set
            {
                if (value < 1 || value > 5)
                    throw new ArgumentException(
                        "Customer rating must be between 1 and 5.", nameof(value));
                _customerRating = value;
            }
        }

        public string CustomerFeedback { get; set; } = string.Empty;
        public bool EmergencyActivated { get; set; } = false;
        public List<string> RouteLog { get; set; } = new List<string>();
        public double SimulatedSpeed { get; set; }
        public bool SpeedWarningTriggered { get; set; } = false;
        public double ActualDistanceKm { get; set; }

        public Trip()
        {
            Status = TripStatus.NotStarted;
            RouteLog = new List<string>();
        }

        public void StartTrip()
        {
            if (Status == TripStatus.InProgress)
                throw new InvalidOperationException("Trip has already started.");
            if (Status == TripStatus.Completed)
                throw new InvalidOperationException("Cannot restart a completed trip.");

            Status = TripStatus.InProgress;
            StartTime = DateTime.UtcNow;
        }

        public void EndTrip(double finalPrice)
        {
            if (Status != TripStatus.InProgress)
                throw new InvalidOperationException("Trip must be in progress to end it.");
            if (finalPrice < 0)
                throw new ArgumentException(
                    "Final price cannot be negative.", nameof(finalPrice));

            Status = TripStatus.Completed;
            EndTime = DateTime.UtcNow;
            FinalPrice = (decimal)finalPrice;
        }

        public TimeSpan GetTripDuration()
        {
            if (StartTime == null)
                return TimeSpan.Zero;
            if (EndTime == null)
                return DateTime.UtcNow - StartTime.Value;

            return EndTime.Value - StartTime.Value;
        }

        public void LogLocation(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
                throw new ArgumentException(
                    "Location cannot be empty.", nameof(location));

            RouteLog.Add($"{DateTime.UtcNow:HH:mm:ss} - {location}");
        }

        public string GetTripSummary()
        {
            return $"Trip #{Id} | " +
                   $"Status: {Status} | " +
                   $"From: {Booking?.PickupLocation} → {Booking?.Destination} | " +
                   $"Duration: {GetTripDuration():hh\\:mm\\:ss} | " +
                   $"Price: {FinalPrice:F2} NOK | " +
                   $"Rating: {CustomerRating}/5";
        }
    }
}