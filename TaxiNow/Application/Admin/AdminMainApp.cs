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
                            _adminCustomerApp.CustomerAdminMenu();
                            break;
                        }

                    case "2":
                        {
                            _adminDriverApp.DriverAdminMenu();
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