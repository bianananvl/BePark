# 🚗 BePark — Benilde Parking Tracking System

A real-time campus parking management and tracking desktop application built with **C# (.NET Framework Windows Forms)**, **Entity Framework 6.2.0 (Database-First)**, and **Microsoft SQL Server (SSMS)**. Developed for **Database Management 2 (INFODBM)** at **De La Salle–College of Saint Benilde** to eliminate manual "Full Parking" guesswork across campus buildings.

---

## 📋 Overview & Problem Solved

Previously, drivers across Benilde's separate campus buildings had to physically drive to each gate only to encounter manual "Full Parking" signs, causing perimeter traffic congestion and wasted time. **BePark** centralizes real-time slot monitoring across three campuses—**School of Design and Arts (SDA)**, **The Atrium at Benilde (ATRI)**, and **Angelo King International Center (AKIC)**—while separating **Student** and **Faculty** slot allocations and enforcing database-level audit logging.

---

## ✨ Key Features

* **Role-Based Authentication (`uspLogin`):** Routes users based on role (`Admin`, `Student`, or `Faculty`) to dedicated interfaces.
* **Real-Time Campus Vacancy Counters (`uspGetBuildingDashboard` & `udfGetAvailableSlotsCount`):** Displays live available parking slot counts per building (`SDA`, `ATRI`, `AKIC`), dynamically filtered for Student, Faculty, or Admin views.
* **Per-Slot Grid & Plate Tracking (`udfGetBuildingGrid` & `viewOverallParkingSlots`):** Tracks individual slot IDs (e.g., `AS001` for SDA Student, `RF001` for Atrium Faculty, `IS001` for AKIC Student) alongside currently parked vehicle plate numbers.
* **Admin Slot & Vehicle Operations (`uspUpdateSlot`, `uspInsertSlot`, `uspDeleteSlot`):**
  * Transactional vehicle check-in/check-out with validation preventing double-parking or assigning occupied slots.
  * Automated slot code generation (`udfGenerateSlotNumber`) following campus-role naming conventions.
* **Driver & Vehicle Registry (`uspGetDriverProfile`, `uspInsertVehicle`, `uspUpdateProfile`):** Enables drivers to manage profiles and register multiple vehicles with duplicate plate validation, and lets admins search drivers by ID, name, email, plate number, or vehicle type.
* **Database-Level Audit Trail & History (`TriggerSlotAvailability` & `TriggerParkingLogAudits`):** Automatically toggles slot availability upon vehicle entry/exit and logs every `INSERT`, `UPDATE`, and `DELETE` operation—including `SYSTEM_USER`, `APP_NAME()`, timestamp, and before/after availability states—into `ParkingLogAudits` and `ParkingLogsHistory`.

---

## 🛠️ Tech Stack & Architecture

* **Frontend / Desktop UI:** C#, .NET Framework `4.7.2` Windows Forms (Visual Studio 2022)
* **ORM / Database Integration:** Entity Framework `6.2.0` — Database-First (`BeParkModel.edmx` / `ISINFOM_FinalsEntities`)
* **Database Engine:** Microsoft SQL Server / SQL Server Management Studio (SSMS)
* **Database Objects:** 9 Normalized Tables, 2 Views, 3 User-Defined Functions (UDFs), 10 Stored Procedures (with `TRY/CATCH` Transactions), and 2 DML Triggers

---

## 🗄️ Database Schema & Diagram

![BePark Database Diagram](images/database-diagram.png)

| Table | Purpose |
| :--- | :--- |
| **`Accounts`** | Stores login credentials (`UserID`, `Email`, `Password`, `Role`) with role check constraints (`Admin`, `Student`, `Faculty`). |
| **`Drivers`** | Stores student and faculty driver details linked to `Accounts.UserID`. |
| **`Vehicles`** | Maps registered plate numbers (`PlateNumber`) and vehicle types to `Drivers.DriverID` (one-to-many). |
| **`Admins`** | Stores parking personnel profiles and their `AssignedBuilding` (`SDA`, `ATRI`, `AKIC`). |
| **`Buildings`** | Campus building codes, names, and total slot capacities. |
| **`Slots`** | Individual parking spaces, designated user role (`Student`/`Faculty`), and live `IsAvailable` status. |
| **`ParkingLogs`** | Active and historical parking sessions recording `Slot`, `PlateNumber`, `TimeIn`, and `TimeOut`. |
| **`ParkingLogAudits`** | Trigger-populated audit log tracking operation type (`I`, `U`, `D`), timestamp, `SYSTEM_USER`, and `APP_NAME()`. |
| **`ParkingLogsHistory`** | Trigger-populated history log capturing `OldAvailability` vs. `NewAvailability` changes. |

---

## 🔍 Database Queries & Programmability Catalog

All business logic, data validation, and audit logging are enforced directly inside SQL Server (`INFODBM_Finals.sql`) and mapped to C# via Entity Framework Function Imports.

### 1. Views (`2`)

