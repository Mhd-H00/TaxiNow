using System;

namespace TaxiNow
{
    /// <summary>
    /// Abstract base class for all vehicles in TaxiNow.
    /// OOP: Abstract class, Inheritance, Encapsulation, Polymorphism
    /// </summary>
    public abstract class Kjøretøy
    {
        // ── Private backing fields (Encapsulation) ────────────────────────────
        private int _id;
        private string _registreringsnummer = string.Empty;
        private string _merke = string.Empty;
        private string _modell = string.Empty;
        private int _år;
        private bool _erRøykFri;
        private bool _harDyrehår;
        private bool _harLuftfrisker;
        private bool _erTilgjengelig;
        private int _sjåførId;

        // ── Public properties ─────────────────────────────────────────────────

        public int Id
        {
            get => _id;
            set => _id = value;
        }

        /// <summary>
        /// Registration number — validated and stored in UPPER CASE.
        /// </summary>
        public string Registreringsnummer
        {
            get => _registreringsnummer;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Registreringsnummer kan ikke være tomt.");

                // Remove spaces and convert to uppercase
                string renset = value.Replace(" ", "").ToUpper();

                if (renset.Length < 2 || renset.Length > 10)
                    throw new ArgumentException("Registreringsnummer må være mellom 2 og 10 tegn.");

                _registreringsnummer = renset;
            }
        }

        public string Merke
        {
            get => _merke;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Merke kan ikke være tomt.");
                _merke = value.Trim();
            }
        }

        public string Modell
        {
            get => _modell;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Modell kan ikke være tomt.");
                _modell = value.Trim();
            }
        }

        /// <summary>
        /// Year must be between 2000 and the current year (inclusive).
        /// </summary>
        public int År
        {
            get => _år;
            set
            {
                int inneværendeÅr = DateTime.Now.Year;
                if (value < 2000 || value > inneværendeÅr)
                    throw new ArgumentOutOfRangeException(
                        nameof(År),
                        $"År må være mellom 2000 og {inneværendeÅr}."
                    );
                _år = value;
            }
        }

        public bool ErRøykFri
        {
            get => _erRøykFri;
            set => _erRøykFri = value;
        }

        public bool HarDyrehår
        {
            get => _harDyrehår;
            set => _harDyrehår = value;
        }

        public bool HarLuftfrisker
        {
            get => _harLuftfrisker;
            set => _harLuftfrisker = value;
        }

        public bool ErTilgjengelig
        {
            get => _erTilgjengelig;
            set => _erTilgjengelig = value;
        }

        public int SjåførId
        {
            get => _sjåførId;
            set => _sjåførId = value;
        }

        // ── Constructor ───────────────────────────────────────────────────────
        protected Kjøretøy(
            int id,
            string registreringsnummer,
            string merke,
            string modell,
            int år,
            bool erRøykFri,
            bool harDyrehår,
            bool harLuftfrisker,
            bool erTilgjengelig,
            int sjåførId)
        {
            Id = id;
            Registreringsnummer = registreringsnummer;   // triggers validation
            Merke = merke;
            Modell = modell;
            År = år;                                     // triggers validation
            ErRøykFri = erRøykFri;
            HarDyrehår = harDyrehår;
            HarLuftfrisker = harLuftfrisker;
            ErTilgjengelig = erTilgjengelig;
            SjåførId = sjåførId;
        }

        // ── Abstract methods (must be implemented in subclasses) ──────────────

        /// <summary>
        /// Returns a formatted summary of the vehicle's information.
        /// </summary>
        public abstract string HentKjøretøyInfo();

        /// <summary>
        /// Calculates the price for a trip of the given distance in kilometres.
        /// </summary>
        public abstract double BeregnPris(double km);

        // ── Virtual method (can be overridden in subclasses) ──────────────────

        /// <summary>
        /// Returns true if the vehicle can carry the requested number of passengers.
        /// Default: any vehicle can carry up to 4 passengers.
        /// </summary>
        public virtual bool KanTaPassasjerer(int antall)
        {
            const int standardKapasitet = 4;
            return antall >= 1 && antall <= standardKapasitet;
        }

        // ── Shared helper for subclasses ──────────────────────────────────────

        /// <summary>
        /// Builds a shared base-info string that subclasses can include in HentKjøretøyInfo().
        /// </summary>
        protected string BaseInfo()
        {
            return $"ID: {Id} | {Merke} {Modell} ({År}) | Reg: {Registreringsnummer}" +
                   $"\n  Røykfri: {JaNei(ErRøykFri)} | Dyrehår: {JaNei(HarDyrehår)} | Luftfrisker: {JaNei(HarLuftfrisker)}" +
                   $"\n  Tilgjengelig: {JaNei(ErTilgjengelig)} | SjåførID: {SjåførId}";
        }

        private static string JaNei(bool verdi) => verdi ? "Ja" : "Nei";
    }
}
