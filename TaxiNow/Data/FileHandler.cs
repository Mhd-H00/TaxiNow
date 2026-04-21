using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaxiNow
{
    /// <summary>
    /// Generic file handler for saving and loading any object to/from JSON.
    /// Handles folder creation, terminal confirmation, and operation logging.
    /// OOP: Generics, File handling
    /// </summary>
    public class FileHandler<T>
    {
        // ── Folder names created at startup ──────────────────────────────────
        private static readonly string[] _folders = new[]
        {
            "photos", "recordings", "evidence", "reports", "users", "bookings"
        };

        private static readonly string _logFile = "fileoperations.log";

        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        // ── Constructor: creates all required directories on startup ──────────
        public FileHandler()
        {
            CreateDataFolders();
        }

        // ── Create all required data folders ─────────────────────────────────
        private void CreateDataFolders()
        {
            foreach (var folder in _folders)
            {
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                    Console.WriteLine($"[FOLDER] Created: {folder}/");
                }
            }
        }

        // ── Save any object to a JSON file ────────────────────────────────────
        public void SaveObject(T obj, string filePath)
        {
            try
            {
                // Ensure parent directory exists
                string? folder = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string json = JsonSerializer.Serialize(obj, _jsonOptions);
                File.WriteAllText(filePath, json);

                string message = $"File saved: {filePath}";
                Console.WriteLine($"[SAVED] ✓ {message}");
                LogOperation("SAVED", filePath);
            }
            catch (Exception ex)
            {
                string errorMessage = $"Error while saving to '{filePath}': {ex.Message}";
                Console.WriteLine($"[ERROR] {errorMessage}");
                LogOperation("SAVE-ERROR", filePath, ex.Message);
            }
        }

        // ── Load any object from a JSON file ─────────────────────────────────
        public T? LoadObject(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"[WARNING] File does not exist: {filePath}");
                    LogOperation("NOT-FOUND", filePath);
                    return default;
                }

                string json = File.ReadAllText(filePath);
                T? obj = JsonSerializer.Deserialize<T>(json, _jsonOptions);

                Console.WriteLine($"[LOADED] ✓ File loaded: {filePath}");
                LogOperation("LOADED", filePath);

                return obj;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"[ERROR] Invalid JSON in '{filePath}': {ex.Message}");
                LogOperation("PARSE-ERROR", filePath, ex.Message);
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Could not load '{filePath}': {ex.Message}");
                LogOperation("LOAD-ERROR", filePath, ex.Message);
                return default;
            }
        }

        // ── Log all file operations with timestamp ────────────────────────────
        private void LogOperation(string operation, string filePath, string? extraInfo = null)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string logLine = extraInfo != null
                    ? $"[{timestamp}] {operation} | {filePath} | {extraInfo}"
                    : $"[{timestamp}] {operation} | {filePath}";

                File.AppendAllText(_logFile, logLine + Environment.NewLine);
            }
            catch (Exception)
            {
                // Logging should never crash the application
            }
        }
    }
}