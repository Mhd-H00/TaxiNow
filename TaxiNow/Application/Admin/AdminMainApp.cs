using System;
using System.Linq;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.Services;
using TaxiNow.Application.Shared;

namespace TaxiNow.Application
{
    public class AdminMainApp
    {
        private readonly AdminDriverApp _adminDriverApp;
        private readonly AdminCustomerApp _adminCustomerApp;
        private readonly EmergencyService _emergencyService;
        private readonly RPARefundService _rpaRefundService;

        public AdminMainApp(
            AdminDriverApp adminDriverApp,
            AdminCustomerApp adminCustomerApp,
            EmergencyService emergencyService,
            RPARefundService rpaRefundService)
        {
            _adminDriverApp = adminDriverApp;
            _adminCustomerApp = adminCustomerApp;
            _emergencyService = emergencyService;
            _rpaRefundService = rpaRefundService;
        }

        public void AdminMainMenu()
        {
            var lang = LanguageService.Current;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n╔══════════════════════════════════════╗");
                Console.WriteLine($"║         {lang.GetText("admin_menu"),-29}║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║  1. {lang.GetText("manage_customers"),-33}║");
                Console.WriteLine($"║  2. {lang.GetText("manage_drivers"),-33}║");
                Console.WriteLine($"║  3. {lang.GetText("manage_refunds"),-33}║");
                Console.WriteLine($"║  4. {lang.GetText("emergency_alerts"),-33}║");
                Console.WriteLine($"║  q. {lang.GetText("back"),-33}║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write($"\n{lang.GetText("choice")} ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        _adminCustomerApp.CustomerAdminMenu();
                        break;
                    case "2":
                        _adminDriverApp.DriverAdminMenu();
                        break;
                    case "3":
                        ManageRefunds();
                        break;
                    case "4":
                        ViewEmergencyAlerts();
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

        private void ManageRefunds()
        {
            var lang = LanguageService.Current;
            Console.Clear();
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine($"║  {lang.GetText("manage_refunds"),-36}║");
            Console.WriteLine("╠══════════════════════════════════════╣");

            var all = _rpaRefundService.GetAllRequests();
            var escalated = _rpaRefundService.GetEscalatedRequests();

            Console.WriteLine($"║  Totale refusjoner: {all.Count,-18}║");
            Console.WriteLine($"║  Eskalert til admin: {escalated.Count,-17}║");
            Console.WriteLine("╚══════════════════════════════════════╝");

            if (escalated.Any())
            {
                Console.WriteLine("\n⚠️  Eskalerte refusjoner:");
                foreach (var r in escalated)
                    r.ShowDetails();
            }
            else
            {
                Console.WriteLine("\n✅ Ingen eskalerte refusjoner.");
            }

            Console.WriteLine("\nTrykk en tast for å fortsette...");
            Console.ReadKey();
        }

        private void ViewEmergencyAlerts()
        {
            Console.Clear();
            _emergencyService.ShowAllAlerts();
            _emergencyService.ShowEmergencyStatistics();
            Console.WriteLine("\nTrykk en tast for å fortsette...");
            Console.ReadKey();
        }
    } // Closes AdminMainApp
} // Closes TaxiNow.Application