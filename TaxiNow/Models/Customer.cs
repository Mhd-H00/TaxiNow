using TaxiNow.Enums;

namespace TaxiNow.Models
{

    public class Customer : User
    {
        
        public string LoyalityTier { get; set; }
        public int TotalRides { get; set; }

        public Customer(int id, string name, string phoneNumber, string email)
            : base(id, name, phoneNumber, email)
        {
            LoyalityTier = "Standatd";
            TotalRides = 0;
        }

        public override string GetUserInfo()
        {
            
            return $"Customer: {Name}, Loyalty: {LoyalityTier},  Total Rides: {TotalRides}";
        }
    }
    
}

﻿
using System;
using System.Collections.Generic;
using System.Threading;
using TaxiNow.Enums;
using TaxiNow.Interfaces;

namespace TaxiNow.Models
{
    public class Customer : User/*, IAllergyAware*/
    {
        // StrongId
        public CustomerId Id { get; }
        private static int _counter;

        public int LoyaltyPoints { get; private set; }
        public TaxiType PreferredTaxiType { get; set; } = TaxiType.Standard; 
        //public AllergyProfile AllergyProfile { get; set; }
        public bool IsBlackListed { get; private set; }

        // Lists
        public List<Booking> BookingHistory { get; set; } = new List<Booking>();
        private List<AllergyType> _allergies = new List<AllergyType>();
        private List<string> FavouriteLocations = new List<string>();
        private List<DriverId> FavouriteDriverIds = new List<DriverId>();


        public Customer(string name, string phoneNumber, string email)
            : base(name, phoneNumber, email)
        {
            var idValue = $"C{Interlocked.Increment(ref _counter):D3}";
            Id = new CustomerId(idValue);
            Role = UserRole.Customer;
            //AllergyProfile = new AllergyProfile(id, Id);
        }

        public bool CanBookTrip()
        {
            if (IsBlackListed == false)
            {
                return true;
            }
            return false;
        }


        // Adds loyalty points. (10 points + earned points)
        public void AddLoyaltyPoints()
        {
            LoyaltyPoints += 10;
        }

        public override string GetUserInfo() =>
            $"Customer: {Name} | Phone: {PhoneNumber} | Preferred: {PreferredTaxiType}";


        public virtual string GetWelcomeMessage()
        {
            return $"Welcome, {Name}!";
        }


        public List<AllergyType> GetAllergies() => _allergies;


        public void AddAllergy(AllergyType allergy)
        {
            if (!_allergies.Contains(allergy))
            {
                _allergies.Add(allergy);
                //AllergyProfile.AddAllergy(allergy);
            }
        }


        public bool HasAllergy(AllergyType allergy) => _allergies.Contains(allergy);
    }



    public record struct CustomerId(string Value)
    {
        // Returns the CustomerID as a string
        public override string ToString() => Value;

        // Checks that input satisfies CustomerId requirements and parses the string input into a CustomerId
        public static bool TryParse(string input, out CustomerId id)
        {
            id = default;

            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

            input = input.ToUpper().Trim();

            if (input.Length == 4 &&
                input.StartsWith("C") &&
                int.TryParse(input[1..], out _))
            {
                id = new CustomerId(input);
                return true;
            }
            return false;

        }
    }
}
