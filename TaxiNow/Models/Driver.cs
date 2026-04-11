using TaxiNow.Enums;
﻿// Models/Driver.cs
using System;
using System.Collections.Generic;
using System.Threading;
using TaxiNow.Enums;

namespace TaxiNow.Models
{
    public class Driver : User
    {
        public string LicenseNumber { get; set; }
        public double Rating { get; set; }
        public bool IsAvailable { get; set; }

        public Driver(int id, string name, string phoneNumber, string email, string licenseNumber)
            : base(id, name, phoneNumber, email)
        {
            LicenseNumber = licenseNumber;
            Rating = 5.0;
            IsAvailable = true;
        }

        public override string GetUserInfo()
        {
            return $"Driver: {Name}, License: {LicenseNumber}, Rating: {Rating:F1}, Available: {IsAvailable}";
        }
    }
}
        // Identity
        public Gender Gender { get; set; }
        public DriverId Id { get; }
        private static int _counter;

        // Time tracking
        public DateTime StartOfWorkDay { get; private set; }
        public DateTime EndOfWorkDay { get; private set; }


        // Boolean properties
        public bool IsOnDuty { get; set; } 
        public bool IsAvailable { get; set; } 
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
        //public List<AlcoholTest> AlcoholTestHistory { get; set; } = new List<AlcoholTest>();
        //public List<PhotoVerification> PhotoVerificationHistory { get; set; } = new List<PhotoVerification>();

        public Driver(string name, string phoneNumber, string email, Gender gender)
            : base(name, phoneNumber, email)
        {
            var idValue = $"D{Interlocked.Increment(ref _counter):D3}";
            Id = new DriverId(idValue);
            Role = UserRole.Driver;
            Gender = gender;
            Rating = 5.0;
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
            var dateTimeNow = DateTime.Now;
            TimeSpan dif = dateTimeNow - StartOfWorkDay;
            var difHours = dif.TotalHours;

            if (difHours >= 13)
            {
                return false;
            }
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

