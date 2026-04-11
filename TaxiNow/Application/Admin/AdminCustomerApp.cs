using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Application.Shared;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application
{
    public class AdminCustomerApp : ApplicationBase
    {
        private readonly IRepository<Customer> _customerRepository;

        public AdminCustomerApp(
            IRepository<Customer> customerRepository,
            TaxiService taxiService)
            : base(taxiService)

        {
            _customerRepository = customerRepository;
        }
        public void CustomerAdminMenu()
        {

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("""
                1. Get customer by id
                2. Check customer loyality points
                3. Blacklist customer
                4. Add new customer
                q. Back to main window
                """);
                Console.WriteLine();

                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {

                    case "1":
                        {
                            GetCustomerById();
                            break;
                        }

                    case "2":
                        {

                            break;
                        }


                    case "q":
                        {
                            return;
                        }

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
}
