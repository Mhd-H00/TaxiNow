using System;
using System.Linq;
using TaxiNow.Application.Shared;
using TaxiNow.Enums;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Application
{
    public class AdminDriverApp : ApplicationBase
    {
        private readonly DriverService _driverService;
        private readonly FatigueMonitoringService _fatigueMonitoringService;
        private readonly VehicleService _vehicleService;

        public AdminDriverApp(
            UserService userService,
            DriverService driverService,
            FatigueMonitoringService fatigueMonitoringService,
            VehicleService vehicleService)
            : base(userService)
        {
            _driverService = driverService;
            _fatigueMonitoringService = fatigueMonitoringService;
            _vehicleService = vehicleService;
        }

        public void DriverAdminMenu()
        {
            var lang = LanguageService.Current;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n╔══════════════════════════════════════╗");
                Console.WriteLine($"║  {lang.GetText("manage_drivers"),-36}║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║  1. {lang.GetText("get_driver"),-33}║");
                Console.WriteLine($"║  2. {lang.GetText("blacklist_driver"),-33}║");
                Console.WriteLine($"║  3. {lang.GetText("add_driver"),-33}║");
                Console.WriteLine($"║  4. {lang.GetText("check_fatigue"),-33}║");
                Console.WriteLine($"║  5. {lang.GetText("deactivate_account"),-33}║");
                Console.WriteLine($"║  6. {lang.GetText("activate_account"),-33}║");
                Console.WriteLine($"║  q. {lang.GetText("back"),-33}║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write($"\n{lang.GetText("choice")} ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var driver = GetDriverById();
                        if (driver != null) Console.WriteLine(driver.GetUserInfo());
                        Console.ReadKey();
                        break;
                    case "2":
                        var driverBL = GetDriverById();
                        if (driverBL != null)
                        {
                            bool blacklisted = _driverService.BlackListDriver(driverBL.Id);
                            Console.WriteLine(blacklisted
                                ? lang.GetText("driver_blacklisted")
                                : lang.GetText("driver_already_blacklisted"));
                        }
                        Console.ReadKey();
                        break;
                    case "3":
                        RegisterDriver();
                        Console.ReadKey();
                        break;
                    case "4":
                        var id = Parser.IdDriver(lang.GetText("driver_id") + " ");
                        var fatiguedDrivers = _fatigueMonitoringService.GetFatiguedDrivers();
                        Driver? tired = fatiguedDrivers.FirstOrDefault(d => d.Id == id);
                        Console.WriteLine(tired == null
                            ? lang.GetText("no_fatigue_driver")
                            : $"{tired.Name} {lang.GetText("driver_needs_rest")}");
                        Console.ReadKey();
                        break;
                    case "5":
                        var driverD = GetDriverById();
                        if (driverD != null)
                        {
                            bool deactivated = _driverService.DeactivateDriverAccount(driverD.Id);
                            Console.WriteLine(deactivated
                                ? lang.GetText("account_deactivated")
                                : lang.GetText("account_already_deactivated"));
                        }
                        Console.ReadKey();
                        break;
                    case "6":
                        var driverA = GetDriverById();
                        if (driverA != null)
                        {
                            bool activated = _driverService.ActivateDriverAccount(driverA.Id);
                            Console.WriteLine(activated
                                ? lang.GetText("account_activated")
                                : lang.GetText("account_already_active"));
                        }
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

        public void RegisterDriver()
        {
            var lang = LanguageService.Current;
            try
            {
                string name = Parser.ReadNonEmptyString(lang.GetText("name") + " ");
                string phone = Parser.ReadNonEmptyString(lang.GetText("phone") + " ");
                string email = Parser.ReadNonEmptyString(lang.GetText("email") + " ");
                var gender = ReturnGender();
                _userService.AddDriver(name, phone, email, gender);
                Console.WriteLine(lang.GetText("driver_registered"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{lang.GetText("error")} {ex.Message}");
            }
        }

        public static Gender ReturnGender()
        {
            var lang = LanguageService.Current;
            while (true)
            {
                Console.WriteLine($"1. {lang.GetText("male")}");
                Console.WriteLine($"2. {lang.GetText("female")}");
                Console.WriteLine($"3. {lang.GetText("other")}");
                var input = Parser.Int(lang.GetText("choice") + " ");
                if (input == 1) return Gender.Male;
                if (input == 2) return Gender.Female;
                if (input == 3) return Gender.Other;
                Console.WriteLine(lang.GetText("invalid_choice"));
            }
        }
    }
}