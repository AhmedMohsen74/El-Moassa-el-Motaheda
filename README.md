# El-Moassa el-Motaheda

**Desktop inventory & sales system** for an air-conditioning trading agency — built with **C# WinForms**, **SQL Server**, and **ADO.NET**.

<p align="center">
  <img src="Logo/Untitled__2_-removebg-preview.png" alt="El-Moassa el-Motaheda logo" width="160" />
</p>

<p align="center">
  <img alt=".NET Framework" src="https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white" />
  <img alt="C#" src="https://img.shields.io/badge/C%23-WinForms-239120?logo=csharp&logoColor=white" />
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-ADO.NET-CC2927?logo=microsoftsqlserver&logoColor=white" />
  <img alt="Version" src="https://img.shields.io/badge/Version-1.3.0.0-0B3D5C" />
</p>

---

## Overview

El-Moassa el-Motaheda helps the agency manage day-to-day buying, selling, stock, clients, and expenses from a single Arabic RTL desktop app. Orders and receipts are rendered with **ReportViewer (RDLC)** so staff can preview, print, or save reports locally.

The data layer uses **parameterized ADO.NET** commands and stored procedures where applicable to reduce SQL injection risk and keep database access consistent.

---

## Features

| Area | Capabilities |
|------|----------------|
| **Sales** | Quick cash sale, cart editing, quantity dialogs, receipt printing |
| **Invoices** | Create / view / soft-delete invoices with recycle restore |
| **Products** | Catalog CRUD, soft-delete recycle bin, lookup by barcode/name |
| **Clients** | Client list, report numbers, operations count & history |
| **Stock** | Warehouse levels, min-qty alerts, damaged / returns stickers |
| **Expenses** | Add, search by day or date range, delete, Excel export |
| **Dashboard** | KPI cards with shortcuts into core modules |
| **Reports** | Sales, stock, profit, receipts, and related RDLC reports |
| **Security & ops** | Login, users, audit log, backup / restore |

---

## Tech stack

- **Language:** C#
- **UI:** Windows Forms (.NET Framework 4.7.2), Arabic RTL
- **Database:** Microsoft SQL Server
- **Data access:** ADO.NET (parameterized queries / stored procedures)
- **Reporting:** Microsoft ReportViewer (RDLC)
- **Extras:** Excel export for selected grids, local backup & restore

---

## Getting started

1. Clone the repository and open `InventoryOrder.sln` in Visual Studio.
2. Restore NuGet packages and target **.NET Framework 4.7.2**.
3. Point `App.config` at your SQL Server instance and database.
4. Apply any required SQL scripts from your local `DB` folder (kept outside publish packages).
5. Build & run (`Debug` / `Release`).

> Connection strings and client-specific SQL notes stay in local config — do not commit production secrets.

---

## Project structure

```
InventoryOrder/
├── InventoryOrder/          # WinForms application
│   ├── Forms/               # Screens (Cash, Fatora, Products, Expenses, …)
│   ├── Classes/             # Data helpers, settings, audit, messaging
│   ├── Reports/             # RDLC report definitions
│   └── Properties/          # Assembly info & version
├── Logo/                    # Brand assets
└── InventoryOrder.sln
```

---

## Version

Current release: **1.3.0.0**

---

## Author

**Ahmed Mohsen** — [GitHub](https://github.com/AhmedMohsen74)

---

## License

This repository is provided for portfolio and agency use. Contact the author if you need redistribution terms.