| View Name | Description |
| :--- | :--- |
| **`viewOverallParkingSlots`** | Joins `Slots`, `Buildings`, and active `ParkingLogs` to display every slot across all campuses along with its live availability status and currently parked vehicle plate number (`N/A` if empty). |
| **`viewDriverVehicle`** | Joins `Drivers`, `Accounts`, and `Vehicles` to present a consolidated directory of registered drivers, their emails, roles, and associated vehicle plate numbers and types. |

### 2. User-Defined Functions — UDFs (`3`)

| Function Name | Type | Description |
| :--- | :--- | :--- |
| **`udfGenerateSlotNumber`** | Scalar (`CHAR(5)`) | Automatically generates the next sequential 5-character slot ID based on building code and role prefix (e.g., `AS001` for SDA Student, `RF001` for Atrium Faculty, `IS001` for AKIC Student). |
| **`udfGetAvailableSlotsCount`** | Scalar (`INT`) | Dynamically returns the count of unoccupied slots for a given building, filtered by user role (`Admin` sees total slots; `Student`/`Faculty` see only slots designated for their role). |
| **`udfGetBuildingGrid`** | Inline Table-Valued | Returns the slot-by-slot parking grid (`SlotID`, `BuildingCode`, `SlotFor`, `Availability`, `PlateNumber`) for a specific building, filtered by the viewer's role. |

### 3. Stored Procedures (`10`)

| Stored Procedure | Description |
| :--- | :--- |
| **`uspLogin`** | Authenticates user email and password against `Accounts` and returns `UserID` and `Role` (`Admin`, `Student`, or `Faculty`) for dashboard routing. |
| **`uspGetBuildingDashboard`** | Fetches real-time available slot counts across `SDA`, `ATRI`, and `AKIC` tailored to the logged-in user's role using `udfGetAvailableSlotsCount`. |
| **`uspInsertSlot`** | Transactional (`TRY/CATCH`) procedure that generates a new slot ID via `udfGenerateSlotNumber`, inserts it into `Slots`, and increments `TotalSlots` in `Buildings`. |
| **`uspDeleteSlot`** | Transactional procedure that safely deletes an unoccupied parking slot (blocking deletion if a vehicle is currently parked) and decrements `TotalSlots`. |
| **`uspUpdateSlot`** | Transactional vehicle check-in/check-out handler: logs `TimeIn` when assigning a registered plate number to an empty slot (preventing double-parking), or logs `TimeOut` when clearing a slot. |
| **`uspGetDriverProfile`** | Retrieves a driver's full account details and lists all their registered vehicles (`PlateNumber`, `VehicleType`). |
| **`uspSearchDrivers`** | Multi-criteria admin search query that filters drivers by `DriverID`, full name, `Email`, `PlateNumber`, or `VehicleType`. |
| **`uspInsertVehicle`** | Registers a new vehicle under a driver's account while validating against duplicate plate numbers across the system. |
| **`uspUpdateProfile`** | Updates driver personal information (`FirstName`, `LastName`, `ContactNumber`, `Email`) across `Drivers` and `Accounts` within a transaction. |
| **`uspInsertAccount`** | Creates a new user account in `Accounts` and initializes the corresponding profile record in either `Drivers` or `Admins`. |

### 4. DML Triggers (`2`)

| Trigger Name | Target Table | Description |
| :--- | :--- | :--- |
| **`TriggerSlotAvailability`** | `ParkingLogs` (`AFTER INSERT, UPDATE`) | Automatically sets `Slots.IsAvailable = 0` when a vehicle checks in (`TimeOut IS NULL`) and resets `Slots.IsAvailable = 1` when `TimeOut` is recorded. |
| **`TriggerParkingLogAudits`** | `ParkingLogs` (`AFTER INSERT, UPDATE, DELETE`) | Captures every data modification on `ParkingLogs`—recording the operation (`I`, `U`, `D`), timestamp, `SYSTEM_USER`, and `APP_NAME()` into `ParkingLogAudits`, and logging before/after slot availability states into `ParkingLogsHistory`. |

---

## 💻 Prerequisites & Visual Studio 2022 Setup (To Prevent Build Errors)

Because this project uses **.NET Framework `4.7.2` Windows Forms** and **Entity Framework `6.2.0` (Database-First `.edmx`)**, make sure the following components are installed in **Visual Studio Installer** before opening the solution:

1. Open the **Visual Studio Installer** > click **Modify** on **Visual Studio 2022**.
2. Under the **Workloads** tab, check:
   * ✅ **.NET desktop development**
3. Switch to the **Individual components** tab, search for, and check:
   * ✅ **Entity Framework 6 tools** *(Required to open, edit, and update the `BeParkModel.edmx` designer without XML/build errors)*
   * ✅ **.NET Framework 4.7.2 targeting pack**
   * ✅ **SQL Server Data Tools (SSDT)** *(Optional, recommended for local database inspection)*
4. Click **Modify** to finish installing.

---

## 🚀 Installation & Database Connection Guide

Follow these steps to recreate the database in SSMS and link it to the C# Windows Forms application:

### Step 1: Recreate the Database & Diagram in SSMS

