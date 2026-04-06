using System;
using System.Collections.Generic;

namespace TaxiNow
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("         TaxiNow — Systemstart");
            Console.WriteLine("═══════════════════════════════════════\n");

            // ── Task 1: FilHåndterer — creates folders automatically ──────────
            var filHandler = new FilHåndterer<Personbil>();

            // ── Task 2: Create vehicle objects (abstract class / subclasses) ──
            var bil = new Personbil(
                id: 1,
                registreringsnummer: "ab 12345",   // auto-uppercased → "AB12345"
                merke: "Toyota",
                modell: "Camry",
                år: 2022,
                erRøykFri: true,
                harDyrehår: false,
                harLuftfrisker: true,
                erTilgjengelig: true,
                sjåførId: 42
            );

            var buss = new Minibuss(
                id: 2,
                registreringsnummer: "CD67890",
                merke: "Mercedes",
                modell: "Sprinter",
                år: 2021,
                maksPassasjerer: 8,
                sjåførId: 7
            );

            // ── Polymorphism: treat all as Kjøretøy ───────────────────────────
            var kjøretøyliste = new List<Kjøretøy> { bil, buss };
            Console.WriteLine("\n── Kjøretøyinfo (polymorfisme) ─────────────");
            foreach (var k in kjøretøyliste)
            {
                Console.WriteLine(k.HentKjøretøyInfo());
                Console.WriteLine($"  Pris for 10 km: {k.BeregnPris(10):F2} kr");
                Console.WriteLine($"  Kan ta 6 passasjerer: {k.KanTaPassasjerer(6)}");
                Console.WriteLine();
            }

            // ── Task 1: Save to JSON ──────────────────────────────────────────
            Console.WriteLine("\n── Filoperasjoner ──────────────────────────");
            filHandler.LagreObjekt(bil, "brukere/personbil_1.json");

            // ── Task 1: Load from JSON ────────────────────────────────────────
            var lastetBil = filHandler.LastObjekt("brukere/personbil_1.json");
            if (lastetBil != null)
                Console.WriteLine($"  Lastet: {lastetBil.Merke} {lastetBil.Modell} ({lastetBil.Registreringsnummer})");

            // ── Task 1: Graceful handling of missing file ─────────────────────
            filHandler.LastObjekt("brukere/finnes_ikke.json");

            Console.WriteLine("\n═══════════════════════════════════════");
            Console.WriteLine("  Alle operasjoner logget til: filoperasjoner.log");
            Console.WriteLine("═══════════════════════════════════════");
        }
    }
}
