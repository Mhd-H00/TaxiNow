using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Application.Shared;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.Services;
using System.Linq;

namespace TaxiNow.Application
{
    public class SearchAndBookingApp : ApplicationBase
    {
        private readonly DriverService _driverService;
        private readonly VehicleService _vehicleService;
        private readonly BookingService _bookingService;
        private readonly IRepository<Vehicle> _vehicleRepository;

        public SearchAndBookingApp(
            UserService userService,
            DriverService driverService,
            BookingService bookingService,
            VehicleService vehicleService,
            IRepository<Vehicle> vehicleRepository)
            : base(userService)

        {
            _driverService = driverService;
            _vehicleService = vehicleService;
            _bookingService = bookingService;
            _vehicleRepository = vehicleRepository;
        }


        public void SearchMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("""
                1. Search after closest driver
                2. Search after all drivers
                3. Search ater pink taxi driver
                4. Search after vehicle by TaxiType
                5. Create booking
                q. Back to main window
                """);
                Console.WriteLine();

                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {

                    case "1":
                        {
                            // Since we don´t have GPS tracking or driver´s region a random driver is picked.
                            var closestDriver = _driverService.GetRandomAvailableDriver();
                            Console.WriteLine($"Driver Id: {closestDriver.Id} - Name: {closestDriver.Name} - Rating: {closestDriver.Rating}");
                            break;

                        }

                    case "2":
                        {
                            var availableDrivers = _driverService.GetAvailableDrivers();
                            foreach (var d in availableDrivers)
                            {
                                Console.WriteLine($"Driver Id: {d.Id} - Name: {d.Name} - Rating: {d.Rating}");
                            }
                            break;
                        }

                    case "3":
                        {
                            var femaleDrivers = _driverService.GetAvailableRosaTaxiDrivers();
                            foreach (var d in femaleDrivers)
                            {
                                Console.WriteLine($"Driver Id: {d.Id} - Name: {d.Name} - rating: {d.Rating}");

                            }
                            break;
                        }

                    case "4":
                        {
                            PrintAvailableVehiclesByType();
                            break;
                        }

                    case "5":
                        {
                            var driver = GetDriverById();
                            var taxiType = ReturnTaxiType();

                            // Checks that the driver has the Taxi type that customer expects
                            var driverHasExpectedCar = _vehicleRepository.GetAll()
                                .Any(v => v.Owner.Id == driver.Id && v.Type == taxiType);

                            if (!driverHasExpectedCar)
                            {
                                Console.WriteLine("This driver does not have this taxi type. Please search by taxi type.");
                                break;
                            }

                            var customer = GetCustomerById();
                            var location = Parser.ReadNonEmptyString("Pickup location: ");
                            var destination = Parser.ReadNonEmptyString("Destination: ");

                            _bookingService.CreateBooking(customer, driver, location, destination, taxiType);
                            Console.WriteLine("Booking was successfully registered.");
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
            var availableRosaTaxies = _vehicleService.GetAllAvailablePinkTaxies();

            var TaxiType = ReturnTaxiType();

            if (TaxiType == TaxiType.Standard)
            {
                Console.WriteLine("Available standard cars");
                foreach (var standardCar in availableStandardCars)
                {
                    Console.WriteLine($"DriverId: {standardCar.Owner.Id} - TaxiType: {standardCar.Type} - Model: {standardCar.Model} - Driver: {standardCar.Owner.Name}");
                }
            }


            if (TaxiType == TaxiType.SevenSeater)
            {
                Console.WriteLine("Available cars with seven seats");
                foreach (var sevenSeater in availableSevenSeater)
                {
                    Console.WriteLine($"DriverId: {sevenSeater.Owner.Id} - TaxiType: {sevenSeater.Type} - Model: {sevenSeater.Model} - Driver: {sevenSeater.Owner.Name}");
                }

            }


            if (TaxiType == TaxiType.MiniBus)
            {
                Console.WriteLine("Available minibuses");
                foreach (var minibus in availableminibuses)
                {
                    Console.WriteLine($"DriverId: {minibus.Owner.Id} - TaxiType: {minibus.Type} - Model: {minibus.Model} - Driver: {minibus.Owner.Name}");
                }
            }

            if (TaxiType == TaxiType.RosaTaxiNow)
            {
                Console.WriteLine("Available rosa taxies");
                foreach (var taxi in availableRosaTaxies)
                {
                    Console.WriteLine($"DriverId: {taxi.Owner.Id} - TaxiType: {taxi.Type} Model: {taxi.Model} - Driver: {taxi.Owner.Name}");
                }
            }
        }


        public static TaxiType ReturnTaxiType()
        {
            while (true)
            {
                Console.WriteLine("""
                1. Standard car
                2. Seven seater 
                3. Minibus
                4. Rosa
                """);

                var input = Parser.Int("Choice: ");

                if (input == 1)
                    return TaxiType.Standard;

                if (input == 2)
                    return TaxiType.SevenSeater;

                if (input == 3)
                    return TaxiType.MiniBus;

                if (input == 4)
                    return TaxiType.RosaTaxiNow;

                else
                {
                    Console.WriteLine("Vehicle can not be empty");
                }


            }
        }

    }
}
