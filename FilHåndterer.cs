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
    public class FilHåndterer<T>
    {
        // ── Folder names created at startup ──────────────────────────────────
        private static readonly string[] _mapper = new[]
        {
            "bilder", "opptak", "bevis", "rapporter", "brukere", "bestillinger"
        };

        private static readonly string _loggFil = "filoperasjoner.log";

        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        // ── Constructor: creates all required directories on startup ──────────
        public FilHåndterer()
        {
            OpprettDataMapper();
        }

        // ── Create all required data folders ─────────────────────────────────
        private void OpprettDataMapper()
        {
            foreach (var mappe in _mapper)
            {
                if (!Directory.Exists(mappe))
                {
                    Directory.CreateDirectory(mappe);
                    Console.WriteLine($"[MAPPE] Opprettet: {mappe}/");
                }
            }
        }

        // ── Save any object to a JSON file ────────────────────────────────────
        public void LagreObjekt(T objekt, string filsti)
        {
            try
            {
                // Ensure parent directory exists
                string? mappe = Path.GetDirectoryName(filsti);
                if (!string.IsNullOrEmpty(mappe) && !Directory.Exists(mappe))
                    Directory.CreateDirectory(mappe);

                string json = JsonSerializer.Serialize(objekt, _jsonOptions);
                File.WriteAllText(filsti, json);

                string melding = $"Fil lagret: {filsti}";
                Console.WriteLine($"[LAGRET] ✓ {melding}");
                LoggOperasjon("LAGRET", filsti);
            }
            catch (Exception ex)
            {
                string feilMelding = $"Feil ved lagring til '{filsti}': {ex.Message}";
                Console.WriteLine($"[FEIL] {feilMelding}");
                LoggOperasjon("FEIL-LAGRING", filsti, ex.Message);
            }
        }

        // ── Load any object from a JSON file ─────────────────────────────────
        public T? LastObjekt(string filsti)
        {
            try
            {
                if (!File.Exists(filsti))
                {
                    Console.WriteLine($"[ADVARSEL] Filen finnes ikke: {filsti}");
                    LoggOperasjon("IKKE-FUNNET", filsti);
                    return default;
                }

                string json = File.ReadAllText(filsti);
                T? objekt = JsonSerializer.Deserialize<T>(json, _jsonOptions);

                Console.WriteLine($"[LASTET] ✓ Fil lastet: {filsti}");
                LoggOperasjon("LASTET", filsti);

                return objekt;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"[FEIL] Ugyldig JSON i '{filsti}': {ex.Message}");
                LoggOperasjon("FEIL-PARSING", filsti, ex.Message);
                return default;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FEIL] Kunne ikke laste '{filsti}': {ex.Message}");
                LoggOperasjon("FEIL-LASTING", filsti, ex.Message);
                return default;
            }
        }

        // ── Log all file operations with timestamp ────────────────────────────
        private void LoggOperasjon(string operasjon, string filsti, string? ekstraInfo = null)
        {
            try
            {
                string tidsstempel = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string loggLinje = ekstraInfo != null
                    ? $"[{tidsstempel}] {operasjon} | {filsti} | {ekstraInfo}"
                    : $"[{tidsstempel}] {operasjon} | {filsti}";

                File.AppendAllText(_loggFil, loggLinje + Environment.NewLine);
            }
            catch
            {
                // Logging should never crash the application
            }
        }
    }
}
