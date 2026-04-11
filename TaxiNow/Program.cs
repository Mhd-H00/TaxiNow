using System;
using System.IO;
using TaxiNow.Application;
using TaxiNow.Enums;
using TaxiNow.Models;
using TaxiNow.Repositories;
using TaxiNow.Services;

public class Program
{
    static void Main(string[] args)
    {
        // Maybe implement this with fileHandler instead ?
        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

        // Creating repositories
        var customerRepository = new JsonRepository<Customer>(Path.Combine(dataFolder, "customers.json"));
        var driverRepository = new JsonRepository<Driver>(Path.Combine(dataFolder, "drivers.json"));

        // Creating services
        var taxiService = new TaxiService(customerRepository, driverRepository);

        // Creating applications
        // Admin apps
        var adminDriverApp = new AdminDriverApp(driverRepository, taxiService);
        var adminCustomerApp = new AdminCustomerApp(customerRepository, taxiService);
        var adminMainApp = new AdminMainApp(adminDriverApp, adminCustomerApp);

        adminMainApp.AdminMainMenu();

        Language chosen = LanguageService.ChooseLanguage();
        LanguageService lang = new LanguageService();
        lang.SetLanguage(chosen);

        Console.WriteLine(lang.GetText("welcome"));
        Console.WriteLine(lang.GetText("choose_type"));
        Console.WriteLine(lang.GetText("standard"));
        Console.WriteLine(lang.GetText("rosa"));
    }
}

