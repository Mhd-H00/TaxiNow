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

