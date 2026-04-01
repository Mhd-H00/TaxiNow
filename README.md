# TaxiNow

Utvikling av en drosje app som dekker behov for passasjerer med automatisering av en del av rutiner som trenger menneskelig involvering.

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
