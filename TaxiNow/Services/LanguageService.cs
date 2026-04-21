using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TaxiNow.Enums;
using TaxiNow.Interfaces;

namespace TaxiNow.Services
{
    public class LanguageService : ILanguageProvider
    {
        private Language _currentLanguage;
        private Dictionary<string, string> _translations = new Dictionary<string, string>();
        private readonly string _dataPath;

        public Language CurrentLanguage => _currentLanguage;

        public LanguageService(string dataPath = "Data")
        {
            _dataPath = dataPath;
            SetLanguage(Language.Norwegian);
        }

        public void SetLanguage(Language language)
        {
            _currentLanguage = language;
            string fileName = language == Language.Norwegian
                ? "no.json" : "en.json";

            // Prøv AppContext.BaseDirectory først
            string filePath = Path.Combine(
                AppContext.BaseDirectory, "Data", fileName);

            // Hvis ikke funnet, prøv relativ sti
            if (!File.Exists(filePath))
                filePath = Path.Combine("Data", fileName);

            // Hvis fortsatt ikke funnet, prøv prosjektmappen
            if (!File.Exists(filePath))
                filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Data", fileName);

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                _translations = JsonSerializer
                                    .Deserialize<Dictionary<string, string>>(json)
                                ?? new Dictionary<string, string>();
            }
            else
            {
                Console.WriteLine(
                    $"Warning: Language file not found: {filePath}");
                _translations = new Dictionary<string, string>();
            }
        }

        public string GetText(string key)
        {
            if (_translations.TryGetValue(key, out string? value))
                return value;

            return $"[{key}]";
        }

        public static Language ChooseLanguage()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════╗");
            Console.WriteLine("║   Welcome  /  Velkommen      ║");
            Console.WriteLine("╠══════════════════════════════╣");
            Console.WriteLine("║  1. Norsk                    ║");
            Console.WriteLine("║  2. English                  ║");
            Console.WriteLine("╚══════════════════════════════╝");
            Console.Write("Velg / Choose: ");

            string? choice = Console.ReadLine()?.Trim();
            return choice == "2" ? Language.English : Language.Norwegian;
        }
    }
}