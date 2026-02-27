# GST Billing (ASP.NET Core MVC + SQL Server)

A simple GST billing application built with **C# ASP.NET Core MVC** and **SQL Server (EF Core)**.

## Features
- Create customers/products (seed data included)
- Create GST invoices with multiple line items
- Automatic GST and grand total calculation
- Invoice list and printable invoice details

## Tech Stack
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server

## Setup
1. Install .NET 8 SDK and SQL Server.
2. Update connection string in `appsettings.json` if needed.
3. Run EF migrations:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
4. Run app:
   ```bash
   dotnet run
   ```
5. Open `https://localhost:5001` or shown URL.

## Database
Connection string default:

`Server=localhost;Database=GSTBillingDb;Trusted_Connection=True;TrustServerCertificate=True;`
