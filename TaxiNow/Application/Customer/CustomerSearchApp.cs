using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Application.Shared;
using TaxiNow.Enums;
using TaxiNow.Services;

namespace TaxiNow.Application
{
    public class CustomerSearchApp : ApplicationBase
    {
        private readonly DriverService _driverService;
        private readonly VehicleService _vehicleService;

        public CustomerSearchApp(
            UserService userService,
            DriverService driverService,
            VehicleService vehicleService)
            : base(userService)

        {
            _driverService = driverService;
            _vehicleService = vehicleService;
        }


        public void SearchMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("""
                1. Search after all drivers
                2. Search ater pink taxi driver
                3. Searhc after vehicle by vehicletype
                q. Back to main window
                """);
                Console.WriteLine();

                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {

                    case "1":
                        {
                            var availableDrivers = _driverService.GetAvailableDrivers();
                            foreach (var d in availableDrivers)
                            {
                                var userInfo = d.GetUserInfo();
                                Console.WriteLine(userInfo);
                            }
                            break;
                        }

                    case "2":
                        {
                            var femaleDrivers = _driverService.GetAvailableRosaTaxiDrivers();
                            foreach (var female in femaleDrivers)
                            {
                                var userInfo = female.GetUserInfo();
                                Console.WriteLine(userInfo);
                            }
                            break;
                        }

                    case "3":
                        {
                            PrintAvailableVehiclesByType();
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

        // Prints vehicles by type where vehicle owner (driver) is available
        public void PrintAvailableVehiclesByType()
        {
            var availableminibuses = _vehicleService.GetAllAvailableMiniBuses();
            var availableStandardCars = _vehicleService.GetAllAvailableStandardCars();
            var availableSevenSeater = _vehicleService.GetAllAvailableSevenSeaters();

            var vehicleType = ReturnVehicleType();

            if (vehicleType == VehicleType.StandardCar)
            {
                Console.WriteLine("Available standard cars");
                foreach (var standardCar in availableStandardCars)
                {
                    Console.WriteLine($"Model: {standardCar.Model} Driver: {standardCar.Owner.Name}");
                }
            }


            if (vehicleType == VehicleType.SevenSeater)
            {
                Console.WriteLine("Available cars with seven seats");
                foreach (var sevenSeater in availableSevenSeater)
                {
                    Console.WriteLine($"Model: {sevenSeater.Model} Driver: {sevenSeater.Owner.Name}");
                }

            }


            if (vehicleType == VehicleType.MiniBus)
            {
                Console.WriteLine("Available minibuses");
                foreach (var minibus in availableminibuses)
                {
                    Console.WriteLine($"Model: {minibus.Model} Driver: {minibus.Owner.Name}");
                }
            }
        }


        public static VehicleType ReturnVehicleType()
        {
            while (true)
            {
                Console.WriteLine("""
                1. Standard car
                2. Seven seater 
                3. Minibus
                """);

                var input = Parser.Int("Choice: ");

                if (input == 1)
                    return VehicleType.StandardCar;

                if (input == 2)
                    return VehicleType.SevenSeater;

                if (input == 3)
                    return VehicleType.MiniBus;

                else
                {
                    Console.WriteLine("Vehicle can not be empty");
                }


            }
        }
    }
}