1. Open **SQL Server Management Studio (SSMS)** and connect to your local SQL Server instance (e.g., `localhost` or `.\SQLEXPRESS`).
2. Create a new database named **`ISINFOM_Finals`** (or run the script directly if it creates the database).
3. Open **`INFODBM_Finals.sql`** (`File` > `Open` > `File...`), ensure **`ISINFOM_Finals`** is selected in the database dropdown, and click **Execute (`F5`)** to create all tables, views, functions, stored procedures, and triggers.
4. *(Optional — Generate the Database Diagram in SSMS)*:
   * In **Object Explorer**, expand **`ISINFOM_Finals`** > right-click **Database Diagrams** > click **Yes** when prompted to create diagram support objects.
   * Right-click **Database Diagrams** > **New Database Diagram** > select all tables (`Accounts`, `Admins`, `Buildings`, `Drivers`, `ParkingLogAudits`, `ParkingLogs`, `ParkingLogsHistory`, `Slots`, `Vehicles`) > click **Add** to view the ERD relationships.
5. Open **`INFODBM_Records.sql`** and click **Execute (`F5`)** to populate the database with initial buildings, slots, admins, drivers, vehicles, and sample parking logs. *(Note: If records are already present from `INFODBM_Finals.sql`, verify using the SQL utility scripts below before running `INFODBM_Records.sql`.)*

### Step 2: Verify or Reset Database Records (SQL Utility Scripts)

Use these queries in SSMS to inspect existing records or cleanly wipe child-to-parent tables before re-seeding:

```sql
--------------------------------------------------
-- STEP 1: VERIFY CURRENT DATA (OPTIONAL)
--------------------------------------------------
SELECT * FROM ParkingLogs;
SELECT * FROM ParkingLogAudits;
SELECT * FROM ParkingLogsHistory;
SELECT * FROM Accounts;
SELECT * FROM Drivers;
SELECT * FROM Vehicles;
SELECT * FROM Slots;
SELECT * FROM Admins;
SELECT * FROM Buildings;
GO

--------------------------------------------------
-- STEP 2: CLEAR ALL EXISTING DATA (IN REVERSE DEPENDENCY ORDER)
--------------------------------------------------
-- 1. Clear child tables first (tables that reference other tables)
DELETE FROM [dbo].[ParkingLogsHistory];
DELETE FROM [dbo].[ParkingLogAudits];
DELETE FROM [dbo].[ParkingLogs];
DELETE FROM [dbo].[Vehicles];

-- 2. Clear parent tables
DELETE FROM [dbo].[Slots];
DELETE FROM [dbo].[Drivers];
DELETE FROM [dbo].[Admins];
DELETE FROM [dbo].[Accounts];
DELETE FROM [dbo].[Buildings];
GO
```

### Step 3: Open & Connect the C# Solution in Visual Studio 2022

1. Clone this repository:
   ```bash
   git clone https://github.com/bianananvl/BePark.git
   ```
2. Open the **`.sln`** solution file inside `INFODBM_Finals/INFODBM_Finals/` using **Visual Studio 2022**.
3. **Install / Restore Entity Framework 6.2.0:**
   * Right-click the **Solution** in Solution Explorer and click **Restore NuGet Packages** (this automatically downloads **EntityFramework 6.2.0** for `.NET Framework 4.7.2`, as configured in `packages.config`).
   * *Manual alternative:* Right-click the project (`INFODBM_Finals`) > **Manage NuGet Packages...** > **Browse** > search for **`EntityFramework`** (by Microsoft), select version **`6.2.0`** (or any `6.x` release), and click **Install**.
4. **Update the Entity Framework Connection String** to point to your local SQL Server:
   * Open **`App.config`** in Solution Explorer and locate `<connectionStrings>` (`name="ISINFOM_FinalsEntities"`).
   * Update `data source=...` to match your local SQL Server instance name (e.g., `data source=localhost;initial catalog=ISINFOM_Finals;integrated security=True;...`).
   * *(Alternative GUI Method)*: Double-click **`BeParkModel.edmx`** > right-click an empty area on the diagram > click **Update Model from Database...** > click **New Connection...** > enter your SQL Server name, select **`ISINFOM_Finals`**, test the connection, and save (`Ctrl + S`).
5. Press **`F5`** (or click **Start**) to build and run **BePark**.

---

## 🔑 Sample Test Credentials

Once `INFODBM_Records.sql` is executed, you can log in and test all three user roles using these sample accounts:

| Role | Email | Password |
| :--- | :--- | :--- |
| **Admin (SDA)** | `bea.admin@benilde.edu.ph` | `adminpass1` |
| **Admin (Atrium)** | `bianca.admin@benilde.edu.ph` | `adminpass2` |
| **Admin (AKIC)** | `jethro.admin@benilde.edu.ph` | `adminpass3` |
| **Student** | `mikaela.arcos@benilde.edu.ph` | `mika123` |
| **Faculty** | `joed.goh@benilde.edu.ph` | `dbmaster` |

---

## 👥 Project Team (BS Information Systems — DLS-CSB)

* **Bea Bianca B. Botabara**
* **Jethro Ulysses D. Garcia**
* **Ma. Bianca Ysabelle N. Legaspi**
