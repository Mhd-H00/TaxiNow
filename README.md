# TaxiNow

## Bidragsytere
- Mohammad Hoori
- Mobin Aryan
- Kristian Spikkeland

## Installasjon
Prosjektet er satt opp med .net 10
Github repositoriet kan klones med følgende git komando:
git clone https://github.com/Mhd-H00/TaxiNow.git 

## Om løsningen

TaxiNow er en utfordrer i taxi markedet som tilbyr muligheten til å bestille kvinnelige sjåfører også kalt "Pink taxi".
Det er utviklet egne brukergrensesnitt for kunder, sjåfører og administratorer. Hvilket brukergrensesnitt som blir vist,
blir styrt av en påloggingen. Påloggingen fungerer slik at man skriver inn sitt registrerte navn, 
deretter sjekker programmet om det finnes en bruker med samme navn, om det finnes en bruker med tilsvarende navn, 
blir man bedt om å skrive inn sin brukerId i tillegg. 

### TaxiNow kunde meny
Kundemenyen hos TaxiNow er bygget opp med søkefunksjonelitet der man kan hente alle tilgjengelige sjåfører,
alle tilgjengelige kvinnelige sjåfører eller søke etter bestemte biltyper med tilgjengelige sjåfører.
Itillegg kan man søke opp nærmest tilgjengelige sjåfør, men per dag dato er det ingen GPS sporing av fjåfører.
En tilfeldig sjåfør blir hentet om kunden tar dette meny valget. 

Etter at kunden har funnet den sjåføren som kunden ønsker å reise med, kan kunden booke taxi.
Det er satt opp logikk som gjør at kunden ikke kan booke svartelistede sjåfører eller få reise om kunden selv er svartelistet.
Videre kan ikke kunden booke en taxi type som tilgjengelig sjåfør ikke har.

### TaxiNow admin meny
Admin menyen har valg for om man skal administrere kunder eller sjåfører.
Tanken er på sikt at man kan ha flere administratorer med ulike rettigheter. 
Velger man kundeadministrator valget har man flere valg:

- Hent kundeinformasjon
- Hent loyalitetspoeng
- Svartelist kunde
- Legg til ny kunde
- Eller q for å komme tilbake til hovedadministrator siden
 
Velger man derimot sjåføradministrator valget får man andre valg:

- Hen sjåførinformasjon
- Svartelist sjåfør
- Legg til ny sjåfør
- Sjekk om sjåfør er utslitt
- Deaktiver konto
- Aktiver konto

Per dags dato er det ikke lagt til noen egen konto klasse. 
En bolean egenskap kalt IsActiveAccount blir endret mellom true/false om adminstratoren tar et av kontovalgene.

### TaxiNow sjåfør meny
Sjåfører har følgende valg:
- Se tretthetsstauts
- Se tilgjengelige bestillinger
- Se kjøretøyinfo
- Se min ytelse
- Start/avslutt vakt
- Logg ut (q)

## Arkitektur
Prosjektet er delt i flere lag:
- Application, inneholder konsoll skriving og logikken rundt det bruker ser
- Models, inneholder domeneklassene
- Data, inneholder Json repositoriet samt en FileHandler
- Services, inneholder klasser med foretningslogikk

I tillegg er Interfaces og Enums skilt ut i egne hovedmapper.




# Project structure

```mermaid
C4Component
    title Component Diagram: TaxiNow Project Structure

    Container_Boundary(core, "TaxiNow (Main Application)") {
        Component(prog, "Program.cs", "C# / .NET", "Entry point: Coordinates system startup")
        
        Component(srv, "Services Layer", "8 Service Files", "Business logic for rides, drivers, and users")
        
        Component(mdl, "Models & Interfaces", "22 Files", "Data structures (11), Abstracts (3), and Contracts (8)")
        
        Component(enm, "Enums Folder", "11 Files", "System constants and status types")
        
        Component(data, "Data Access", "FileHandler.cs", "Handles JSON/CSV file persistence")
    }

    Container_Boundary(tests, "TaxiNow.Tests") {
        Component(tst, "Unit Tests", "8 Files", "Verifies business logic and service edge cases")
    }

    %% Relationships and Data Flow
    Rel(prog, srv, "Invokes", "Calls services")
    Rel(srv, mdl, "Uses", "Data contracts")
    Rel(mdl, enm, "Defines", "Types")
    Rel(srv, data, "Persists", "File I/O")
    Rel(tst, srv, "Tests", "Logic validation")
```
