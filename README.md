# LibraryManagement – Starter

Solution scaffold for a student WinForms library-management project (.NET 8 / SQL Server / ADO.NET).

## Setup
1. Open `LibraryManagement.sln` in Visual Studio 2022.
2. Restore NuGet packages.
3. Run SQL scripts in order: `Database/01_CreateDatabase.sql`, `02_CreateTables.sql`, then `03_SampleData.sql`.
4. In `LibraryManagement.DAL/DbConnectionFactory.cs`, replace `YOUR_SERVER_NAME` with your SQL Server instance name.
5. Build the solution and run GUI.

## Notes
- Starter scaffold only: CRUD and borrowing workflows are not implemented yet.
- Sample accounts have placeholder passwords and are not usable for secure authentication.
- Connection test is a basic connectivity check.
