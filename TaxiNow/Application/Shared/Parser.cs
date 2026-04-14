using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Models;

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
                {
                    return value;
                }
                else
                    Console.WriteLine("Invalid input");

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

                Console.WriteLine("Input can not be empty. Try again.");
            }
        }

        // This method parses a DriverId
        public static DriverId IdDriver(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();

                if (DriverId.TryParse(input!, out DriverId value))
                {
                    return value;
                }

                else
                    Console.WriteLine("Try again");
            }
        }

        // This method parses a CustomerId
        public static CustomerId IdCustomer(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();

                if (CustomerId.TryParse(input!, out CustomerId value))
                {
                    return value;
                }

                else
                    Console.WriteLine("Try again");
            }
        }

        // This method parses an AdminId
        public static AdminId IdAdmin(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();

                if (AdminId.TryParse(input!, out AdminId value))
                {
                    return value;
                }

                else
                    Console.WriteLine("Try again");
            }
        }
    }
}
