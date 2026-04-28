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
        
        private readonly BlacklistService _blacklistService;

        public AdminMainApp(
            AdminDriverApp adminDriverApp,
            AdminCustomerApp adminCustomerApp,
            EmergencyService emergencyService,
            RPARefundService rpaRefundService,
            BlacklistService blacklistService)
        {
            _adminDriverApp = adminDriverApp;
            _adminCustomerApp = adminCustomerApp;
            _emergencyService = emergencyService;
            _rpaRefundService = rpaRefundService;
            _blacklistService = blacklistService;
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
                Console.WriteLine($"║  5. {lang.GetText("manage_blacklist"),-33}║");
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
                    case "5":
                        ManageBlacklist();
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

            Console.WriteLine($"║  {lang.GetText("total_refunds"),-20} {all.Count,-15}║");
            Console.WriteLine($"║  {lang.GetText("escalated_refunds"),-20} {escalated.Count,-15}║");
            Console.WriteLine("╚══════════════════════════════════════╝");

            if (escalated.Any())
            {
                Console.WriteLine($"\n⚠️  {lang.GetText("escalated_list")}");
                foreach (var r in escalated)
                    r.ShowDetails();
            }
            else
            {
                Console.WriteLine($"\n✅ {lang.GetText("no_escalated")}");
            }

            Console.WriteLine($"\n{lang.GetText("press_key")}");
            Console.ReadKey();
        }

        private void ViewEmergencyAlerts()
        {
            var lang = LanguageService.Current;
            Console.Clear();
            _emergencyService.ShowAllAlerts();
            _emergencyService.ShowEmergencyStatistics();
            Console.WriteLine($"\n{lang.GetText("press_key")}");
            Console.ReadKey();
        }

        private void ManageBlacklist()
        {
            var lang = LanguageService.Current;
            Console.Clear();
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine($"║  {lang.GetText("manage_blacklist"),-36}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  1. Se ventende saker                ║");
            Console.WriteLine("║  2. Se alle saker                    ║");
            Console.WriteLine($"║  q. {lang.GetText("back"),-33}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.Write($"\n{lang.GetText("choice")} ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    _blacklistService.ShowPendingRequests();
                    break;
                case "2":
                    _blacklistService.ShowAllRequests();
                    break;
            }

            Console.WriteLine($"\n{lang.GetText("press_key")}");
            Console.ReadKey();
        }
    }
    
} 