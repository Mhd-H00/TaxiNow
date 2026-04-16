using System;
using System.IO;
using System.Text.Json;
using TaxiNow.Enums;
 
namespace TaxiNow.Models
{
    public enum VerificationType
    {
        ShiftStart,
        PreTrip,
        Identity
    }
 
    public class PhotoVerification : SafetyCheck
    {
        private string _photoFilePath = string.Empty;
        private string _uniquePhotoReference = string.Empty;
 
        public string PhotoFilePath
        {
            get => _photoFilePath;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Photo file path cannot be empty.",
                        nameof(PhotoFilePath));
                _photoFilePath = value;
            }
        }
 
        public string UniquePhotoReference
        {
            get => _uniquePhotoReference;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Photo reference cannot be empty.",
                        nameof(UniquePhotoReference));
                _uniquePhotoReference = value;
            }
        }
 
        public VerificationType VerificationType { get; private set; }
 
        public PhotoVerification(int id, DriverId driverId,
            VerificationType verificationType)
            : base(id, driverId)
        {
            VerificationType = verificationType;
            UniquePhotoReference =
                $"PHOTO-{driverId}-{DateTime.UtcNow:yyyyMMddHHmmss}";
            PhotoFilePath =
                Path.Combine("Data", "photos",
                    $"{UniquePhotoReference}.jpg");
        }
 
        public override bool PerformCheck()
        {
            SimulatePhotoCapture();
            bool verified = SimulateFaceVerification();
 
            Status = verified
                ? VerificationStatus.Approved
                : VerificationStatus.Rejected;
 
            SaveMetadataToJson();
            ShowResultInTerminal();
 
            return Status == VerificationStatus.Approved;
        }
 
        private void SimulatePhotoCapture()
        {
            Console.WriteLine("\n📸 Capturing photo...");
            System.Threading.Thread.Sleep(500);
 
            Directory.CreateDirectory(
                Path.Combine("Data", "photos"));
 
            File.WriteAllText(PhotoFilePath,
                $"[Simulated photo - {UniquePhotoReference}]");
 
            Console.WriteLine($"✓ Photo captured: {UniquePhotoReference}");
        }
 
        private bool SimulateFaceVerification()
        {
            Console.WriteLine("🔍 Verifying identity...");
            System.Threading.Thread.Sleep(500);
 
            Random random = new Random();
            return random.Next(0, 100) < 90;
        }
 
        private void ShowResultInTerminal()
        {
            string statusText = Status == VerificationStatus.Approved
                ? "✅ VERIFIED" : "❌ NOT VERIFIED";
 
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║       PHOTO VERIFICATION RESULT      ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Status:   {statusText,-29}║");
            Console.WriteLine($"║ Type:     {VerificationType,-29}║");
            Console.WriteLine($"║ Ref:      {UniquePhotoReference,-29}║");
            Console.WriteLine($"║ File:     {PhotoFilePath,-29}║");
            Console.WriteLine($"║ Time:     {Timestamp:dd.MM.yyyy HH:mm,-29}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
 
            if (Status == VerificationStatus.Rejected)
            {
                Console.WriteLine("\n🚫 Identity verification FAILED!");
                Console.WriteLine("   Driver cannot start shift.");
            }
        }
 
        private void SaveMetadataToJson()
        {
            try
            {
                Directory.CreateDirectory("Data");
                string path = Path.Combine(
                    "Data",
                    $"photo_verification_{DriverId}_{Timestamp:yyyyMMddHHmmss}.json");
 
                var metadata = new
                {
                    VerificationId = Id,
                    DriverId = DriverId.ToString(),
                    UniquePhotoReference,
                    PhotoFilePath,
                    VerificationType = VerificationType.ToString(),
                    Status = Status.ToString(),
                    Timestamp,
                    IsVerified = Status == VerificationStatus.Approved
                };
 
                File.WriteAllText(path,
                    JsonSerializer.Serialize(metadata,
                        new JsonSerializerOptions { WriteIndented = true }));
 
                Console.WriteLine($"💾 Verification metadata saved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not save metadata: {ex.Message}");
            }
        }
 
        public override string GetCheckResult()
        {
            string statusText = Status == VerificationStatus.Approved
                ? "VERIFIED ✅" : "NOT VERIFIED ❌";
 
            return $"Photo Verification [{statusText}] | " +
                   $"Type: {VerificationType} | " +
                   $"Ref: {UniquePhotoReference} | " +
                   $"Time: {Timestamp:HH:mm}";
        }
    }
}
 