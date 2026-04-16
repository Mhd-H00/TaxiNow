using System;
using System.Collections.Generic;
using System.Text;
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

        public AdminDriverApp(
            UserService userService,
            DriverService driverService)
            : base(userService)

        {
            _driverService = driverService;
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
                4. Get only available female drivers
                5. Get only available drivers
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
                            var driverId = Parser.IdDriver("DriverId: ");
                            _driverService.BlackListDriver(driverId);
                            Console.WriteLine("Driver was succesfully blacklisted");
                            break;
                        }

                    case "3":
                        {
                            RegisterDriver();
                            break;
                        }


                    case "4":
                        {
                            var femaleDrivers = _driverService.GetAvailableRosaTaxiDrivers();
                            foreach (var female in femaleDrivers)
                            {
                                var userInfo = female.GetUserInfo();
                                Console.WriteLine(userInfo);
                            }
                            break;
                        }


                    case "5":
                        {
                            var availableDrivers = _driverService.GetAvailableDrivers();
                            foreach (var d in availableDrivers)
                            {
                                var userInfo = d.GetUserInfo();
                                Console.WriteLine(userInfo);
                            }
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
