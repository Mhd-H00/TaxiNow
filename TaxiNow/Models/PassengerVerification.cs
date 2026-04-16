using System;
using System.Text.Json;
using System.IO;
using TaxiNow.Enums;

namespace TaxiNow.Models
{
    public enum VerificationResult
    {
        Pending,
        Approved,
        Failed,
        MaxAttemptsReached
    }

    public class PassengerVerification
    {
        private int _attemptCount;
        private const int MaxAttempts = 3;

        public int Id { get; set; }
        public BookingId BookingId { get; set; }
        public CustomerId CustomerId { get; set; }
        public string VehicleLicensePlate { get; private set; }
        public TaxiType TaxiType { get; set; }
        public VerificationResult Result { get; private set; }
            = VerificationResult.Pending;
        public DateTime VerifiedAt { get; private set; }
        public int AttemptsUsed { get; private set; }
        public bool IsRosaTaxiNow => TaxiType == TaxiType.RosaTaxiNow;

        public PassengerVerification(int id, BookingId bookingId,
            CustomerId customerId, string licensePlate, TaxiType taxiType)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                throw new ArgumentException(
                    "License plate cannot be empty.", nameof(licensePlate));

            Id = id;
            BookingId = bookingId;
            CustomerId = customerId;
            VehicleLicensePlate = licensePlate.ToUpper().Trim();
            TaxiType = taxiType;
        }

        public string GetLastFourDigits()
        {
            string plate = VehicleLicensePlate.Replace(" ", "");
            return plate.Length >= 4
                ? plate[^4..]
                : plate;
        }

        public bool Verify(string input)
        {
            if (Result == VerificationResult.MaxAttemptsReached)
                return false;

            _attemptCount++;
            AttemptsUsed = _attemptCount;

            if (string.IsNullOrWhiteSpace(input))
            {
                HandleFailedAttempt("Input cannot be empty.");
                return false;
            }

            string cleanInput = input.Trim().ToUpper();
            string lastFour = GetLastFourDigits();

            if (cleanInput == lastFour)
            {
                Result = VerificationResult.Approved;
                VerifiedAt = DateTime.UtcNow;
                return true;
            }

            HandleFailedAttempt($"Incorrect. {MaxAttempts - _attemptCount} attempts left.");
            return false;
        }

        private void HandleFailedAttempt(string message)
        {
            Console.WriteLine($"\n❌ {message}");

            if (_attemptCount >= MaxAttempts)
            {
                Result = VerificationResult.MaxAttemptsReached;
                Console.WriteLine("🚫 Maximum attempts reached!");
            }
            else
            {
                Result = VerificationResult.Failed;
            }
        }

        public bool HasAttemptsLeft()
            => _attemptCount < MaxAttempts &&
               Result != VerificationResult.MaxAttemptsReached;
    }
}