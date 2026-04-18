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
    public class AdminDriverApp : ApplicationBase
    {
        private readonly DriverService _driverService;
        private readonly FatigueMonitoringService _fatigueMonitoringService;
        private readonly VehicleService _vehicleService;

        public AdminDriverApp(
            UserService userService,
            DriverService driverService,
            FatigueMonitoringService fatigueMonitoringService,
            VehicleService vehicleService)
            : base(userService)

        {
            _driverService = driverService;
            _fatigueMonitoringService = fatigueMonitoringService;
            _vehicleService = vehicleService;
        }

        public void DriverAdminMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("""
                1. Get driver by id (Ex. D001)
                2. Blacklist driver
                3. Add new driver
                4. Check if driver is fatigue

                5. Deactivate drivers account
                6. Activate drivers account

                q. Back to main window
                """);
                Console.WriteLine();

                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {

                    case "1":
                        {
                            var driver = GetDriverById();
                            var driverInfo = driver.GetUserInfo();
                            Console.WriteLine(driverInfo);
                            break;
                        }

                    case "2":
                        {
                            var driver = GetDriverById();

                            bool changed = _driverService.BlackListDriver(driver.Id);

                            Console.WriteLine(changed
                                ? "Driver was successfully blacklisted."
                                : "Driver was allready blacklisted.");

                            break;
                        }

                    case "3":
                        {
                            RegisterDriver();
                            break;
                        }


                    case "4":
                        {

                            var id = Parser.IdDriver("DriverId: ");
                            var fatigueDrivers = _fatigueMonitoringService.GetFatiguedDrivers();
                            Driver? driver = fatigueDrivers.FirstOrDefault(d => d.Id == id);

                            if (driver == null)
                            {
                                Console.WriteLine("Could not fint fatigue driver with this ID.");
                                break;
                            }

                            Console.WriteLine($"Driver with name {driver.Name} needs to rest");
                            break;

                        }



                    case "5":
                        {
                            var driver = GetDriverById();

                            bool changed = _driverService.DeactivateDriverAccount(driver.Id);

                            Console.WriteLine(changed
                                ? "Account was successfully deactivated."
                                : "Driver's account was already deactivated.");

                            break;
                        }


                    case "6":
                        {
                            var driver = GetDriverById();

                            bool changed = _driverService.ActivateDriverAccount(driver.Id);

                            Console.WriteLine(changed
                                ? "Account was successfully activated."
                                : "Driver's account was already active.");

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


        public void RegisterDriver()
        {
            try
            {
                string name = Parser.ReadNonEmptyString("Name: ");
                string phone = Parser.ReadNonEmptyString("Phone: ");
                string email = Parser.ReadNonEmptyString("E-mail: ");
                var gender = ReturnGender();

                _userService.AddDriver(name, phone, email, gender);

                Console.WriteLine("Driver registered.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }


        public static Gender ReturnGender()
        {
            while (true)
            {
                Console.WriteLine("""
                1. Male
                2. Female
                3. Other
                """);

                var input = Parser.Int("Choice: ");

                if (input == 1)
                    return Gender.Male;

                if (input == 2)
                    return Gender.Female;

                if (input == 3)
                    return Gender.Other;

                else
                {
                    Console.WriteLine("Gender can not be empty");
                }
            }
        }

    }
}
