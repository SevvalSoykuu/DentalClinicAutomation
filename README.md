# ClinicalProject

A hospital/clinic management desktop application built with C# Windows Forms and SQL Server.

This is a learning project. I first built the application in a simple way, with data access written directly inside the forms. I am now refactoring it, module by module, into a layered architecture to understand in practice why separation of concerns matters.

## Features

- **Patients:** patient records, patient files and patient selection
- **Appointments:** scheduling, duration calculation, soft delete and linking to patient files
- **Employees:** employee management and payment tracking
- **Suppliers:** supplier management and accounting
- **Stock:** stock listing and entry
- **Expenses:** categories and date range filtering
- **Daily tracking:** a small task tracker with duration and fee calculation
- **Definitions:** lookup data such as expense categories and employee types

## Tech Stack

- C# / Windows Forms
- SQL Server
- ADO.NET with stored procedures
- ClosedXML (Excel export)
- DevExpress components (some forms)

## Architecture (in progress)

| Layer | Responsibility |
|---|---|
| `ClinicalProject.View` | Windows Forms UI |
| `Clinical.Orchestration` | Methods called by the UI, which use the Business layer |
| `Clinical.Business` | SQL connections and stored procedure calls |
| `Clinical.Types` | Contract classes for data and filters |

Flow: `View → Orchestration → Business → SQL Server`

## Refactoring Progress

- [x] Build the modules in their initial form
- [x] Move the patient form (`frmPatien`) to the layered structure
- [ ] Move appointments to the layered structure (in progress)
- [ ] Move the remaining modules
- [ ] Apply SOLID principles further (repository/service separation, dependency injection)
- [ ] Build an ASP.NET Core Web API
- [ ] Add a web frontend (optional)

## Conventions

- Stored procedures use the `sel_`, `insert_`, `upt_` and `del_` prefixes.
- Records are soft deleted (`Status = 1` active, `Status = 0` deleted).

## Getting Started

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Create a SQL Server database named `Hastane` with the required tables and stored procedures.
4. Update the connection string for your own SQL Server instance.
5. Restore the NuGet packages, then build and run. Some forms require DevExpress to be installed.
