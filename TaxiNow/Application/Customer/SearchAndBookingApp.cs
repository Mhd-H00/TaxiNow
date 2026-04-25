using System;
using System.Linq;
using TaxiNow.Application.Shared;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.Services;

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
            var lang = LanguageService.Current;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n╔══════════════════════════════════════╗");
                Console.WriteLine($"║  {lang.GetText("search_book"),-36}║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║  1. {lang.GetText("create_booking"),-33}║");
                Console.WriteLine($"║  2. {lang.GetText("all_drivers"),-33}║");
                Console.WriteLine($"║  3. {lang.GetText("rosa_drivers"),-33}║");
                Console.WriteLine($"║  4. {lang.GetText("search_by_type"),-33}║");
                Console.WriteLine($"║  q. {lang.GetText("back"),-33}║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write($"\n{lang.GetText("choice")} ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateBookingFlow();
                        break;
                    case "2":
                        ShowAllDrivers();
                        break;
                    case "3":
                        ShowRosaDrivers();
                        break;
                    case "4":
                        PrintAvailableVehiclesByType();
                        break;
                    case "q":
                        return;
                    default:
                        Console.WriteLine(lang.GetText("invalid_choice"));
                        break;
                }

                Console.WriteLine("\nTrykk en tast for å fortsette...");
                Console.ReadKey();
            }
        }

        private void CreateBookingFlow()
        {
            var lang = LanguageService.Current;
            Console.Clear();

            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine($"║  {lang.GetText("choose_type"),-36}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║  1. {lang.GetText("standard"),-33}║");
            Console.WriteLine($"║  2. {lang.GetText("rosa"),-33}║");
            Console.WriteLine($"║  3. {lang.GetText("seven_seater"),-33}║");
            Console.WriteLine($"║  4. {lang.GetText("minibus"),-33}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.Write($"\n{lang.GetText("choice")} ");

            var typeChoice = Console.ReadLine()?.Trim();
            TaxiType taxiType = typeChoice switch
            {
                "2" => TaxiType.RosaTaxiNow,
                "3" => TaxiType.SevenSeater,
                "4" => TaxiType.MiniBus,
                _   => TaxiType.Standard
            };

            var availableDrivers = taxiType == TaxiType.RosaTaxiNow
                ? _driverService.GetAvailableRosaTaxiDrivers()
                : _driverService.GetAvailableDrivers();

            if (!availableDrivers.Any())
            {
                Console.WriteLine(lang.GetText("no_drivers"));
                return;
            }

            var customer = GetCustomerById();

            if (customer.IsBlackListed)
            {
                Console.WriteLine(lang.GetText("customer_already_blacklisted"));
                return;
            }

            var location = Parser.ReadNonEmptyString(
                "\n" + lang.GetText("enter_pickup") + " ");
            var destination = Parser.ReadNonEmptyString(
                lang.GetText("enter_destination") + " ");

            var assignedDriver = availableDrivers.First();

            var booking = _bookingService.CreateBooking(
                customer, assignedDriver, location, destination, taxiType);

            Console.WriteLine($"\n✓ {lang.GetText("booking_confirmed")}");
            Console.WriteLine(booking.GetBookingSummary());
            Console.WriteLine($"{lang.GetText("estimated_price")} {booking.EstimatedPrice:F2} NOK");
            Console.WriteLine($"Wait: ~{booking.EstimatedWaitMinutes} min");

            if (booking.AssignedDriverId.HasValue)
            {
                var assignedDriverInfo = _driverService.GetDriverById(
                    booking.AssignedDriverId.Value);

                if (assignedDriverInfo != null)
                    Console.Write($"Driver: {assignedDriverInfo.Name}");

                if (!string.IsNullOrEmpty(booking.AssignedVehicleLicensePlate))
                {
                    var vehicle = _vehicleService.GetVehicleByLicensePlate(
                        booking.AssignedVehicleLicensePlate);

                    if (vehicle != null)
                        Console.WriteLine($" | {vehicle.Year} {vehicle.Model} | " +
                            $"Plate: {vehicle.LicensePlate} | " +
                            $"Type: {vehicle.GetType().Name}");
                }
                else
                {
                    Console.WriteLine();
                }
            }

            if (taxiType == TaxiType.RosaTaxiNow)
                Console.WriteLine("\n🌸 " + lang.GetText("thank_you_rosa"));
            else
                Console.WriteLine("\n" + lang.GetText("thank_you_std"));
        }

        private void ShowAllDrivers()
        {
            var lang = LanguageService.Current;
            var drivers = _driverService.GetAvailableDrivers();

            if (!drivers.Any())
            {
                Console.WriteLine(lang.GetText("no_drivers"));
                return;
            }

            Console.WriteLine($"\n── {lang.GetText("all_drivers")} ─────────────────");
            foreach (var d in drivers)
                Console.WriteLine($"  ID: {d.Id} | {lang.GetText("name")} {d.Name} | " +
                    $"{lang.GetText("rating")} {d.Rating:F1}");
        }

        private void ShowRosaDrivers()
        {
            var lang = LanguageService.Current;
            var drivers = _driverService.GetAvailableRosaTaxiDrivers();

            if (!drivers.Any())
            {
                Console.WriteLine(lang.GetText("no_drivers"));
                return;
            }

            Console.WriteLine($"\n🌸 ── {lang.GetText("rosa_drivers")} ──────────");
            foreach (var d in drivers)
                Console.WriteLine($"  ID: {d.Id} | {lang.GetText("name")} {d.Name} | " +
                    $"{lang.GetText("rating")} {d.Rating:F1}");
        }

        public void PrintAvailableVehiclesByType()
        {
            var lang = LanguageService.Current;
            var taxiType = ReturnTaxiType();

            var vehicles = _vehicleRepository.GetAll()
                .Where(v => v.Type == taxiType && v.IsAvailable)
                .ToList();

            if (!vehicles.Any())
            {
                Console.WriteLine(lang.GetText("no_drivers"));
                return;
            }

            string header = taxiType switch
            {
                TaxiType.Standard    => lang.GetText("available_standard"),
                TaxiType.SevenSeater => lang.GetText("available_seven"),
                TaxiType.MiniBus     => lang.GetText("available_minibus"),
                TaxiType.RosaTaxiNow => lang.GetText("available_rosa"),
                _                    => taxiType.ToString()
            };

            Console.WriteLine($"\n── {header} ─────────────────");
            foreach (var v in vehicles)
                Console.WriteLine($"  {v.LicensePlate} | {v.Model} | {v.Color} | {v.Year}");
        }

        public static TaxiType ReturnTaxiType()
        {
            var lang = LanguageService.Current;
            while (true)
            {
                Console.WriteLine($"1. {lang.GetText("standard")}");
                Console.WriteLine($"2. {lang.GetText("seven_seater")}");
                Console.WriteLine($"3. {lang.GetText("minibus")}");
                Console.WriteLine($"4. {lang.GetText("rosa")}");
                var input = Parser.Int(lang.GetText("choice") + " ");

                if (input == 1) return TaxiType.Standard;
                if (input == 2) return TaxiType.SevenSeater;
                if (input == 3) return TaxiType.MiniBus;
                if (input == 4) return TaxiType.RosaTaxiNow;

                Console.WriteLine(lang.GetText("invalid_choice"));
            }
        }
    }
}