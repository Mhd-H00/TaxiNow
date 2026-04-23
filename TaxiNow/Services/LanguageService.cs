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
        public static LanguageService Current { get; private set; } = new LanguageService();

        private Language _currentLanguage;
        private Dictionary<string, string> _translations = new Dictionary<string, string>();
        private readonly string _dataPath;

        public Language CurrentLanguage => _currentLanguage;

        public LanguageService(string dataPath = "")
        {
            _dataPath = string.IsNullOrEmpty(dataPath)
                ? Path.Combine(AppContext.BaseDirectory, "Data")
                : dataPath;
            Current = this;
            SetLanguage(Language.Norwegian);
        }

        public void SetLanguage(Language language)
        {
            _currentLanguage = language;
            string fileName = language == Language.Norwegian
                ? "no.json" : "en.json";

            string filePath = Path.Combine(_dataPath, fileName);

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