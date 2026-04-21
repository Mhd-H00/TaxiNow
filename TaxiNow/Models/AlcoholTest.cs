using System;
using System.IO;
using System.Text.Json;
using TaxiNow.Enums;
 
namespace TaxiNow.Models
{
    public class AlcoholTest : SafetyCheck
    {
        private double _bloodAlcoholLevel;
        private string _testDeviceId = string.Empty;
 
        public const double LegalLimit = 0.2;
        public const double DangerLimit = 0.5;
 
        public double BloodAlcoholLevel
        {
            get => _bloodAlcoholLevel;
            private set
            {
                if (value < 0)
                    throw new ArgumentException(
                        "Blood alcohol level cannot be negative.",
                        nameof(BloodAlcoholLevel));
                _bloodAlcoholLevel = value;
            }
        }
 
        public string TestDeviceId
        {
            get => _testDeviceId;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Test device ID cannot be empty.",
                        nameof(TestDeviceId));
                _testDeviceId = value;
            }
        }
 
        public AlcoholTest(int id, DriverId driverId,
            string testDeviceId = "ALCO-DEVICE-001")
            : base(id, driverId)
        {
            TestDeviceId = testDeviceId;
        }
 
        public override bool PerformCheck()
        {
            BloodAlcoholLevel = ReadFromDeviceOrSimulate();
            Status = BloodAlcoholLevel < LegalLimit
                ? VerificationStatus.Approved
                : VerificationStatus.Rejected;
 
            ShowResultInTerminal();
            SaveResultToJson();
 
            return Status == VerificationStatus.Approved;
        }
 
        private double ReadFromDeviceOrSimulate()
        {
            string deviceFilePath = Path.Combine(
                "Data", $"alcohol_device_{DriverId}.json");
 
            if (File.Exists(deviceFilePath))
            {
                try
                {
                    string json = File.ReadAllText(deviceFilePath);
                    var deviceData = JsonSerializer.Deserialize
<AlcoholDeviceData>(json);
 
                    if (deviceData is not null && deviceData.IsValid)
                    {
                        Console.WriteLine(
                            $"📡 Reading from device: {TestDeviceId}");
                        return deviceData.BACLevel;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine(
                        "⚠️  Could not read device file. Simulating...");
                }
            }
 
            Console.WriteLine("🔬 Simulating alcohol test...");
            Random random = new Random();
            return Math.Round(random.NextDouble() * 0.4, 3);
        }
 
        private void ShowResultInTerminal()
        {
            string statusText = Status == VerificationStatus.Approved
                ? "✅ APPROVED" : "❌ REJECTED";
 
            string level = BloodAlcoholLevel < LegalLimit ? "Safe" :
                           BloodAlcoholLevel < DangerLimit ? "Warning" :
                           "Danger";
 
            Console.WriteLine("\n╔══════════════════════════════════╗");
            Console.WriteLine("║         ALCOHOL TEST RESULT      ║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine($"║ Status:   {statusText,-23}║");
            Console.WriteLine($"║ BAC:      {BloodAlcoholLevel:F3} ‰{string.Empty,-20}║");
            Console.WriteLine($"║ Level:    {level,-23}║");
            Console.WriteLine($"║ Limit:    {LegalLimit:F1} ‰{string.Empty,-22}║");
            Console.WriteLine($"║ Device:   {TestDeviceId,-23}║");
            Console.WriteLine($"║ Time:     {Timestamp:dd.MM.yyyy HH:mm,-23}║");
            Console.WriteLine("╚══════════════════════════════════╝");
 
            if (Status == VerificationStatus.Rejected)
            {
                Console.WriteLine("\n🚫 Driver is BLOCKED from starting shift!");
                Console.WriteLine("   Please contact your supervisor.");
            }
        }
 
        private void SaveResultToJson()
        {
            try
            {
                Directory.CreateDirectory("Data");
                string path = Path.Combine(
                    "Data", $"alcohol_test_{DriverId}_{Timestamp:yyyyMMddHHmmss}.json");
 
                var result = new
                {
                    TestId = Id,
                    DriverId = DriverId.ToString(),
                    BloodAlcoholLevel,
                    LegalLimit,
                    Status = Status.ToString(),
                    TestDeviceId,
                    Timestamp,
                    IsApproved = Status == VerificationStatus.Approved
                };
 
                File.WriteAllText(path,
                    JsonSerializer.Serialize(result,
                        new JsonSerializerOptions { WriteIndented = true }));
 
                Console.WriteLine($"💾 Test result saved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Could not save result: {ex.Message}");
            }
        }
 
        public override string GetCheckResult()
        {
            string statusText = Status == VerificationStatus.Approved
                ? "APPROVED ✅" : "REJECTED ❌";
 
            return $"Alcohol Test [{statusText}] | " +
                   $"BAC: {BloodAlcoholLevel:F3} ‰ | " +
                   $"Limit: {LegalLimit:F1} ‰ | " +
                   $"Device: {TestDeviceId} | " +
                   $"Time: {Timestamp:HH:mm}";
        }
 
        private class AlcoholDeviceData
        {
            public double BACLevel { get; set; }
            public bool IsValid { get; set; }
            public string DeviceId { get; set; } = string.Empty;
        }
    }
}