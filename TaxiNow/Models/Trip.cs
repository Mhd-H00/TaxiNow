using System;
using System.Collections.Generic;
using System.Linq;
using TaxiNow.Enums;

namespace TaxiNow.Models
{
    public class Trip
    {
        private int _customerRating;

        // Properties
        public int Id { get; set; }
        public Booking Booking { get; set; }
        public TripStatus Status { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal? FinalPrice { get; set; }
        
        // Validated property - CustomerRating (1-5)
        public int CustomerRating
        {
            get => _customerRating;
            set
            {
                if (value < 1 || value > 5)
                    throw new ArgumentException("Customer rating must be between 1 and 5.", nameof(value));
                _customerRating = value;
            }
        }

        public string CustomerFeedback { get; set; }
        public bool EmergencyActivated { get; set; }
        public List<string> RouteLog { get; set; }
        public double SimulatedSpeed { get; set; }
        public bool SpeedWarningTriggered { get; set; }
        public double ActualDistanceKm { get; set; }

        // Constructor
        public Trip()
        {
            Status = TripStatus.NotStarted;
            RouteLog = new List<string>();
            EmergencyActivated = false;
            SpeedWarningTriggered = false;
        }

        // Start trip
        public void StartTrip()
        {
            if (Status == TripStatus.InProgress)
                throw new InvalidOperationException("Trip has already started.");

            if (Status == TripStatus.Completed)
                throw new InvalidOperationException("Cannot restart a completed trip.");

            Status = TripStatus.InProgress;
            StartTime = DateTime.UtcNow;
        }

        // End trip
        public void EndTrip(double finalPrice)
        {
            if (Status != TripStatus.InProgress)
                throw new InvalidOperationException("Trip must be in progress to end it.");

            if (finalPrice < 0)
                throw new ArgumentException("Final price cannot be negative.", nameof(finalPrice));

            Status = TripStatus.Completed;
            EndTime = DateTime.UtcNow;
            FinalPrice = (decimal)finalPrice;
        }

        // Get trip duration
        public TimeSpan GetTripDuration()
        {
            if (StartTime == null)
                return TimeSpan.Zero;

            if (EndTime == null)
            {
                // Trip is ongoing
                return DateTime.UtcNow - StartTime.Value;
            }

            return E