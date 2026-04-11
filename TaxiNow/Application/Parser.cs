using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Models;

namespace TaxiNow.Application
{
    public class Parser
    {
        // This method parses a CustomerId
        public static UserId IdUser(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();

                if (UserId.TryParse(input, out UserId value))
                {
                    return value;
                }

                else
                    Console.WriteLine("Try again");
            }
        }
    }
}
