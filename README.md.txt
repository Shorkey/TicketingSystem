# Train Reservation and Ticketing System

Windows Forms app (C#, .NET Framework 4.8) with SQL Server LocalDB.

## Requirements
- Windows with Visual Studio 2019 or 2022
- .NET Framework 4.8
- SQL Server Express LocalDB (comes with the Visual Studio "Data storage and processing" workload)

## Setup
1. Open `TicketingSystem.sln` in Visual Studio.
2. Open View > SQL Server Object Explorer.
3. Expand (localdb)\MSSQLLocalDB, right-click Databases > Add New Database. Name it `TicketingDB`.
4. Right-click TicketingDB > New Query. Paste the contents of `TicketingSystem/Database/CreateTables.sql` and press F5.
5. Open another New Query. Paste `TicketingSystem/Database/SeedData.sql` and press F5.
6. Press F5 to run the application.

## Logins
- Admin: `admin` / `admin123`
- Staff: `staff` / `staff123`

## Notes
If your LocalDB instance has a different name, change `Data Source` in `App.config`.