# AlüTesis – Aluminum Plant Production Control System

A production monitoring and control application for an aluminum processing plant, modeled on the **SCADA / HMI** systems used in industry.

**CPE317 Visual Programming – Semester Project**
Built with **C# .NET 8 Windows Forms** and **SQLite**.

---

## Overview

In industrial plants, production lines are supervised from a control room through SCADA (Supervisory Control and Data Acquisition) and HMI (Human–Machine Interface) software. Operators watch live process values, start and stop equipment, respond to alarms, and every measurement is stored as historical data.

AlüTesis is a simplified version of such a system for the production line of an aluminum plant (melting furnace, casting unit, extrusion press, cooling line). Machine readings are produced by a built-in simulator in place of real PLCs and sensors.

| Industrial concept | In AlüTesis |
|---|---|
| HMI overview screen | Live machine cards with temperature, efficiency, output and status |
| Supervisory control | Start, stop, maintenance mode and fault reset from the operator screen |
| Alarm management | Alarm when a machine exceeds its maximum temperature, shown in the live event log |
| Safety interlock | Machine is automatically stopped and set to *Fault* if the alarm continues |
| Historian | Every reading is saved to `MachineLogs` and shown as trend charts |
| Role-based access | Managers control the whole plant; operators only see the machines assigned to them |

## Features

| Module | What it does | Who |
|---|---|---|
| **Login** | Username and password check (hashed passwords), locks after 3 failed attempts | Everyone |
| **Automations** | Live machine cards, KPI summary, start/stop, put into maintenance, live event log, automatic fault shutdown | Manager: all machines · Worker: assigned machines |
| **Charts** | Temperature / efficiency / output line chart with date range and the temperature limit line | Users with chart permission |
| **Manage Workers** | Add, edit, deactivate and delete users | Manager |
| **Manage Machines** | Add, edit and delete machines | Manager |
| **Permissions** | Choose which machines each worker can access and view charts for | Manager |

## Database

SQLite database `aliminyum.db` with 4 related tables:

```
Users ──< UserMachinePermissions >── Machines ──< MachineLogs
```

| Table | Purpose |
|---|---|
| `Users` | Accounts, role (Admin / Worker), active flag, password hash + salt |
| `Machines` | Code, name, type, maximum temperature, status (Running / Stopped / Maintenance / Fault) |
| `UserMachinePermissions` | Which worker can access which machine and whether they can view its chart |
| `MachineLogs` | Timestamped temperature, efficiency and output records |

Deleting a user or machine also deletes their permissions and logs (`ON DELETE CASCADE`). All queries use parameters (`$name`).

## Architecture

```
Forms / Pages   →   Services   →   Data (Repositories)   →   SQLite
   (UI)           (simulation)      (SQL, CRUD)
```

| Folder | Contents |
|---|---|
| `Forms/` | LoginForm, MainForm (menu, profile, page host), ChartForm |
| `Pages/` | Automation, Workers, Machines and Permissions pages, MachineCard control |
| `Services/` | `MachineSimulator`: generates live readings, alarms and automatic shutdown |
| `Data/` | `Database` (schema + demo data) and one repository per table |
| `Models/` | `User`, `Machine`, `MachineLog`, `MachinePermission` |
| `Helpers/` | Theme, password hashing, profile photos, menu renderer |

### OOP highlights

- **Inheritance & abstraction:** all repositories inherit from the abstract `BaseRepository`, which provides the shared connection and a `Count()` method. Each subclass only defines its table name.
- **Polymorphism:** `Count()` is `virtual`; the same call works for every repository.
- **Encapsulation:** UI code never writes SQL; it only calls repository methods.
- **Custom controls & events:** `MachineCard` is a reusable `UserControl` that raises events for start/stop and chart requests.
- `NavMenuRenderer` extends `ToolStripProfessionalRenderer` to style the side `MenuStrip`.

## Running the project

1. Open `AluminyumTesisi.csproj` in **Visual Studio 2022** (.NET 8 SDK).
2. Press **F5**. NuGet restores `Microsoft.Data.Sqlite` automatically.
3. On first run the database is filled with demo users, machines and 24 hours of logs.

| Username | Password | Role |
|---|---|---|
| `admin` | `admin123` | Manager |
| `ahmet` | `123456` | Worker |
| `mehmet` | `123456` | Worker |

## Team

| Name | Student No |
|---|---|
| Mehmet Çağrı Doğan | 2410213009 |
| Eray Dilmen | 2310213568 |
| Ahmet Türk | 2310213536 |
