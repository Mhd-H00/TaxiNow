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
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║       SHIFT START VERIFICATION       ║");
            Console.WriteLine($"║  Driver: {driver.Name,-29}║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  Step 1: Alcohol Test                ║");
            Console.WriteLine("║  Step 2: Photo Verification          ║");
            Console.WriteLine("║  Both must pass to start shift!      ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine("\nPress any key to begin...");
            Console.ReadKey();

            bool alcoholPassed = PerformAlcoholTest(driver);

            if (!alcoholPassed)
            {
                Console.WriteLine("\n❌ Shift start BLOCKED!");
                Console.WriteLine("   Alcohol test failed.");
                Console.WriteLine("   Please contact your supervisor.");
                Console.ReadKey();
                return false;
            }

            bool photoPassed = PerformPhotoVerification(
                driver, VerificationType.ShiftStart);

            if (!photoPassed)
            {
                Console.WriteLine("\n❌ Shift start BLOCKED!");
                Console.WriteLine("   Photo verification failed.");
                Console.WriteLine("   Please try again.");
                Console.ReadKey();
                return false;
            }

            driver.IsOnDuty = true;
            driver.IsAvailable = true;
            driver.StartWorkDay();

            _driverService.SetDriverAvailability(driver.Id, true);

            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║      ✅ SHIFT START APPROVED!         ║");
            Console.WriteLine($"║  Welcome, {driver.Name,-28}║");
            Console.WriteLine($"║  Time: {DateTime.UtcNow:dd.MM.yyyy HH:mm,-31}║");
            Console.WriteLine("╚══════════════════════════════════════╝");

            SaveAllVerificationsToJson();
            Console.ReadKey();
            return true;
        }

        public bool PerformPreTripVerification(Driver driver)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║        PRE-TRIP VERIFICATION         ║");
            Console.WriteLine($"║  Driver: {driver.Name,-29}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine("\nPress any key to begin...");
            Console.ReadKey();

            bool photoPassed = PerformPhotoVerification(
                driver, VerificationType.PreTrip);

            if (!photoPassed)
            {
                Console.WriteLine("\n❌ Trip start BLOCKED!");
                Console.WriteLine("   Photo verification failed.");
                Console.ReadKey();
                return false;
            }

            Console.WriteLine("\n✅ Pre-trip verification APPROVED!");
            SaveAllVerificationsToJson();
            Console.ReadKey();
            return true;
        }

        private bool PerformAlcoholTest(Driver driver)
        {
            Console.WriteLine("\n── Step 1: Alcohol Test ──────────────");
            Console.WriteLine("Connecting to alcohol test device...");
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
            string stepLabel = type == VerificationType.ShiftStart
                ? "── Step 2: Photo Verification ────────"
                : "── Photo Verification ────────────────";

            Console.WriteLine($"\n{stepLabel}");
            Console.WriteLine("Activating camera...");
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