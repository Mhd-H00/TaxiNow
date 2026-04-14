using System;
using System.Linq;
using System.Threading;
using TaxiNow.Enums;
using TaxiNow.Models;

namespace TaxiNow.Models
{
    public abstract class User
    {
        private string _name = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _email = string.Empty;
        private Language _preferredLanguage;
        private UserRole _role;


        public string Name
        {
            get => _name;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(Name),
                        "Name cannot be null.");
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Name cannot be empty or whitespace.", nameof(Name));
                _name = value;
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(PhoneNumber),
                        "Phone number cannot be null.");
                if (value.Length < 8)
                    throw new ArgumentException(
                        "Phone number must be at least 8 digits.", nameof(PhoneNumber));
                if (!value.All(char.IsDigit))
                    throw new ArgumentException(
                        "Phone number can only contain digits.", nameof(PhoneNumber));
                _phoneNumber = value;
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(Email),
                        "Email cannot be null.");
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Email cannot be empty.", nameof(Email));
                if (!value.Contains("@"))
                    throw new ArgumentException(
                        "Email must contain @.", nameof(Email));
                if (value.StartsWith("@") || value.EndsWith("@"))
                    throw new ArgumentException(
                        "Email format is invalid.", nameof(Email));
                _email = value;
            }
        }

        public Language PreferredLanguage
        {
            get => _preferredLanguage;
            set => _preferredLanguage = value;
        }

        public UserRole Role
        {
            get => _role;
            set => _role = value;
        }

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        protected User(string name, string phoneNumber, string email, UserRole role)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            Role = role;
            RegisteredAt = DateTime.UtcNow;
        }

        public abstract string GetUserInfo();

        public virtual string GetWelcomeMessage()
        {
            return $"Welcome, {Name}!";
        }

        public override string ToString()
        {
            return $"[{Role}] {Name} | " +
                   $"Phone: {PhoneNumber} | " +
                   $"Email: {Email} | " +
                   $"Registered: {RegisteredAt:dd.MM.yyyy}";
        }
    }
}



