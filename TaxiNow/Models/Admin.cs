using System;
using System.Collections.Generic;
using TaxiNow.Enums;

namespace TaxiNow.Models
{
    public class Admin : User
    {
        public AdminId Id { get; init; }

        public bool CanApproveRefunds { get; private set; }
        public bool CanManageDrivers { get; private set; } = true;
        public bool CanManageCustomers { get; private set; } = true;

        public Admin(AdminId id, string name, string phoneNumber, string email)
            : base(name, phoneNumber, email, UserRole.Admin)
        {
            Id = id;
        }

        public void GiveAllRights()
        {
            CanApproveRefunds = true;
            CanManageDrivers = true;
            CanManageCustomers = true;
        }

        public void GiveOnlyCustomerRights()
        {
            CanApproveRefunds = false;
            CanManageDrivers = false;
            CanManageCustomers = true;
        }

        public void GiveOnlyDriversRights()
        {
            CanApproveRefunds = false;
            CanManageDrivers = true;
            CanManageCustomers = false;
        }

        public void GiveOnlyRefundRights()
        {
            CanApproveRefunds = true;
            CanManageDrivers = false;
            CanManageCustomers = false;
        }

        public override string GetUserInfo() =>
            $"Name: {Name} | Phone: {PhoneNumber}";

        public override string GetWelcomeMessage()
        {
            return $"Welcome, {Name}!";
        }
    }

    public record struct AdminId(string Value)
    {
        public override string ToString() => Value;

        public static bool TryParse(string input, out AdminId id)
        {
            id = default;

            if (string.IsNullOrEmpty(input))
                return false;

            input = input.ToUpper().Trim();

            if (input.Length == 4 &&
                input.StartsWith("A") &&
                int.TryParse(input[1..], out _))
            {
                id = new AdminId(input);
                return true;
            }
            return false;
        }
    }
}