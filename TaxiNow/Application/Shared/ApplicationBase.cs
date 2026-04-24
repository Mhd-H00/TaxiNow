using System;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application.Shared
{
    public class ApplicationBase
    {
        public UserService _userService;

        public ApplicationBase(UserService userService)
        {
            _userService = userService;
        }

        public Customer GetCustomerById()
        {
            var lang = LanguageService.Current;
            while (true)
            {
                var customerId = Parser.IdCustomer(
                    lang.GetText("enter_customer_id") + " ");

                if (_userService.GetCustomerById(customerId, out Customer? customer)
                    && customer is not null)
                {
                    Console.WriteLine($"{lang.GetText("found")}: {customer.Id}");
                    return customer;
                }

                Console.WriteLine(lang.GetText("not_found"));
            }
        }

        public Driver GetDriverById()
        {
            var lang = LanguageService.Current;
            while (true)
            {
                var driverId = Parser.IdDriver(
                    lang.GetText("enter_driver_id") + " ");

                if (_userService.GetDriverById(driverId, out Driver? driver)
                    && driver is not null)
                {
                    Console.WriteLine($"{lang.GetText("found")}: {driver.Id}");
                    return driver;
                }

                Console.WriteLine(lang.GetText("not_found"));
            }
        }

        public Admin GetAdminById()
        {
            var lang = LanguageService.Current;
            while (true)
            {
                var adminId = Parser.IdAdmin(
                    lang.GetText("enter_admin_id") + " ");

                if (_userService.GetAdminById(adminId, out Admin? admin)
                    && admin is not null)
                {
                    Console.WriteLine($"{lang.GetText("found")}: {admin.Id}");
                    return admin;
                }

                Console.WriteLine(lang.GetText("not_found"));
            }
        }
    }
}