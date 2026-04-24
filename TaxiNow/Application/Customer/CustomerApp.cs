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
            var lang = LanguageService.Current;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n╔══════════════════════════════════════╗");
                Console.WriteLine($"║  {lang.GetText("customer_menu"),-36}║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║  1. {lang.GetText("search_book"),-33}║");
                Console.WriteLine($"║  q. {lang.GetText("back"),-33}║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write($"\n{lang.GetText("choice")} ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": _customerSearchApp.SearchMenu(); break;
                    case "q": return;
                    default:
                        Console.WriteLine(lang.GetText("invalid_choice"));
                        break;
                }
            }
        }
        
    }
}
