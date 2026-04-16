using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Enums;
using TaxiNow.Interfaces;

namespace TaxiNow.Models
{
    public class AllergyProfile : IAllergyAware
    {
        private List<AllergyType> _allergies = new List<AllergyType>();
        private string _additionalNotes = string.Empty;

        public int Id { get; set; }
        public CustomerId CustomerId { get; set; }
        public DateTime LastUpdated { get; private set; } = DateTime.UtcNow;

        public string AdditionalNotes
        {
            get => _additionalNotes;
            set
            {
                _additionalNotes = value ?? string.Empty;
                LastUpdated = DateTime.UtcNow;
            }
        }

        public AllergyProfile(int id, CustomerId customerId)
        {
            Id = id;
            CustomerId = customerId;
        }

        public void AddAllergy(AllergyType allergy)
        {
            if (!_allergies.Contains(allergy))
            {
                _allergies.Add(allergy);
                LastUpdated = DateTime.UtcNow;
                Console.WriteLine($"✓ Allergy added: {allergy}");
            }
            else
            {
                Console.WriteLine($"⚠️  Allergy already registered: {allergy}");
            }
        }

        public void RemoveAllergy(AllergyType allergy)
        {
            if (_allergies.Contains(allergy))
            {
                _allergies.Remove(allergy);
                LastUpdated = DateTime.UtcNow;
                Console.WriteLine($"✓ Allergy removed: {allergy}");
            }
            else
            {
                Console.WriteLine($"⚠️  Allergy not found: {allergy}");
            }
        }

        public bool HasAllergy(AllergyType allergy)
            => _allergies.Contains(allergy);

        public bool HasAnyAllergy()
            => _allergies.Any();

        public List<AllergyType> GetAllergies()
            => new List<AllergyType>(_allergies);

        public string GetAllergyList()
        {
            if (!HasAnyAllergy())
                return "No allergies registered.";

            return string.Join(", ", _allergies.Select(a => a.ToString()));
        }

        public bool IsVehicleCompatible(Vehicle vehicle)
        {
            if (!HasAnyAllergy())
                return true;

            if (HasAllergy(AllergyType.Smoke) && !vehicle.IsSmokeFree)
                return false;

            if (HasAllergy(AllergyType.PetHair) && vehicle.HasPetHair)
                return false;

            if (HasAllergy(AllergyType.AirFreshener) && vehicle.HasAirFreshener)
                return false;

            if (HasAllergy(AllergyType.Perfume) &&
                vehicle is MiniBus miniBus && !miniBus.IsAirConditioned)
                return false;

            return true;
        }

        public void ShowAllergyWarningToDriver(Driver driver)
        {
            if (!HasAnyAllergy())
                return;

            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║       ⚠️  ALLERGY WARNING             ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║  Driver: {driver.Name,-29}║");
            Console.WriteLine("║  This passenger has allergies:       ║");
            Console.WriteLine("╠══════════════════════════════════════╣");

            foreach (var allergy in _allergies)
            {
                string warning = allergy switch
                {
                    AllergyType.Perfume =>
                        "❌ No strong perfume please",
                    AllergyType.Smoke =>
                        "❌ Car must be smoke-free",
                    AllergyType.AirFreshener =>
                        "❌ Remove air fresheners",
                    AllergyType.PetHair =>
                        "❌ Car must be pet hair-free",
                    AllergyType.Food =>
                        "❌ No food in the car",
                    _ => $"❌ {allergy}"
                };
                Console.WriteLine($"║  {warning,-38}║");
            }

            if (!string.IsNullOrWhiteSpace(AdditionalNotes))
                Console.WriteLine($"║  Note: {AdditionalNotes,-32}║");

            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine("\nPress any key to confirm you understand...");
            Console.ReadKey();
        }

        public void ShowProfile()
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║          ALLERGY PROFILE             ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Customer:  {CustomerId,-28}║");
            Console.WriteLine($"║ Allergies: {GetAllergyList(),-28}║");

            if (!string.IsNullOrWhiteSpace(AdditionalNotes))
                Console.WriteLine($"║ Notes:     {AdditionalNotes,-28}║");

            Console.WriteLine($"║ Updated:   {LastUpdated:dd.MM.yyyy HH:mm,-28}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
        }

        public void SaveToJson(string dataPath = "Data")
        {
            try
            {
                Directory.CreateDirectory(dataPath);
                string path = Path.Combine(
                    dataPath, $"allergy_profile_{CustomerId}.json");

                var data = new
                {
                    Id,
                    CustomerId = CustomerId.ToString(),
                    Allergies = _allergies
                        .Select(a => a.ToString()).ToList(),
                    AdditionalNotes,
                    LastUpdated
                };

                File.WriteAllText(path,
                    JsonSerializer.Serialize(data,
                        new JsonSerializerOptions { WriteIndented = true }));

                Console.WriteLine("💾 Allergy profile saved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not save allergy profile: {ex.Message}");
            }
        }

        public static AllergyProfile? LoadFromJson(
            CustomerId customerId, string dataPath = "Data")
        {
            try
            {
                string path = Path.Combine(
                    dataPath, $"allergy_profile_{customerId}.json");

                if (!File.Exists(path))
                    return null;

                string json = File.ReadAllText(path);
                var data = JsonSerializer.Deserialize
                    <AllergyProfileData>(json);

                if (data == null) return null;

                var profile = new AllergyProfile(data.Id, customerId);
                profile.AdditionalNotes = data.AdditionalNotes;

                foreach (var allergyStr in data.Allergies)
                {
                    if (Enum.TryParse<AllergyType>(allergyStr, out var allergy))
                        profile.AddAllergy(allergy);
                }

                Console.WriteLine("✓ Allergy profile loaded.");
                return profile;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not load allergy profile: {ex.Message}");
                return null;
            }
        }

        private class AllergyProfileData
        {
            public int Id { get; set; }
            public string CustomerId { get; set; } = string.Empty;
            public List<string> Allergies { get; set; } = new List<string>();
            public string AdditionalNotes { get; set; } = string.Empty;
            public DateTime LastUpdated { get; set; }
        }
    }
}