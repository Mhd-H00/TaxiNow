using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Enums;
using TaxiNow.Models;

namespace TaxiNow.Services
{
    public class VerificationService
    {
        private readonly DriverService _driverService;
        private List<AlcoholTest> _alcoholTests = new List<AlcoholTest>();
        private List<PhotoVerification> _photoVerifications = new List<PhotoVerification>();
        private readonly string _dataPath;
        private int _nextTestId = 1;
        private int _nextVerifId = 1;

        public VerificationService(
            DriverService driverService,
            string dataPath = "Data")
        {
            _driverService = driverService;
            _dataPath = dataPath;
        }

        public bool PerformShiftStartVerification(Driver driver)
        {
            var lang = LanguageService.Current;
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine($"║  {lang.GetText("verification_title"),-36}║");
            Console.WriteLine($"║  {lang.GetText("driver_label"),-5} {driver.Name,-30}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║  1. {lang.GetText("step1_alcohol"),-33}║");
            Console.WriteLine($"║  2. {lang.GetText("step2_photo"),-33}║");
            Console.WriteLine($"║  {lang.GetText("both_must_pass"),-36}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine($"\n{lang.GetText("press_to_begin")}");
            Console.ReadKey();

            bool alcoholPassed = PerformAlcoholTest(driver);

            if (!alcoholPassed)
            {
                Console.WriteLine($"\n❌ {lang.GetText("shift_blocked_alcohol")}");
                Console.ReadKey();
                return false;
            }

            bool photoPassed = PerformPhotoVerification(
                driver, VerificationType.ShiftStart);

            if (!photoPassed)
            {
                Console.WriteLine($"\n❌ {lang.GetText("shift_blocked_photo")}");
                Console.ReadKey();
                return false;
            }

            driver.IsOnDuty = true;
            driver.IsAvailable = true;
            driver.StartWorkDay();

            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine($"║  ✅ {lang.GetText("shift_approved"),-33}║");
            Console.WriteLine($"║  {lang.GetText("welcome"),-36}║");
            Console.WriteLine($"║  {DateTime.UtcNow:dd.MM.yyyy HH:mm,-36}║");
            Console.WriteLine("╚══════════════════════════════════════╝");

            SaveAllVerificationsToJson();
            Console.ReadKey();
            return true;
        }

        public bool PerformPreTripVerification(Driver driver)
        {
            var lang = LanguageService.Current;
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine($"║  {lang.GetText("step2_photo"),-36}║");
            Console.WriteLine($"║  {lang.GetText("driver_label"),-5} {driver.Name,-30}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine($"\n{lang.GetText("press_to_begin")}");
            Console.ReadKey();

            bool photoPassed = PerformPhotoVerification(
                driver, VerificationType.PreTrip);

            if (!photoPassed)
            {
                Console.WriteLine($"\n❌ {lang.GetText("shift_blocked_photo")}");
                Console.ReadKey();
                return false;
            }

            Console.WriteLine($"\n✅ {lang.GetText("shift_approved")}");
            SaveAllVerificationsToJson();
            Console.ReadKey();
            return true;
        }

        private bool PerformAlcoholTest(Driver driver)
        {
            var lang = LanguageService.Current;
            Console.WriteLine($"\n── {lang.GetText("step1_alcohol")} ──────────────────────");
            Console.WriteLine(lang.GetText("connecting_device"));
            System.Threading.Thread.Sleep(800);

            var test = new AlcoholTest(_nextTestId++, driver.Id);
            bool passed = test.PerformCheck();

            driver.AlcoholTestHistory.Add(test);
            _alcoholTests.Add(test);

            return passed;
        }

        private bool PerformPhotoVerification(
            Driver driver, VerificationType type)
        {
            var lang = LanguageService.Current;
            string stepLabel = type == VerificationType.ShiftStart
                ? $"── {lang.GetText("step2_photo")} ────────────────────"
                : $"── {lang.GetText("photo_verifications")} ────────────────";

            Console.WriteLine($"\n{stepLabel}");
            Console.WriteLine(lang.GetText("activating_camera"));
            System.Threading.Thread.Sleep(500);

            var verif = new PhotoVerification(
                _nextVerifId++, driver.Id, type);
            bool passed = verif.PerformCheck();

            driver.PhotoVerificationHistory.Add(verif);
            _photoVerifications.Add(verif);

            return passed;
        }

        public List<AlcoholTest> GetDriverAlcoholHistory(DriverId driverId)
        {
            return _alcoholTests
                .Where(t => t.DriverId.Equals(driverId))
                .OrderByDescending(t => t.Timestamp)
                .ToList();
        }

        public List<PhotoVerification> GetDriverPhotoHistory(DriverId driverId)
        {
            return _photoVerifications
                .Where(v => v.DriverId.Equals(driverId))
                .OrderByDescending(v => v.Timestamp)
                .ToList();
        }

        public bool HasPassedTodaysAlcoholTest(DriverId driverId)
        {
            return _alcoholTests.Any(t =>
                t.DriverId.Equals(driverId) &&
                t.Timestamp.Date == DateTime.UtcNow.Date &&
                t.Status == VerificationStatus.Approved);
        }

        public void ShowVerificationHistory(DriverId driverId)
        {
            var lang = LanguageService.Current;
            Console.WriteLine($"\n=== {lang.GetText("verification_history")} ===\n");

            var alcoholTests = GetDriverAlcoholHistory(driverId);
            Console.WriteLine($"── {lang.GetText("alcohol_tests")} ──────────────────────");
            if (!alcoholTests.Any())
                Console.WriteLine(lang.GetText("no_alcohol_tests"));
            else
                foreach (var test in alcoholTests)
                    Console.WriteLine(test.GetCheckResult());

            var photoVerifs = GetDriverPhotoHistory(driverId);
            Console.WriteLine($"\n── {lang.GetText("photo_verifications")} ────────────────────");
            if (!photoVerifs.Any())
                Console.WriteLine(lang.GetText("no_photo_verifications"));
            else
                foreach (var verif in photoVerifs)
                    Console.WriteLine(verif.GetCheckResult());
        }

        private void SaveAllVerificationsToJson()
        {
            try
            {
                Directory.CreateDirectory(_dataPath);

                var alcoholData = _alcoholTests.Select(t => new
                {
                    t.Id,
                    DriverId = t.DriverId.ToString(),
                    t.BloodAlcoholLevel,
                    Status = t.Status.ToString(),
                    t.TestDeviceId,
                    t.Timestamp
                });

                File.WriteAllText(
                    Path.Combine(_dataPath, "alcohol_tests.json"),
                    JsonSerializer.Serialize(alcoholData,
                        new JsonSerializerOptions { WriteIndented = true }));

                var photoData = _photoVerifications.Select(v => new
                {
                    v.Id,
                    DriverId = v.DriverId.ToString(),
                    v.UniquePhotoReference,
                    v.PhotoFilePath,
                    VerificationType = v.VerificationType.ToString(),
                    Status = v.Status.ToString(),
                    v.Timestamp
                });

                File.WriteAllText(
                    Path.Combine(_dataPath, "photo_verifications.json"),
                    JsonSerializer.Serialize(photoData,
                        new JsonSerializerOptions { WriteIndented = true }));

                Console.WriteLine("💾 All verifications saved to JSON.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not save verifications: {ex.Message}");
            }
        }
    }
}