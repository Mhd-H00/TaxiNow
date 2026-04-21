using System;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application.Shared
{
    public class ApplicationBase
    {
        public UserService _userService;

        public ApplicationBase(UserService userService)
        {
            _userService = userService;
        }

        public Customer GetCustomerById()
        {
            while (true)
            {
                var customerId = Parser.IdCustomer("Enter customer id: ");

                if (_userService.GetCustomerById(customerId, out Customer? customer)
                    && customer is not null)
                {
                    Console.WriteLine($"Customer {customer.Id} exists");
                    return customer;
                }

                Console.WriteLine("No customer with this id");
            }
        }

        public Driver GetDriverById()
        {
            while (true)
            {
                var driverId = Parser.IdDriver("Enter driver id: ");

                if (_userService.GetDriverById(driverId, out Driver? driver)
                    && driver is not null)
                {
                    Console.WriteLine($"Driver {driver.Id} exists");
                    return driver;
                }

                Console.WriteLine("No driver with this id");
            }
        }

        public Admin GetAdminById()
        {
            while (true)
            {
                var adminId = Parser.IdAdmin("Enter admin id: ");

                if (_userService.GetAdminById(adminId, out Admin? admin)
                    && admin is not null)
                {
                    Console.WriteLine($"Admin {admin.Id} exists");
                    return admin;
                }

                Console.WriteLine("No admin with this id");
            }
        }
    }
}