using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Application.Shared;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application
{
    public class AdminDriverApp : ApplicationBase
    {
        private readonly IRepository<Driver> _driverRepository;

        public AdminDriverApp(
            IRepository<Driver> driverRepository,
            TaxiService taxiService)
            : base(taxiService)

        {
            _driverRepository = driverRepository;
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
    }
}
