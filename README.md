# SINDROM Pharmacy Management System

**Project by Saif Yousuf**

A Windows desktop application for pharmacy product browsing, cart and order workflows, staff operations, and administrator management. The interface uses a light silver workspace with navy surfaces and blue accents.

## Features

- Separate customer, employee, and administrator access flows
- Product catalog pages, category browsing, and product search
- Shopping cart, order placement flow, and order history
- Admin tools for products, departments, employees, and account management
- Printable product, order, and purchase summary reports
- SQL Server storage for accounts, products, and order data

## Requirements

- Windows
- Visual Studio with the .NET Framework 4.7.2 developer pack
- SQL Server Express (or another SQL Server instance)

## Run the project

1. Open `PMS.sln` in Visual Studio.
2. Restore the NuGet package for `Microsoft.Data.SqlClient` if Visual Studio prompts you.
3. Create the `PharmacyManagementSystem` database and apply the SQL scripts in the `Database` folder in their appropriate order.
4. Update `PMS/App.config` with your SQL Server instance name. The default connection uses Windows authentication and `.\SQLEXPRESS`.
5. Build and run the `PMS` project.

The application expects the database schema used by its forms. Review each migration script before applying it to an existing database.

## Build from the command line

With MSBuild and the .NET Framework targeting pack installed:

```powershell
MSBuild PMS.sln /t:Build /p:Configuration=Release
```

## Repository layout

- `PMS/` — WinForms application source and Sindrom brand assets
- `Database/` — SQL table definitions, seed data, and migration scripts

## Project information

- **Author:** Saif Yousuf
- **Application:** SINDROM Pharmacy Management System
- **Target framework:** .NET Framework 4.7.2
