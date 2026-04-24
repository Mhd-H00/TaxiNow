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
        var languageService = new LanguageService(dataFolder);
        var bookingService = new BookingService(bookingRepository, driverService, vehicleService);


        //Login
        var loginApp = new UserLogin(
            userService);

        // Admin apps
        var adminDriverApp = new AdminDriverApp(userService, driverService, fatigueMonitoringSerivce, vehicleService);
        var adminCustomerApp = new AdminCustomerApp(userService, customerService);
        var adminMainApp = new AdminMainApp(adminDriverApp, adminCustomerApp);

        // Customer apps
        var customerSearchApp = new SearchAndBookingApp(userService, driverService, bookingService, vehicleService, vehicleRepository);
        var customerApp = new CustomerApp(languageService, customerSearchApp, userService, driverService, vehicleService);

        // Driver app
        var fatigueMonitoringService = new FatigueMonitoringService(driverService);
        var driverApp = new DriverApp(userService, driverService, bookingService, vehicleService, fatigueMonitoringService);

        // Seed data
        var adminDummy = new AdminDummy(userService);
        var driverDummy = new DriverDummy(userService, driverService);
        var customerDummy = new CustomerDummy(userService);
        var vehicleDummy = new VehicleDummy(driverRepository, vehicleRepository);

        // Seed app
        var seedApp = new SeedApplication(adminDummy, customerDummy, driverDummy, vehicleDummy, driverService);

        // Enriches the Program with data and certain settings
        seedApp.EnrichWithAllDummy();

// Velg språk FØRST
        Language chosen = LanguageService.ChooseLanguage();
        languageService.SetLanguage(chosen);

        Console.WriteLine("\n" + languageService.GetText("enter_name"));
        Console.WriteLine(languageService.GetText("hint"));

        var user = loginApp.Login();
        Console.WriteLine($"{languageService.GetText("logged_in")}: {user.Name}");
        Console.WriteLine($"{languageService.GetText("role")}: {user.Role}");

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
                    customerApp.CustomerMenu();
                    break;
                }

            case UserRole.Driver:
                {
                    driverApp.DriverMenu();
                    break;
                }

        }

    }
}

