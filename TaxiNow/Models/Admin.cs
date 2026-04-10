
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Threading;

namespace TaxiNow.Models
{
    public class Admin: User
    {
        // StrongId
        private static int _counter;
        public AdminId Id { get; }


        // Standard admin can not approve refunds. Please see method GiveAllRights
        public bool CanApproveRefunds { get; private set; }
        public bool CanManageDrivers { get; private set; } = true;
        public bool CanManageCustomers { get; private set; } = true;

        public Admin(string name, string phoneNumber, string email)
        : base(name, phoneNumber, email)
        {
            var idValue = $"A{Interlocked.Increment(ref _counter):D3}";
            Id = new AdminId(idValue);
        }


        // Methods defining what an adminstrator can do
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


        public virtual string GetWelcomeMessage()
        {
            return $"Welcome, {Name}!";
        }
    }



    public record struct AdminId(string Value)
    {
        // Returns the AdminID as a string
        public override string ToString() => Value;

        // Checks that input satisfies AdminId requirements and parses the string input into a AdminId
        public static bool TryParse(string input, out AdminId id)
        {
            id = default;

            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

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
