using System;
using System.IO;
using TaxiNow.Application;
using TaxiNow.Enums;
using TaxiNow.Models;
using TaxiNow.Repositories;
using TaxiNow.Services;
using TaxiNow.Services.Dummy.User;

public class Program
{
    static void Main(string[] args)
    {
        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

        var customerRepository = new JsonRepository<Customer>(
            Path.Combine(dataFolder, "customers.json"));
        var driverRepository = new JsonRepository<Driver>(
            Path.Combine(dataFolder, "drivers.json"));
        var adminRepository = new JsonRepository<Admin>(
            Path.Combine(dataFolder, "admin.json"));

        var userService = new UserService(
            customerRepository, driverRepository, adminRepository);
        var customerService = new CustomerService(userService, customerRepository);
        var driverService = new DriverService(userService, driverRepository);

        var adminDummy = new AdminDummy(userService);
        var driverDummy = new DriverDummy(userService);
        var customerDummy = new CustomerDummy(userService);

        adminDummy.Create4Admins();
        customerDummy.Create4Customers();
        driverDummy.Create4Drivers();

        // Step 1 — Choose language FIRST
        Language chosen = LanguageService.ChooseLanguage();
        LanguageService lang = new LanguageService();
        lang.SetLanguage(chosen);

        Console.WriteLine(lang.GetText("welcome"));

        // Step 2 — Show main menu
        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine(lang.GetText("welcome"));
            Console.WriteLine("════════════════════════");
            Console.WriteLine("1. " + lang.GetText("login"));
            Console.WriteLine("2. " + lang.GetText("register"));
            Console.WriteLine("3. Admin");
            Console.WriteLine("4. " + lang.GetText("exit"));
            Console.Write("Velg / Choose: ");

            string? choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Customer login coming soon...");
                    Console.ReadKey();
                    break;

                case "2":
                    Console.WriteLine("Register coming soon...");
                    Console.ReadKey();
                    break;

                case "3":
                    var adminDriverApp = new AdminDriverApp(
                        driverRepository, userService, driverService);
                    var adminCustomerApp = new AdminCustomerApp(
                        customerRepository, userService, customerService);
                    var adminMainApp = new AdminMainApp(
                        adminDriverApp, adminCustomerApp);
                    adminMainApp.AdminMainMenu();
                    break;

                case "4":
                    running = false;
                    break;

                default:
                    Console.WriteLine(lang.GetText("invalid_choice"));
                    Console.ReadKey();
                    break;
            }
        }

        Console.WriteLine("Takk / Thank you!");
    }
}