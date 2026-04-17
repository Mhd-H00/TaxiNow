using System;
using System.IO;
using TaxiNow.Application;
using TaxiNow.Enums;
using TaxiNow.Models;
using TaxiNow.Repositories;
using TaxiNow.Services;
using TaxiNow.Services.Dummy.User;
using TaxiNow.Application.Shared;

public class Program
{
    static void Main(string[] args)
    {
        // Maybe implement this with fileHandler instead ?
        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

        // Creating repositories
        var customerRepository = new JsonRepository<Customer>(
            Path.Combine(dataFolder, "customers.json"));
        var driverRepository = new JsonRepository<Driver>(
            Path.Combine(dataFolder, "drivers.json"));
        var adminRepository = new JsonRepository<Admin>(
            Path.Combine(dataFolder, "admin.json"));

        // Creating services
        var userService = new UserService(
            customerRepository, driverRepository, adminRepository);
        var customerService = new CustomerService(
            userService, customerRepository);
        var driverService = new DriverService(
            userService, driverRepository);
        var fatigueMonitoringSerivce = new FatigueMonitoringService(
            driverService);

        // Creating applications
        // Login
        var loginApp = new UserLogin(
            userService);

        // Admin apps
        var adminDriverApp = new AdminDriverApp(userService, driverService, fatigueMonitoringSerivce);
        var adminCustomerApp = new AdminCustomerApp(userService, customerService);
        var adminMainApp = new AdminMainApp(adminDriverApp, adminCustomerApp);

        // Dummy data
        var adminDummy = new AdminDummy(userService);
        var driverDummy = new DriverDummy(userService, driverService);
        var customerDummy = new CustomerDummy(userService);

        // Creating users if they not already exists
        adminDummy.Create4Admins();
        customerDummy.Create4Customers();
        driverDummy.Create4Drivers();

        // Starts all dummy drivers working day
        driverService.StartAllDriversWorkingDay();

        // Make all dummy drivers available and start their workday
        driverService.StartAllDriversWorkingDay();


        Console.WriteLine("Welcome to this program please enter your name");

        // Hint to make testing easier
        Console.WriteLine("Hint: Jan = admin, Kjetil = customer, Per = driver");

        //Login
        var user = loginApp.Login();
        Console.WriteLine($"Innlogget som: {user.Name}");
        Console.WriteLine($"Rolle: {user.Role}");

        // Get user role (customer, admin or driver)
        var userRole = user.Role;


        switch (userRole)
        {
            case UserRole.Admin:
                {
                    adminMainApp.AdminMainMenu();
                    break;
                }

            case UserRole.Customer:
                {
                    Language chosen = LanguageService.ChooseLanguage();
                    LanguageService lang = new LanguageService();
                    lang.SetLanguage(chosen);

                    Console.WriteLine(lang.GetText("welcome"));
                    Console.WriteLine(lang.GetText("choose_type"));
                    Console.WriteLine(lang.GetText("standard"));
                    Console.WriteLine(lang.GetText("rosa"));
                    break;
                }

            case UserRole.Driver:
                {
                    // Driver meny implementasjon
                    break;
                }

        }

    }
}

