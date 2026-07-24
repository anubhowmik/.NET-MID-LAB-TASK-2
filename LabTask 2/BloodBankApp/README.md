# Blood Donation Management System

ASP.NET Core MVC + EF Core (Database-First), built for the CSC4164 assignment.

## What's included
- `Database/BloodBankDB.sql` — run this in SSMS to create `BloodBankDB` with the `Donor` and `Donation` tables (FK relationship + optional seed data).
- `Models/Donor.cs`, `Models/Donation.cs`, `Models/BloodBankDBContext.cs` — entity classes and DbContext (written to match exactly what `dotnet ef dbcontext scaffold` would generate from the database above).
- `Controllers/DonorController.cs` — full Donor CRUD (Create, Read, Edit, Delete), server-side validation only.
- `Controllers/DonationController.cs` — basic Donation Create/Delete so you have data to test the reports.
- `Controllers/ReportsController.cs` + `Views/Reports/*` — the 4 required LINQ features:
  1. Filter donors by blood group
  2. Donors sorted by LastDonationDate (most recent first)
  3. Each donor with total donation count
  4. Total volume of blood collected
- All views use plain HTML `<form>`/`<input>` elements and Razor `@` syntax — no `asp-for`/tag helpers anywhere (`_ViewImports.cshtml` intentionally omits `@addTagHelper`).
- No client-side validation: forms have `novalidate`, and no jQuery/validation scripts are referenced anywhere.

## How to run it — step by step
See the setup steps below. Once running, the app starts on the Donor list page.
