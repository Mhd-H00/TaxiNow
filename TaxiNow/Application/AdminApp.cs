using System;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.

namespace TaxiNow.Application
{
    public class AdminApp
    {
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<Driver> _driverRepository;
        private readonly IRepository<Ride> _rideRepository;


        public TaxiService(
            IRepository<Customer> customerRepository,
            IRepository<Driver> driverRepository,
            IRepository<Ride> rideRepository)

        {
            _customerRepository = customerRepository;
            _driverRepository = driverRepository;
            _rideRepository = rideRepository;
        }



        public void AdminMainMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("""
                1. Customer administration
                2. Driver administration
                3. Refund
                4. Super administrator
                q. Back to main window
                """);
                Console.WriteLine();

                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {


                    case "1":
                        {
                            CustomerAdminMenu();
                            break;
                        }

                    case "2":
                        {
                            ShowDriverInfoById();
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



        // This method returns a customer by id
        public Customer GetCustomerById()
        {
            while (true)
            {
                var customerId = Parser.IdUser("Enter customer id: ");

                if (_customerRepository.GetById(customerId, out Customer customer))
                {
                    Console.WriteLine($"Customer {customer.Id} exists");
                    return customer;
                }

                Console.WriteLine("No customer with this id");
            }
        }

        public void ShowCustomerInfoById()
        {
            var customer = GetCustomerById();
            customer.GetUserInfo();

        }


        public void DriverAdminMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("""
                1. Get driver by id
                2. Blacklist driver
                3. Add new driver
                q. Back to main window
                """);
                Console.WriteLine();

                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {

                    case "1":
                        {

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


        // This method returns a driver by id
        public Driver GetDriverById()
        {
            while (true)
            {
                var driverId = Parser.IdUser("Enter driver id: ");

                if (_driverRepository.GetById(driverId, out Driver driver))
                {
                    Console.WriteLine($"Driver {driver.Id} exists");
                    return driver;
                }

                Console.WriteLine("No driver with this id");
            }
        }

        public void ShowDriverInfoById()
        {
            var driver = GetDriverById();
            driver.GetUserInfo();

        }





    }



}