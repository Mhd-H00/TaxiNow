using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Xml.Serialization;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application.Shared
{
    public class UserLogin : ApplicationBase
    {
        public UserLogin(UserService userService)
            : base(userService)
        {
        }


        public User Login()
        {
            while (true)
            {
                Console.Write("Username: ");
                var userName = Console.ReadLine();

                // Finding users whith matching username
                var customerList = _userService.GetAllCustomers().Where(c => c.Name == userName);
                var driverList = _userService.GetAllDrivers().Where(d => d.Name == userName);
                var adminList = _userService.GetAllAdmins().Where(a => a.Name == userName);

                // Finding number of users in lists
                var equalCustomer = customerList.Count();
                var equalDrivers = driverList.Count();
                var equalAdmins = adminList.Count();

                // Early return if no matches
                if (!customerList.Any() && !driverList.Any() && !adminList.Any())
                {
                    Console.WriteLine("No user with this name");

                }

                // User needs to provide UserId if multiple users have the same name
                var totalMatches = equalCustomer + equalDrivers + equalAdmins;
                if (totalMatches > 1)
                {
                    Console.WriteLine("You need to provde UserId");

                    var userRole = ReturnUserRole();


                    // Get user by id if user is customer
                    if ( userRole == UserRole.Customer && customerList.Any())
                    {
                        var customer = GetCustomerById();
                        return customer;
                    }

                    // Get user by id if user is driver
                    if (userRole == UserRole.Driver && driverList.Any())
                    {
                        var driver = GetDriverById();
                        return driver;
                    }

                    // Get user by id if user is admin
                    if (userRole == UserRole.Admin && adminList.Any())
                    {
                        var admin = GetAdminById();
                        return admin;
                    }


                }


                // Checks if user is customer and returns if match

                if (customerList.Any())
                {
                    foreach (var c in customerList)
                    {
                        Console.WriteLine($"Customer with name {c.Name} exists");
                        return c;

                    }
                }

                // Checks if user is driver and returns if match
                if (driverList.Any())
                {
                    foreach (var d in driverList)
                    {
                        Console.WriteLine($"Driver with name {d.Name} exists");
                        return d;

                    }
                }

                // Checks if user is admin and returns if match
                if (adminList.Any())
                {
                    foreach (var a in adminList)
                    {
                        Console.WriteLine($"Driver with name {a.Name} exists");
                        return a;

                    }
                }
            }
        }

        public static UserRole ReturnUserRole()
        {
            while (true)
            {
                Console.WriteLine("""
                1. Customer
                2. Driver
                3. Admin
                """);

                var input = Parser.Int("Choice: ");

                if (input == 1)
                    return UserRole.Customer;

                if (input == 2)
                    return UserRole.Driver;

                if (input == 3)
                    return UserRole.Admin;

                else
                {
                    Console.WriteLine("Role can not be empty");
                }
            }
        }
    }
}
