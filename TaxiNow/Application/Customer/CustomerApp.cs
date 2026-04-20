using System;
using System.Linq;
using System.Net.WebSockets;
using TaxiNow.Application.Shared;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application
{
    public class CustomerApp : ApplicationBase
    {
        private readonly LanguageService _languageService;
        private readonly SearchAndBookingApp _customerSearchApp;
        private readonly DriverService _driverService;
        private readonly VehicleService _vehicleService;

        public CustomerApp(
            LanguageService languageService,
            SearchAndBookingApp customerSearchApp,
            UserService userService,
            DriverService driverService,
            VehicleService vehicleService)
            : base(userService)

        {
            _languageService = languageService;
            _customerSearchApp = customerSearchApp;
            _driverService = driverService;
            _vehicleService = vehicleService;
        }

        public void CustomerMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("""
                1. Search after and book available driver
                q. Back to main window
                """);
                Console.WriteLine();

                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {

                    case "1":
                        {
                            _customerSearchApp.SearchMenu();
                            break;
                        }

                    case "2":
                        {

                            break;
                        }

                    case "3":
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
