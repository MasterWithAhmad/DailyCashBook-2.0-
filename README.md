# Daily Cash Book (WinForms)

Simple Windows Forms application for daily sales tracking and user management.

## Overview

- Tech: .NET Framework 4.7.2, C# (7.3), WinForms
- Project: `DailyCashBook` (located in `DailyCashBook/DailyCashBook.csproj`)
- UI: Dashboard, Login, Main, user management forms
- Storage: SQL Server database (connection string configured in `App.config`)
- Activity log: simple file logger written to `activity.log` in application base directory

## Features

- User authentication (SHA-256 hashed passwords)
- Role-based UI: `Cashier` -> Main form; `Administrator` -> Dashboard
- Dashboard shows Employees, Today's Sales (with username), and Activity Logs
- Create users (admin), logs user creation and logins to `activity.log`
- Search/filter for users and sales (shared search box)

## Prerequisites

- Windows with .NET Framework 4.7.2 installed
- SQL Server instance reachable from the app
- Visual Studio (recommended) for building and running

## Configuration

1. Update connection string in `App.config` (key name: `DailyCashBookDb`):

```xml
<connectionStrings>
  <add name="DailyCashBookDb" connectionString="Server=YOUR_SERVER;Database=YOUR_DB;Trusted_Connection=True;" providerName="System.Data.SqlClient" />
</connectionStrings>
```

2. Ensure your database contains the required tables, for example `Users` and `DailySales`.

- `Users` must have columns: `UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `Tel`.
- `DailySales` must have columns: `SaleId`, `SaleDate` (DATE), `UserId`, `ItemNo`, `Description`, `Quantity`, `UnitPrice`, `Amount`, `Profit`.

## Running

- Open the solution in Visual Studio and build (`Build -> Build Solution`).
- Run the app (F5) — the login screen appears.

## Passwords

- New users are created with passwords hashed using SHA-256 and stored as Base64 in `PasswordHash`.
- Login hashes the entered password the same way before comparing; ensure existing DB hashes match this scheme.

## Activity Log

- File stored at: `<app folder>/activity.log`.
- Contains timestamped entries (e.g. `2025-10-19 14:00:00 | User logged in: alice | Role: Cashier`).

## Screenshots

`screenshots/` directory.

![Dashboard screenshot](screenshots/2.png)

![Another screenshot](screenshots/3.png)

## Troubleshooting

- Empty sales list: verify `DailySales` has rows for today's date or use the recent sales fallback.
- Login failures: ensure `Users.PasswordHash` contains SHA-256 Base64 hashes (the app hashes input before comparing).
- Connection errors: check `App.config` connection string and SQL Server accessibility.

## Development / Git

- A `.gitignore` is included to exclude build outputs, logs, and local settings.
- To publish or push to GitHub: initialize a repo, commit, and add a remote. (Run commands locally in your terminal.)

## Extending

- Move activity logs to a DB table for better querying and retention.
- Add password-salt and PBKDF2/Argon2 for stronger password storage.
- Add column sorting and double-click handlers to open sale details in Dashboard.
