// Models/Driver.cs
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading;
using TaxiNow.Enums;

namespace TaxiNow.Models
{
    public class Driver : User
    {
        // Identity
        
        public bool IsActiveAccount { get; set; }
        public Gender Gender { get; set; }
        public DriverId Id { get; init; }


        // Time tracking
        public DateTime StartOfWorkDay { get; set; }
        public DateTime EndOfWorkDay { get; set; }


        // Boolean properties
        public bool IsOnDuty { get; set; } = true;
        public bool IsAvailable { get; set; } = true;
        public bool IsPinkTaxiDriver { get; set; } 
        public bool IsBlackListed { get; set; }


        // Rating
        private double _rating;
        public double Rating
        {
            get => _rating;
            set
            {
                if (value < 0 || value > 5)
                    throw new ArgumentException("Rating must be between 0 and 5.");
                _rating = value;
            }
        }

        //public Vehicle AssignedVehicle { get; private set; }
        public int TotalTripsCompleted { get; set; } = 0;
        public double TodayEarnings { get; set; } = 0;


        


        // Lists
        public List<AlcoholTest> AlcoholTestHistory { get; set; } = new List<AlcoholTest>();
        public List<PhotoVerification> PhotoVerificationHistory { get; set; } = new List<PhotoVerification>();

        public Driver(DriverId id, string name, string phoneNumber, string email, Gender gender)
            : base(name, phoneNumber, email, UserRole.Driver)
        {
            Id = id;
            Role = UserRole.Driver;
            Gender = gender;
            Rating = 5.0;

            if (Gender == Gender.Female)
            {
                IsPinkTaxiDriver = true;
            }
            else
            {
                IsPinkTaxiDriver = false;
            }
        }

        

        public override string GetUserInfo() =>
            $"Driver: {Name} | Rating: {Rating:F1} | On Duty: {IsOnDuty} | Pink Taxi: {IsPinkTaxiDriver}";


        // Workday methods
        public void StartWorkDay()
        {
            IsOnDuty = true;
            StartOfWorkDay = DateTime.Now;
        }

        public void EndWorkDay()
        {
            EndOfWorkDay = DateTime.Now;
            IsAvailable = false;
            IsOnDuty = false;

        }

        public bool IsWithinWorkingHours()
        {
            if (StartOfWorkDay == default)
                return true;

            var dateTimeNow = DateTime.Now;
            TimeSpan dif = dateTimeNow - StartOfWorkDay;
            var difHours = dif.TotalHours;

            if (difHours >= 13)
                return false;

            return true;
        }
        public bool IsFatigued()
        {
            var dateTimeNow = DateTime.Now;
            TimeSpan dif = dateTimeNow - StartOfWorkDay;
            var difHours = dif.TotalHours;

            if (difHours > 8)
            {
                return true;
            }
            return false;
        }


        public bool CanDrive() => IsOnDuty && IsAvailable && IsWithinWorkingHours();

        public void Blacklist()
        {
            IsBlackListed = true;
        }
    }





    public record struct DriverId(string Value)
    {
        // Returns the DriverID as a string
        public override string ToString() => Value;

        // Checks that input satisfies DriverId requirements and parses the string input into a DriverId
        public static bool TryParse(string input, out DriverId id)
        {
            id = default;

            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

            input = input.ToUpper().Trim();

            if (input.Length == 4 &&
                input.StartsWith("D") &&
                int.TryParse(input[1..], out _))
            {
                id = new DriverId(input);
                return true;
            }
            return false;

        }
    }
}

