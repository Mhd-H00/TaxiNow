using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Application.Shared;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application
{
    public class AdminCustomerApp : ApplicationBase
    {

        private readonly CustomerService _customerService; 

        public AdminCustomerApp(
            UserService userService,
            CustomerService customerService)
            : base(userService)

        {
            _customerService = customerService;
        }
        public void CustomerAdminMenu()
{
    var lang = LanguageService.Current;
    while (true)
    {
        Console.Clear();
        Console.WriteLine("\n╔══════════════════════════════════════╗");
        Console.WriteLine($"║  {lang.GetText("manage_customers"),-36}║");
        Console.WriteLine("╠══════════════════════════════════════╣");
        Console.WriteLine($"║  1. {lang.GetText("get_customer"),-33}║");
        Console.WriteLine($"║  2. {lang.GetText("loyalty_points"),-33}║");
        Console.WriteLine($"║  3. {lang.GetText("blacklist_customer"),-33}║");
        Console.WriteLine($"║  4. {lang.GetText("add_customer"),-33}║");
        Console.WriteLine($"║  q. {lang.GetText("back"),-33}║");
        Console.WriteLine("╚══════════════════════════════════════╝");
        Console.Write($"\n{lang.GetText("choice")} ");
        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                var customer = GetCustomerById();
                Console.WriteLine(customer.GetUserInfo());
                Console.ReadKey();
                break;
            case "2":
                var customerLP = GetCustomerById();
                Console.WriteLine($"{lang.GetText("loyalty_points")} {customerLP.LoyaltyPoints}");
                Console.ReadKey();
                break;
            case "3":
                var customerBL = GetCustomerById();
                bool blacklisted = _customerService.BlackListDriver(customerBL.Id);
                Console.WriteLine(blacklisted
                    ? lang.GetText("customer_blacklisted")
                    : lang.GetText("customer_already_blacklisted"));
                Console.ReadKey();
                break;
            case "4":
                RegisterCustomer();
                Console.ReadKey();
                break;
            case "q": return;
            default:
                Console.WriteLine(lang.GetText("invalid_choice"));
                Console.ReadKey();
                break;
        }
    }
}

public void RegisterCustomer()
{
    var lang = LanguageService.Current;
    try
    {
        string name = Parser.ReadNonEmptyString(lang.GetText("name") + " ");
        string phone = Parser.ReadNonEmptyString(lang.GetText("phone") + " ");
        string email = Parser.ReadNonEmptyString(lang.GetText("email") + " ");
        _userService.AddCustomer(name, phone, email);
        Console.WriteLine(lang.GetText("customer_registered"));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{lang.GetText("error")} {ex.Message}");
    }
}

        
    }
}
