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
        private readonly RPARefundService _rpaRefundService;

        public CustomerApp(
            LanguageService languageService,
            SearchAndBookingApp customerSearchApp,
            UserService userService,
            DriverService driverService,
            VehicleService vehicleService,
            RPARefundService rpaRefundService)
            : base(userService)
        {
            _languageService = languageService;
            _customerSearchApp = customerSearchApp;
            _driverService = driverService;
            _vehicleService = vehicleService;
            _rpaRefundService = rpaRefundService;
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
                Console.WriteLine($"║  2. {lang.GetText("submit_refund"),-33}║");
                Console.WriteLine($"║  q. {lang.GetText("back"),-33}║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write($"\n{lang.GetText("choice")} ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        _customerSearchApp.SearchMenu();
                        break;
                    case "2":
                        SubmitRefund();
                        Console.ReadKey();
                        break;
                    case "q":
                        return;
                    default:
                        Console.WriteLine(lang.GetText("invalid_choice"));
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void SubmitRefund()
        {
            var lang = LanguageService.Current;
            Console.Clear();
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine($"║  {lang.GetText("submit_refund"),-36}║");
            Console.WriteLine("╚══════════════════════════════════════╝");

            var customer = GetCustomerById();

            Console.Write($"\n{lang.GetText("booking_id_prompt")} ");
            string bookingInput = Console.ReadLine() ?? "";
            BookingId.TryParse(bookingInput, out var bookingId);

            Console.Write($"{lang.GetText("estimated_price")} ");
            double estimated = double.TryParse(
                Console.ReadLine(), out double e) ? e : 0;

            Console.Write($"{lang.GetText("actual_price")} ");
            double actual = double.TryParse(
                Console.ReadLine(), out double a) ? a : 0;

            var request = _rpaRefundService.CreateRefundRequest(
                customer.Id, bookingId, estimated, actual,
                "evidence/receipt.jpg");

            _rpaRefundService.ProcessRefund(request);
            Console.WriteLine(lang.GetText("submit_refund_success"));
        }
    } // Closes CustomerApp class
} // Closes TaxiNow.Application namespace