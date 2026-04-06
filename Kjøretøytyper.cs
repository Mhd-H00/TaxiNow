using System;

namespace TaxiNow
{
    // ══════════════════════════════════════════════════════════════════════════
    // Personbil — standard taxi car
    // Demonstrates: Inheritance, Polymorphism
    // ══════════════════════════════════════════════════════════════════════════
    public class Personbil : Kjøretøy
    {
        private const double GrunntariffPerKm = 12.50;

        public Personbil(
            int id,
            string registreringsnummer,
            string merke,
            string modell,
            int år,
            bool erRøykFri = true,
            bool harDyrehår = false,
            bool harLuftfrisker = true,
            bool erTilgjengelig = true,
            int sjåførId = 0)
            : base(id, registreringsnummer, merke, modell, år,
                   erRøykFri, harDyrehår, harLuftfrisker, erTilgjengelig, sjåførId)
        { }

        public override string HentKjøretøyInfo()
        {
            return $"[Personbil]\n{BaseInfo()}\n  Pris per km: {GrunntariffPerKm:F2} kr";
        }

        public override double BeregnPris(double km)
        {
            if (km <= 0) throw new ArgumentException("Kilometre må være større enn 0.");
            double startpris = 50.0;
            return startpris + km * GrunntariffPerKm;
        }

        // Personbil: max 4 passengers (uses default from base class)
    }

    // ══════════════════════════════════════════════════════════════════════════
    // Minibuss — larger taxi van
    // Demonstrates: Overriding virtual method KanTaPassasjerer
    // ══════════════════════════════════════════════════════════════════════════
    public class Minibuss : Kjøretøy
    {
        private const double GrunntariffPerKm = 18.00;
        public int MaksPassasjerer { get; private set; }

        public Minibuss(
            int id,
            string registreringsnummer,
            string merke,
            string modell,
            int år,
            int maksPassasjerer = 8,
            bool erRøykFri = true,
            bool harDyrehår = false,
            bool harLuftfrisker = true,
            bool erTilgjengelig = true,
            int sjåførId = 0)
            : base(id, registreringsnummer, merke, modell, år,
                   erRøykFri, harDyrehår, harLuftfrisker, erTilgjengelig, sjåførId)
        {
            if (maksPassasjerer < 5 || maksPassasjerer > 16)
                throw new ArgumentOutOfRangeException(nameof(maksPassasjerer), "Minibuss kapasitet må være 5–16.");
            MaksPassasjerer = maksPassasjerer;
        }

        public override string HentKjøretøyInfo()
        {
            return $"[Minibuss]\n{BaseInfo()}\n  Maks passasjerer: {MaksPassasjerer} | Pris per km: {GrunntariffPerKm:F2} kr";
        }

        public override double BeregnPris(double km)
        {
            if (km <= 0) throw new ArgumentException("Kilometre må være større enn 0.");
            double startpris = 80.0;
            return startpris + km * GrunntariffPerKm;
        }

        // Override: Minibuss supports more passengers than the default 4
        public override bool KanTaPassasjerer(int antall)
        {
            return antall >= 1 && antall <= MaksPassasjerer;
        }
    }
}
