# 🚕 TaxiNow

![PinkTaxi](./Images/PinkTaxi.png)

# 🚕 TaxiNow

[![.NET Build and Test](https://github.com/Mhd-H00/TaxiNow/actions/workflows/main.yml/badge.svg?branch=MainTaxiNow)](https://github.com/Mhd-H00/TaxiNow/actions/workflows/main.yml)

![PinkTaxi](./Images/PinkTaxi.png)

## 👥 Bidragsytere 
- Mohammad Hoori (Team Lead, utvikler) <br>  
- Mobin Aryan (GitHub ansvarlig, utvikler) <br>  
- Kristian Spikkeland  (Test ansvarlig, utvikler) <br>  

## 💻 Installasjon
Prosjektet er satt opp med .net 10 <br>  
Github repositoriet kan klones med følgende git komando: <br>  
git clone https://github.com/Mhd-H00/TaxiNow.git <br>

## ▶️ Kjøring
- Åpne slnx fil i Visual Studio eller Rider
- Sett TaxiNow som startup project
- Kjør programmet ved å klikke på start knappen eller bruk terminal med kommando: dotnet run --project TaxiNow
- Testen kjøres ved å velge Run Tests eller bruke terminal med kommando: dotnet test
- Programmet vil ved oppstart bli beriket med dummy data. Bruk følgende brukere for å teste programflyt: <br> 
    - Jan, admin rettigheter
    - Kjell, kunde rettigheter
    - Per, sjåfør 

## 🌿 Grener
Prosjektet er delt inn i følgende hovedgrener: <br>
- feature/projectlead-core (Mohammads gren)
- feature/utviklergitansvarlig-core (Mobins gren)
- feature/utviklertester-core (Kristians gren)

## 🔄 Kontinuerlig integrasjon (CI)

Prosjektet benytter GitHub Actions for automatisert bygging
og testing av applikasjonen.

Ved endringer i MainTaxiNow eller ved opprettelse og
oppdatering av pull requests kjøres følgende prosess automatisk:

- Installasjon av .NET 10 SDK
- Gjenoppretting av prosjektavhengigheter
- Kompilering av applikasjonen
- Kjøring av automatiserte enhetstester med xUnit og Moq
- Rapportering av resultatene

Formålet er å redusere manuelle kontrolloppgaver,
oppdage feil tidlig og forbedre kodekvaliteten gjennom
automatisering av utviklingsprosessen.

[Se GitHub Actions](https://github.com/Mhd-H00/TaxiNow/actions)

### ⚡ Optimalisering av CI-prosessen

CI-prosessen er videreutviklet med fokus på
automatisering, ressursutnyttelse og effektivitet.

Implementerte forbedringer:

- Gjenbruk av NuGet-avhengigheter gjennom caching.
- Filtrering av dokumentasjonsendringer.
- Automatisk kansellering av utdaterte kjøringer.
- Tidsbegrensning for automatiserte prosesser.
- Oppdatering av GitHub Actions til nyere versjoner.

#### Verifiserte resultater

- 61 av 61 enhetstester bestått.
- 0 kompileringsfeil.
- 0 kompileringsadvarsler.
- Omtrent 41 MB avhengigheter gjenbrukt fra cache.
- Siste målte kjøretid: 39 sekunder.

Videre optimalisering baseres på måling, analyse
og evaluering av automatiseringsprosessen.

## 📦 Avhengigheter
Prosjektet har følgende avhengigheter 
- Xunit, testbibliotek 
- Moq, bibliotek for å abstrahere bort avhengigheter i tester  

## 📖 Om løsningen

TaxiNow er en utfordrer i taxi markedet som tilbyr muligheten til å bestille kvinnelige sjåfører også kalt "Pink taxi". <br>
Løsningen er bygget opp med et sterkt fokus på sikkerhet, og kunde skal være trygg på at deres behov er ivaretatt. <br>
Det er utviklet egne brukergrensesnitt for kunder, sjåfører og administratorer. Hvilket brukergrensesnitt som blir vist, <br>
blir styrt av en påloggingen. Påloggingen fungerer slik at man skriver inn sitt registrerte navn, <br>
deretter sjekker programmet om det finnes en bruker med samme navn, om det finnes en bruker med tilsvarende navn, <br>
blir man bedt om å skrive inn sin brukerId i tillegg. <br>

### 🧑 TaxiNow kunde meny
Kundemenyen hos TaxiNow er bygget opp med søkefunksjonelitet der man kan hente alle tilgjengelige sjåfører, <br>
alle tilgjengelige kvinnelige sjåfører eller søke etter bestemte biltyper med tilgjengelige sjåfører. <br>

Etter at kunden har funnet den sjåføren som kunden ønsker å reise med kan kunden booke taxi. <br>
Det er satt opp logikk som gjør at kunden ikke kan booke om kunden selv er svartelistet. <br>

### 🔑 TaxiNow admin meny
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

### 🚗 TaxiNow sjåfør meny
Sjåfører har følgende valg:
- Se tretthetsstauts
- Se tilgjengelige bestillinger
- Se kjøretøyinfo
- Se min ytelse
- Start/avslutt vakt
- Se verifiseringshistorikk  
- Logg ut (q)

## 🏛️ Arkitektur
Prosjektet er delt i flere lag: <br>
- Application, inneholder konsoll skriving og logikken rundt det bruker ser
- Models, inneholder domeneklassene
- Data, inneholder Json repositoriet samt en FileHandler
- Services, inneholder klasser med foretningslogikk

I tillegg er Interfaces og Enums skilt ut i egne hovedmapper.



# 🏗️ Prosjektstruktur

```mermaid
C4Component
    title Component Diagram: TaxiNow Project Structure

    Container_Boundary(core, "TaxiNow (Main Application)") {
        Component(prog, "Program.cs", "C# / .NET", "Entry point: Coordinates system startup and dependency injection")
        
        Component(srv, "Services Layer", "15+ Service Files", "BookingService, DriverService, CustomerService, VehicleService, VerificationService, EmergencyService, RPARefundService, FatigueMonitoringService, SpeedMonitoringService, PassengerVerificationService, LanguageService, BlacklistService, TripOfferService, ScheduledBookingService, IncidentReportService")
        
        Component(app, "Application Layer", "6 Files", "AdminMainApp, AdminDriverApp, AdminCustomerApp, CustomerApp, SearchAndBookingApp, DriverApp")
        
        Component(mdl, "Models Layer", "20+ Files", "User(abstract), Driver, Customer, Admin, Vehicle(abstract), StandardCar, SevenSeaterCar, MiniBus, Booking, Trip, AlcoholTest, PhotoVerification, SafetyCheck(abstract), EmergencyAlert, RefundRequest, AllergyProfile, PassengerVerification, FatigueLog, SpeedLog, IncidentReport")
        
        Component(iface, "Interfaces", "9 Files", "IRepository, ISafetyCheck, IBookable, ILanguageProvider, IAllergyAware, IRefundProcessor, IReportable, IVehicleCalculator, IAlertable")
        
        Component(enm, "Enums", "9 Files", "TaxiType, Language, BookingStatus, TripStatus, AllergyType, VerificationStatus, Gender, UserRole, EmergencyType, RefundStatus")
        
        Component(data, "Data Access", "JsonRepository + FileHandler", "Generic JsonRepository<T> handles all JSON persistence for customers, drivers, vehicles, bookings")
        
        Component(lang, "Language Files", "no.json + en.json", "Full Norwegian and English translation support")
    }

    Container_Boundary(tests, "TaxiNow.Tests") {
        Component(tst, "Unit Tests", "53 Tests / 8 Files", "CustomerTests, DriverTests, BookingTests, VehicleTests, RefundTests, AdminTests, LoginTests, FatigueTests using xUnit and Moq")
    }

    Rel(prog, app, "Creates and starts", "Dependency Injection")
    Rel(prog, srv, "Initializes", "Service setup")
    Rel(app, srv, "Calls", "Business logic")
    Rel(srv, mdl, "Uses", "Domain models")
    Rel(srv, data, "Persists", "JSON File I/O")
    Rel(mdl, iface, "Implements", "Contracts")
    Rel(mdl, enm, "Uses", "Type definitions")
    Rel(app, lang, "Reads", "Language support")
    Rel(tst, srv, "Tests", "Logic validation")
    Rel(tst, mdl, "Tests", "Model validation")
```

## 📁 Mappestruktur

```
TaxiNow/
├── 🚀 Program.cs
├── 📋 TaxiNow.slnx
├── 📄 README.md
│
├── 🖥️ Application/
│   ├── Admin/
│   │   ├── AdminMainApp.cs
│   │   ├── AdminDriverApp.cs
│   │   └── AdminCustomerApp.cs
│   ├── Customer/
│   │   ├── CustomerApp.cs
│   │   └── SearchAndBookingApp.cs
│   ├── Driver/
│   │   └── DriverApp.cs
│   ├── Dummy/
│   │   └── SeedApplication.cs
│   └── Shared/
│       ├── ApplicationBase.cs
│       ├── Parser.cs
│       └── UserLogin.cs
│
├── 🏗️ Models/
│   ├── Users/
│   │   ├── User.cs          ← Abstract
│   │   ├── Customer.cs
│   │   ├── Driver.cs
│   │   └── Admin.cs
│   ├── Vehicle/
│   │   ├── Vehicle.cs       ← Abstract
│   │   ├── StandardCar.cs
│   │   ├── SevenSeaterCar.cs
│   │   └── MiniBus.cs
│   ├── Booking.cs
│   ├── Trip.cs
│   ├── AlcoholTest.cs
│   ├── PhotoVerification.cs
│   ├── SafetyCheck.cs       ← Abstract
│   ├── EmergencyAlert.cs
│   ├── RefundRequest.cs
│   ├── AllergyProfile.cs
│   ├── PassengerVerification.cs
│   ├── FatigueLog.cs
│   ├── SpeedLog.cs
│   └── IncidentReport.cs
│
├── ⚙️ Services/
│   ├── BookingService.cs
│   ├── DriverService.cs
│   ├── CustomerService.cs
│   ├── VehicleService.cs
│   ├── VerificationService.cs
│   ├── EmergencyService.cs
│   ├── RPARefundService.cs
│   ├── FatigueMonitoringService.cs
│   ├── SpeedMonitoringService.cs
│   ├── PassengerVerificationService.cs
│   ├── LanguageService.cs
│   ├── BlacklistService.cs
│   ├── TripOfferService.cs
│   ├── ScheduledBookingService.cs
│   ├── IncidentReportService.cs
│   └── UserService.cs
│
├── 🔌 Interfaces/
│   ├── IRepository.cs
│   ├── ISafetyCheck.cs
│   ├── IBookable.cs
│   ├── ILanguageProvider.cs
│   ├── IAllergyAware.cs
│   ├── IRefundProcessor.cs
│   ├── IReportable.cs
│   ├── IVehicleCalculator.cs
│   └── IAlertable.cs
│
├── 📊 Enums/
│   ├── TaxiType.cs
│   ├── Language.cs
│   ├── BookingStatus.cs
│   ├── TripStatus.cs
│   ├── AllergyType.cs
│   ├── VerificationStatus.cs
│   ├── Gender.cs
│   ├── UserRole.cs
│   └── EmergencyType.cs
│
├── 💾 Data/
│   ├── JsonRepository.cs
│   ├── FileHandler.cs
│   ├── no.json              ← Norsk språkfil
│   └── en.json              ← Engelsk språkfil
│
└── 🧪 TaxiNow.Tests/
    └── Tests/
        ├── CustomerTests.cs
        ├── DriverTests.cs
        ├── BookingTests.cs
        ├── VehicleTests.cs
        ├── RefundTests.cs
        ├── AdminTests.cs
        ├── LoginTests.cs
        └── FatigueTests.cs
```
