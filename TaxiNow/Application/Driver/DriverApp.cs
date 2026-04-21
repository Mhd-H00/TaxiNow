using System;
using System.Collections.Generic;
using System.Text;

namespace TaxiNow.Application
{
    public class DriverApp
    {
        public void DriverMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("""
                1. 
                q. Back to main window
                """);
                Console.WriteLine();

                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {

                    case "1":
                        {

                            break;
                        }

                    case "2":
                        {

                            break;
                        }

                    case "3":
                        {

                            break;
                        }


                    case "q":
                        {

                            return;
                        }

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
}
