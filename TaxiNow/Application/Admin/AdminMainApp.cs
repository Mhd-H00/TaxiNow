using System;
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

        public AdminMainApp(
            AdminDriverApp adminDriverApp,
            AdminCustomerApp adminCustomerApp)
        {
            _adminDriverApp = adminDriverApp;
            _adminCustomerApp = adminCustomerApp;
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
                Console.WriteLine($"║  q. {lang.GetText("back"),-33}║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write($"\n{lang.GetText("choice")} ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": _adminCustomerApp.CustomerAdminMenu(); break;
                    case "2": _adminDriverApp.DriverAdminMenu(); break;
                    case "q": return;
                    default:
                        Console.WriteLine(lang.GetText("invalid_choice"));
                        break;
                }
            }
        }







    }



}