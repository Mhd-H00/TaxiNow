# TaxiNow

![PinkTaxi](./Images/PinkTaxi.png)

## Bidragsytere 
- Mohammad Hoori (Team Lead, utvikler) <br>  
- Mobin Aryan (GitHub ansvarlig, utvikler) <br>  
- Kristian Spikkeland  (Test ansvarlig, utvikler) <br>  

## Installasjon
Prosjektet er satt opp med .net 10 <br>  
Github repositoriet kan klones med følgende git komando: <br>  
git clone https://github.com/Mhd-H00/TaxiNow.git <br>

## Kjøring
- Åpne slnx fil i Visual Studio eller Rider
- Sett TaxiNow som startup project
- Kjør programmet ved å klikke på start knappen eller bruk terminal med kommando: dotnet run --project TaxiNow
- Testen kjøres ved å velge Run Tests eller bruke terminal med kommando: dotnet test
- Programmet vil ved oppstart bli beriket med dummy data. Bruk følgende brukere for å teste programflyt: <br> 
    - Jan, admin rettigheter
    - Kjell, kunde rettigheter
    - Per, sjåfør 

## Grener 
Prosjektet er delt inn i følgende hovedgrener: <br>
- feature/projectlead-core (Mohammads gren)
- feature/utviklergitansvarlig-core (Mobins gren)
- feature/utviklertester-core (Kristians gren)


## Avhengigheter
Prosjektet har følgende avhengigheter 
- Xunit, testbibliotek 
- Moq, bibliotek for å abstrahere bort avhengigheter i tester  

## Om løsningen

TaxiNow er en utfordrer i taxi markedet som tilbyr muligheten til å bestille kvinnelige sjåfører også kalt "Pink taxi". <br>
Løsningen er bygget opp med et sterkt fokus på sikkerhet, og kunde skal være trygg på at deres behov er ivaretatt. <br>
Det er utviklet egne brukergrensesnitt for kunder, sjåfører og administratorer. Hvilket brukergrensesnitt som blir vist, <br>
blir styrt av en påloggingen. Påloggingen fungerer slik at man skriver inn sitt registrerte navn, <br>
deretter sjekker programmet om det finnes en bruker med samme navn, om det finnes en bruker med tilsvarende navn, <br>
blir man bedt om å skrive inn sin brukerId i tillegg. <br>

### TaxiNow kunde meny
Kundemenyen hos TaxiNow er bygget opp med søkefunksjonelitet der man kan hente alle tilgjengelige sjåfører, <br>
alle tilgjengelige kvinnelige sjåfører eller søke etter bestemte biltyper med tilgjengelige sjåfører. <br>

Etter at kunden har funnet den sjåføren som kunden ønsker å reise med kan kunden booke taxi. <br>
Det er satt opp logikk som gjør at kunden ikke kan booke om kunden selv er svartelistet. <br>

### TaxiNow admin meny
Admin menyen har valg for om man skal administrere kunder eller sjåfører. <br>
Tanken er på sikt at man kan ha flere administratorer med ulike rettigheter. <br> 
Velger man **kundeadministrator** valget har man flere valg: <br>

- Hent kundeinformasjon 
- Hent loyalitetspoeng 
- Svartelist kunde 
- Legg til ny kunde
- Eller q for å komme tilbake til hovedadministrator siden
 
Velger man derimot **sjåføradministrator** valget får man andre valg: <br> 

- Hen sjåførinformasjon
- Svartelist sjåfør
- Legg til ny sjåfør
- Sjekk om sjåfør er utslitt
- Deaktiver konto
- Aktiver konto

Per dags dato er det ikke lagt til noen egen konto klasse. <br> 
En bolean egenskap kalt IsActiveAccount blir endret mellom true/false om adminstratoren tar et av kontovalgene. <br>

### TaxiNow sjåfør meny
Sjåfører har følgende valg:
- Se tretthetsstauts
- Se tilgjengelige bestillinger
- Se kjøretøyinfo
- Se min ytelse
- Start/avslutt vakt
- Se verifiseringshistorikk  
- Logg ut (q)

## Arkitektur
Prosjektet er delt i flere lag: <br>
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
