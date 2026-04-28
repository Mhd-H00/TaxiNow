using System;
using TaxiNow.Enums;
using TaxiNow.Interfaces;

namespace TaxiNow.Models
{
    public class Booking : IBookable
    {
        private string _pickupLocation = string.Empty;
        private string _destination = string.Empty;
        private int _numberOfPassengers;
        private double _estimatedPrice;
        private double _actualPrice;

        public BookingId Id { get; init; }
        public CustomerId CustomerId { get; set; }
        public DriverId? AssignedDriverId { get; set; }
        public TaxiType TaxiType { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Requested;

        public string PickupLocation
        {
            get => _pickupLocation;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(PickupLocation),
                        "Pickup location cannot be null.");
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Pickup location cannot be empty.", nameof(PickupLocation));
                _pickupLocation = value;
            }
        }

        public string Destination
        {
            get => _destination;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(Destination),
                        "Destination cannot be null.");
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Destination cannot be empty.", nameof(Destination));
                _destination = value;
            }
        }

        public double EstimatedPrice
        {
            get => _estimatedPrice;
            set
            {
                if (value < 0)
                    throw new ArgumentException(
                        "Estimated price cannot be negative.", nameof(EstimatedPrice));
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
                        "Actual price cannot be negative.", nameof(ActualPrice));
                _actualPrice = value;
            }
        }

        public int NumberOfPassengers
        {
            get => _numberOfPassengers;
            set
            {
                if (value < 1)
                    throw new ArgumentOutOfRangeException(
                        "Number of passengers must be at least 1.",
                        nameof(NumberOfPassengers));
                _numberOfPassengers = value;
            }
        }

        public DateTime BookedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public DateTime? ScheduledTime { get; set; }
        public bool IsPreScheduled { get; set; } = false;
        public int EstimatedWaitMinutes { get; set; }
        public TripStatus TripStatus { get; set; } = TripStatus.NotStarted;
        public string? AssignedVehicleLicensePlate { get; set; }
        public string? AssignedDriverName { get; set; }

        public Booking(BookingId id, CustomerId customerId,
            DriverId? assignedDriverId,
            string pickupLocation, string destination,
            TaxiType taxiType, int numberOfPassengers = 1)
        {
            Id = id;
            CustomerId = customerId;
            AssignedDriverId = assignedDriverId;
            PickupLocation = pickupLocation;
            Destination = destination;
            TaxiType = taxiType;
            NumberOfPassengers = numberOfPassengers;
            BookedAt = DateTime.UtcNow;
        }

        public bool Cancel()
        {
            if (Status == BookingStatus.InProgress ||
                Status == BookingStatus.Completed)
                return false;

            Status = BookingStatus.Cancelled;
            return true;
        }

        public string GetBookingSummary()
        {
            return $"Booking #{Id} | " +
                   $"Type: {TaxiType} | " +
                   $"From: {PickupLocation} → {Destination} | " +
                   $"Passengers: {NumberOfPassengers} | " +
                   $"Est. Price: {EstimatedPrice:F2} NOK | " +
                   $"Status: {Status}";
        }

        public string GetReceipt()
        {
            return "╔══════════════════════════════════╗\n" +
                   "║         TAXINOW RECEIPT          ║\n" +
                   "╠══════════════════════════════════╣\n" +
                   $"║ Booking:  #{Id,-22}║\n" +
                   $"║ From:     {PickupLocation,-23}║\n" +
                   $"║ To:       {Destination,-23}║\n" +
                   $"║ Pass.:    {NumberOfPassengers,-23}║\n" +
                   $"║ Est.:     {EstimatedPrice:F2} NOK           ║\n" +
                   $"║ Final:    {ActualPrice:F2} NOK           ║\n" +
                   $"║ Date:     {BookedAt:dd.MM.yyyy HH:mm}          ║\n" +
                   $"║ Status:   {Status,-23}║\n" +
                   "╚══════════════════════════════════╝";
        }
    }

    public record struct BookingId(string Value)
    {
        public override string ToString() => Value;

        public static bool TryParse(string input, out BookingId id)
        {
            id = default;

            if (string.IsNullOrEmpty(input))
                return false;

            input = input.ToUpper().Trim();

            if (input.Length == 4 &&
                input.StartsWith("B") &&
                int.TryParse(input[1..], out _))
            {
                id = new BookingId(input);
                return true;
            }
            return false;
        }
    }
}