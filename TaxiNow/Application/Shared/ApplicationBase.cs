using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application.Shared
{
    public class ApplicationBase
    {
        private readonly TaxiService _taxiService;

        public ApplicationBase(TaxiService taxiService)
        {
            _taxiService = taxiService;
        }


        // This method returns a customer by id
        public Customer GetCustomerById()
        {
            while (true)
            {
                var customerId = Parser.IdCustomer("Enter customer id: ");

                if (_taxiService.GetCustomerById(customerId, out Customer customer))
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

                if (_taxiService.GetDriverById(driverId, out Driver driver))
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

                if (_taxiService.GetAdminById(adminId, out Admin admin))
                {
                    Console.WriteLine($"Admin {admin.Id} exists");
                    return admin;
                }

                Console.WriteLine("No admin with this id");
            }
        }


    }
}
