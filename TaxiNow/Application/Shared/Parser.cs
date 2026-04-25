using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application.Shared
{
    public class Parser
    {
        public static int Int(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                    return value;
                Console.WriteLine(LanguageService.Current.GetText("invalid_choice"));
            }
        }

        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine(LanguageService.Current.GetText("try_again"));
            }
        }

        public static DriverId IdDriver(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (DriverId.TryParse(input!, out DriverId value))
                    return value;
                Console.WriteLine(LanguageService.Current.GetText("try_again"));
            }
        }

        public static CustomerId IdCustomer(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (CustomerId.TryParse(input!, out CustomerId value))
                    return value;
                Console.WriteLine(LanguageService.Current.GetText("try_again"));
            }
        }

        public static AdminId IdAdmin(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (AdminId.TryParse(input!, out AdminId value))
                    return value;
                Console.WriteLine(LanguageService.Current.GetText("try_again"));
            }
        }
    }
}