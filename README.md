# ItemManager - Internship Task Submission
 SQL script is at project root:

## Overview
This project is an ASP.NET Core MVC application where an input item with a given weight can be processed into one or multiple output items.



Implemented features:
- User registration and login (cookie-based authentication)
- Item CRUD operations
- Parent-child hierarchy for items
- Item processing: split one parent item into multiple child items
- Validation: sum of child weights must equal parent weight
- Tree view for recursive hierarchy display




## Tech Stack
- C#
- ASP.NET Core MVC (.NET 10.0)
- Entity Framework Core
- SQL Server (SQL Server Express)
- Bootstrap 5 + jQuery



## Project Structure
- `Controllers/` MVC controllers (`AccountController`, `ItemController`)
- `Models/` entities and view models (`Item`, `User`, `ProcessViewModel`)
- `Views/` Razor UI pages
- `Data/ApplicationDbContext.cs` EF Core DbContext
- `DatabaseSetup.sql` SQL Server database script 




## Prerequisites
- .NET SDK 10+
- SQL Server Express (instance: `SQLEXPRESS`)
- SQL Server Management Studio (SSMS) or Azure Data Studio




## Database Setup
1. Open SSMS and connect to `localhost\\SQLEXPRESS` (Windows Authentication).
2. Run `DatabaseSetup.sql`.
3. Confirm `ItemManagerDb` contains `Users` and `Items` tables.

Connection string used by this project (`appsettings.json`):

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=ItemManagerDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```



## Run Steps
1. Open terminal in project root.
2. Build:

```bash
dotnet build Intern_task.sln
```

3. Run:

```bash
dotnet run
```

4. Open the URL shown in terminal output (for example `http://localhost:5000`), then open:
- `/Account/Register`

Optional (if you want a fixed port):

```bash
dotnet run --urls "http://localhost:5000"
```

## How To Test Core Flow
1. Register a new user and login.
2. Create a parent item (for example weight 100).
3. Click Process for that item.
4. Add child items where total child weight equals parent weight.
5. Submit and verify on Tree View and Item List.

## Notes
- Passwords are stored as hashed values (not plain text).
- If you reset data manually, restart the app once to ensure required tables are present.


