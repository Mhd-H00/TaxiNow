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