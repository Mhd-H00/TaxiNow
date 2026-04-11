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
        private readonly CustomerService _customerService; 

        public AdminCustomerApp(
            IRepository<Customer> customerRepository,
            UserService userService,
            CustomerService customerService)
            : base(userService)

        {
            _customerRepository = customerRepository;
            _customerService = customerService;
        }
        public void CustomerAdminMenu()
        {

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("""
                1. Get customer by id (Ex. C001)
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
                            var customer = GetCustomerById();
                            var customerInfo =  customer.GetUserInfo();
                            Console.WriteLine(customerInfo);
                            break;
                        }

                    case "2":
                        {

                            break;
                        }

                    case "3":
                        {
                            var customerId = Parser.IdCustomer("CustomerId: "); 
                            _customerService.BlackListCustomer(customerId);
                            Console.WriteLine("Customer was succesfully blacklisted");
                            break;
                        }

                    case "4":
                        {
                            RegisterCustomer();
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

        public void RegisterCustomer()
        {
            try
            {
                string name = Parser.ReadNonEmptyString("Name: ");
                string phone = Parser.ReadNonEmptyString("Phone: ");
                string email = Parser.ReadNonEmptyString("E-mail: ");

                _userService.AddCustomer(name, phone, email);

                Console.WriteLine("Customer registered.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        
    }
}
