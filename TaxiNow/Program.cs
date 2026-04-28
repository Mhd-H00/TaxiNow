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
        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

        // 1. Creating repositories
        var customerRepository = new JsonRepository<Customer>(Path.Combine(dataFolder, "customers.json"));
        var driverRepository = new JsonRepository<Driver>(Path.Combine(dataFolder, "drivers.json"));
        var adminRepository = new JsonRepository<Admin>(Path.Combine(dataFolder, "admin.json"));
        var vehicleRepository = new JsonRepository<Vehicle>(Path.Combine(dataFolder, "vehicle.json"));
        var bookingRepository = new JsonRepository<Booking>(Path.Combine(dataFolder, "booking.json"));

        // 2. Creating services
        var userService = new UserService(customerRepository, driverRepository, adminRepository);
        var customerService = new CustomerService(userService, customerRepository);
        var driverService = new DriverService(userService, driverRepository);
        var vehicleService = new VehicleService(vehicleRepository, driverRepository); 
        var fatigueMonitoringService = new FatigueMonitoringService(driverService); // Fixed typo
        var languageService = new LanguageService(dataFolder);
        var bookingService = new BookingService(bookingRepository, driverService, vehicleService);
        var verificationService = new VerificationService(driverService, dataFolder);
        var driverPerformanceService = new DriverPerformanceService(
            bookingRepository, fatigueMonitoringService, dataFolder);
        var emergencyService = new EmergencyService(dataFolder);
        var rpaRefundService = new RPARefundService(dataFolder);
        var blacklistService = new BlacklistService(customerRepository, dataFolder);
        

        // 3. Instantiate Sub-Applications (This fixes your "does not exist" errors)
        var adminDriverApp = new AdminDriverApp(userService, driverService, fatigueMonitoringService, vehicleService);
        var adminCustomerApp = new AdminCustomerApp(userService, customerService); // Ensure parameters match your constructor
        var customerSearchApp = new SearchAndBookingApp(
            userService, 
            driverService, 
            bookingService, 
            vehicleService, 
            vehicleRepository
        ); // Ensure parameters match your constructor

        // 4. Login and Main Apps
        var loginApp = new UserLogin(userService);

        var adminMainApp = new AdminMainApp(
            adminDriverApp, adminCustomerApp, emergencyService, rpaRefundService, blacklistService);

        var customerApp = new CustomerApp(
            languageService, customerSearchApp, userService,
            driverService, vehicleService, rpaRefundService);

        var driverApp = new DriverApp(
            userService, driverService, bookingService,
            vehicleService, fatigueMonitoringService,
            verificationService, emergencyService,
            driverPerformanceService);

        // 5. Seed data
        var adminDummy = new AdminDummy(userService);
        var driverDummy = new DriverDummy(userService, driverService);
        var customerDummy = new CustomerDummy(userService);
        var vehicleDummy = new VehicleDummy(driverRepository, vehicleRepository);

        var seedApp = new SeedApplication(adminDummy, customerDummy, driverDummy, vehicleDummy, driverService);
        seedApp.EnrichWithAllDummy();

        // 6. Execution Loop
        Language chosen = LanguageService.ChooseLanguage();
        languageService.SetLanguage(chosen);

        Console.WriteLine("\n" + languageService.GetText("enter_name"));
        Console.WriteLine(languageService.GetText("hint"));

        bool running = true;
        while (running)
        {
            var user = loginApp.Login();
            if (user == null) continue;

            Console.WriteLine($"{languageService.GetText("logged_in")}: {user.Name}");
            Console.WriteLine($"{languageService.GetText("role")}: {user.Role}");

            switch (user.Role)
            {
                case UserRole.Admin:
                    adminMainApp.AdminMainMenu();
                    break;
                case UserRole.Customer:
                    customerApp.CustomerMenu();
                    break;
                case UserRole.Driver:
                    driverApp.DriverMenu(user as Driver);
                    break;
            }

            Console.WriteLine("\nLogge inn igjen? (j/n): ");
            var again = Console.ReadLine()?.Trim().ToLower();
            if (again != "j" && again != "y")
                running = false;
        }

        Console.WriteLine(languageService.GetText("exit"));
    }
}