using System;
using System.IO;
using TaxiNow.Application;
using TaxiNow.Enums;
using TaxiNow.Models;
using TaxiNow.Repositories;
using TaxiNow.Services;
using TaxiNow.Services.Dummy;
using TaxiNow.Application.Shared;
using TaxiNow.Application.Dummy;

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
        var vehicleRepository = new JsonRepository<Vehicle>(
            Path.Combine(dataFolder, "vehicle.json"));
        var bookingRepository = new JsonRepository<Booking>(
            Path.Combine(dataFolder, "booking.json"));


        // Creating services
        var userService = new UserService(
            customerRepository, driverRepository, adminRepository);
        var customerService = new CustomerService(
            userService, customerRepository);
        var driverService = new DriverService(
            userService, driverRepository);
        var vehicleService = new VehicleService(
            vehicleRepository, driverRepository); 
        var fatigueMonitoringSerivce = new FatigueMonitoringService(
            driverService);
        var languageService = new LanguageService();
        var bookingService = new BookingService(bookingRepository, driverService, vehicleService);


        //Login
        var loginApp = new UserLogin(
            userService);

        // Admin apps
        var adminDriverApp = new AdminDriverApp(userService, driverService, fatigueMonitoringSerivce, vehicleService);
        var adminCustomerApp = new AdminCustomerApp(userService, customerService);
        var adminMainApp = new AdminMainApp(adminDriverApp, adminCustomerApp);

        // Customer apps
        var customerSearchApp = new SearchAndBookingApp(userService, driverService, bookingService, vehicleService);
        var customerApp = new CustomerApp(languageService, customerSearchApp, userService, driverService, vehicleService);

        // Seed data
        var adminDummy = new AdminDummy(userService);
        var driverDummy = new DriverDummy(userService, driverService);
        var customerDummy = new CustomerDummy(userService);
        var vehicleDummy = new VehicleDummy(driverRepository, vehicleRepository);

        // Seed app
        var seedApp = new SeedApplication(adminDummy, customerDummy, driverDummy, vehicleDummy, driverService);

        // Enriches the Program with data and certain settings
        seedApp.EnrichWithAllDummy();

        Console.WriteLine("Welcome to this program please enter your name");

        // Hint to make testing easier
        Console.WriteLine("Hint: Jan = admin, Kjetil = customer, Per = driver");

        //Login
        var user = loginApp.Login();
        Console.WriteLine($"Logged in as {user.Name}");
        Console.WriteLine($"Role: {user.Role}");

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

                    customerApp.CustomerMenu();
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

