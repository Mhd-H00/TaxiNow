using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Enums;
using TaxiNow.Models;

namespace TaxiNow.Services
{
    public class PassengerVerificationService
    {
        private List<PassengerVerification> _verifications
            = new List<PassengerVerification>();
        private readonly string _dataPath;
        private int _nextId = 1;

        public PassengerVerificationService(string dataPath = "Data")
        {
            _dataPath = dataPath;
        }

        public bool VerifyPassenger(Booking booking, Vehicle vehicle)
        {
            if (vehicle == null)
            {
                Console.WriteLine("⚠️  No vehicle assigned to this booking.");
                return false;
            }

            var verification = new PassengerVerification(
                _nextId++,
                booking.Id,
                booking.CustomerId,
                vehicle.LicensePlate ?? string.Empty,
                booking.TaxiType);

            ShowVerificationIntro(verification, vehicle);

            bool approved = RunVerificationLoop(verification);

            SaveVerificationToJson(verification);

            if (approved)
                ShowSuccessMessage(verification);
            else
                ShowFailureMessage(verification);

            return approved;
        }

        private void ShowVerificationIntro(
            PassengerVerification verification, Vehicle vehicle)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");

            if (verification.IsRosaTaxiNow)
            {
                Console.WriteLine("║     🌸 ROSA TAXINOW VERIFICATION     ║");
            }
            else
            {
                Console.WriteLine("║       PASSENGER VERIFICATION         ║");
            }

            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  For your safety, please confirm     ║");
            Console.WriteLine("║  the last 4 digits of the car plate. ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║  Vehicle: {vehicle.Model,-28}║");
            Console.WriteLine($"║  Color:   {vehicle.Color,-28}║");
            Console.WriteLine($"║  Plate:   ***{verification.GetLastFourDigits(),-27}║");
            Console.WriteLine("╚══════════════════════════════════════╝");

            if (verification.IsRosaTaxiNow)
            {
                Console.WriteLine("\n🌸 This is a Rosa TaxiNow verified ride.");
                Console.WriteLine("   Your driver is a verified female driver.");
            }
        }

        private bool RunVerificationLoop(PassengerVerification verification)
        {
            while (verification.HasAttemptsLeft())
            {
                int attemptsLeft = 3 - verification.AttemptsUsed;

                Console.WriteLine($"\nAttempts remaining: {attemptsLeft}");
                Console.Write("Enter last 4 digits of license plate: ");

                string? input = Console.ReadLine();

                bool correct = verification.Verify(input ?? string.Empty);

                if (correct)
                    return true;

                if (verification.Result ==
                    VerificationResult.MaxAttemptsReached)
                    break;

                Console.WriteLine("Please try again.");
            }

            return false;
        }

        private void ShowSuccessMessage(PassengerVerification verification)
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");

            if (verification.IsRosaTaxiNow)
            {
                Console.WriteLine("║   🌸 ✅ ROSA TAXINOW VERIFIED!        ║");
                Console.WriteLine("║   Takk for at du bestilte gjennom    ║");
                Console.WriteLine("║   Rosa TaxiNow. Vi ønsker deg en     ║");
                Console.WriteLine("║   trygg og fin reise!                ║");
                Console.WriteLine("║   Husk at du aldri er alene.         ║");
                Console.WriteLine("║   rødknapp.no                        ║");
            }
            else
            {
                Console.WriteLine("║        ✅ VERIFICATION APPROVED!      ║");
                Console.WriteLine("║   Welcome aboard! Have a safe trip.  ║");
            }

            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║  Attempts used: {verification.AttemptsUsed}/3{string.Empty,-22}║");
            Console.WriteLine($"║  Time: {DateTime.UtcNow:dd.MM.yyyy HH:mm,-31}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.ReadKey();
        }

        private void ShowFailureMessage(PassengerVerification verification)
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║       ❌ VERIFICATION FAILED!         ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  Maximum attempts reached.           ║");
            Console.WriteLine("║  Trip cannot start.                  ║");
            Console.WriteLine("║  Please contact support if you       ║");
            Console.WriteLine("║  believe this is an error.           ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.ReadKey();
        }

        public List<PassengerVerification> GetBookingVerifications(
            BookingId bookingId)
        {
            return _verifications
                .Where(v => v.BookingId.Equals(bookingId))
                .ToList();
        }

        public List<PassengerVerification> GetFailedVerifications()
        {
            return _verifications
                .Where(v => v.Result ==
                    VerificationResult.MaxAttemptsReached)
                .ToList();
        }

        private void SaveVerificationToJson(
            PassengerVerification verification)
        {
            try
            {
                _verifications.Add(verification);
                Directory.CreateDirectory(_dataPath);

                string path = Path.Combine(
                    _dataPath, "passenger_verifications.json");

                var data = _verifications.Select(v => new
                {
                    v.Id,
                    BookingId = v.BookingId.ToString(),
                    CustomerId = v.CustomerId.ToString(),
                    v.VehicleLicensePlate,
                    TaxiType = v.TaxiType.ToString(),
                    Result = v.Result.ToString(),
                    v.VerifiedAt,
                    v.AttemptsUsed,
                    v.IsRosaTaxiNow
                });

                File.WriteAllText(path,
                    JsonSerializer.Serialize(data,
                        new JsonSerializerOptions { WriteIndented = true }));

                Console.WriteLine("💾 Verification saved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not save verification: {ex.Message}");
            }
        }
    }
}