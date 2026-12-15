# SmileDesk

A Windows desktop app for a single-dentist clinic: patients, treatments, appointments and payments.

![SmileDesk dashboard](screenshot.png)

## What it does

- Patients with search by name or phone and allergy notes.
- The treatment price list.
- Appointments with an overlap check and the clinic's opening hours.
- Payments in instalments with the remaining balance and a printed receipt.
- An Admin dashboard with a monthly revenue chart and a CSV export of payments.

There are two roles: the Admin (the dentist) uses everything, and the Receptionist works with patients, appointments and payments, without the dashboard, the price list, users, the export or deleting payments.

## Demo accounts

- `admin` / `admin123` (Admin)
- `reception` / `reception123` (Receptionist)

## Building and running

Open `SmileDesk.sln` in Visual Studio 2022 or later and press F5. NuGet restores the packages, and the database `smiledesk.db` is created next to the `.exe` with demo data on first start. Delete it to start over.

Stack: C# 7.3, Windows Forms on .NET Framework 4.8, SQLite (System.Data.SQLite), ReaLTaiizor controls, Microsoft Chart controls. Icons: Lucide (ISC licence).
