# Leave Management System

A multi-role Leave Management System built with **ASP.NET Core MVC** and **SQL Server**, designed to streamline leave requests, approvals, and tracking across an organization. The system supports Employee, Manager, and Admin roles, each with tailored dashboards and permissions.

## Features

- **Role-Based Access Control** — Separate workflows and views for Employees, Managers, and Admins
- **Leave Request Management** — Employees can apply for leave, view status, and track leave history
- **Approval Workflow** — Managers can approve/reject leave requests raised by their team members
- **Admin Configuration** — Admins can manage employees, leave types, leave balances, and holiday calendars
- **Authentication via HttpOnly Cookies** — JWT-based authentication stored in HttpOnly cookies for improved security against XSS
- **Server-Side Grid Search & Pagination** — jqGrid integration with server-side searching, sorting, and paging for efficient handling of large datasets
- **Leave Balance Tracking** — Automatic calculation and display of available, used, and remaining leave balances
- **Audit-Friendly Data Access** — All database operations go through Dapper with stored procedures for transparency and performance

## Tech Stack

| Layer            | Technology                          |
|-------------------|--------------------------------------|
| Backend Framework  | ASP.NET Core MVC (.NET 6/8)         |
| Data Access        | Dapper (Micro-ORM)                  |
| Database           | Microsoft SQL Server                |
| Authentication      | JWT stored in HttpOnly Cookies      |
| Frontend Grid       | jqGrid (server-side operations)     |
| Frontend            | Razor Views, Bootstrap, jQuery      |
| Logging             | Serilog                             |

## Architecture

The project follows a layered architecture to keep concerns clearly separated:

```
LeaveManagementSystem/
├── Controllers/          # MVC controllers handling HTTP requests
├── Models/                # View models and DTOs
├── Views/                 # Razor views (Employee, Manager, Admin areas)
├── Data/                  # Dapper repositories and data access logic
├── Core/                  # Business logic, services, interfaces
├── Utilities/              # Helper classes (JWT handling, extensions, etc.)
├── Database/
│   └── StoredProcedures/  # SQL stored procedures used by Dapper
└── wwwroot/                # Static assets (CSS, JS, jqGrid config)
```

**Design principles followed:**
- All database access is performed through **stored procedures only** — no inline SQL
- Business logic is isolated in the `Core` layer, independent of controllers
- JWT tokens are issued on login and stored in an **HttpOnly cookie** (not localStorage) to mitigate XSS-based token theft
- jqGrid requests are handled server-side to avoid loading large datasets into the browser at once

## Roles & Permissions

| Role      | Capabilities                                                                 |
|-----------|-------------------------------------------------------------------------------|
| Employee  | Apply for leave, view own leave history and balance, cancel pending requests |
| Manager   | Approve/reject leave requests for direct reports, view team leave calendar   |
| Admin     | Manage users, leave types, leave policies, holiday calendar, view all records |

## Database Design (High Level)

Core tables include:
- `Employees` — employee master data, role assignment, manager mapping
- `LeaveTypes` — configurable leave categories (e.g., Casual, Sick, Earned)
- `LeaveRequests` — leave applications with status (Pending/Approved/Rejected)
- `LeaveBalances` — per-employee, per-leave-type balance tracking
- `Holidays` — organization holiday calendar

All CRUD and reporting operations are exposed via stored procedures (e.g., `usp_LeaveRequest_Create`, `usp_LeaveRequest_GetByEmployee`, `usp_LeaveBalance_Get`), following a consistent naming convention for maintainability.

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (6.0 or later)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB, Express, or full instance)
- Visual Studio 2022 / VS Code

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/Abhishek84313/<repo-name>.git
   cd <repo-name>
   ```

2. **Configure the database connection**

   Update `appsettings.json` with your SQL Server connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=LeaveManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
     },
     "Jwt": {
       "Key": "YOUR_SECRET_KEY",
       "Issuer": "LeaveManagementSystem",
       "Audience": "LeaveManagementSystemUsers",
       "ExpiryMinutes": 60
     }
   }
   ```

3. **Set up the database**

   Run the SQL scripts in `Database/` to create tables and stored procedures:
   ```bash
   sqlcmd -S YOUR_SERVER -d LeaveManagementDB -i Database/Schema.sql
   sqlcmd -S YOUR_SERVER -d LeaveManagementDB -i Database/StoredProcedures/*.sql
   ```

4. **Restore dependencies and run**
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```

5. **Access the application**

   Navigate to `https://localhost:5001` (or the port shown in the console).

## Key Implementation Notes

- **JWT in HttpOnly Cookies**: Login issues a JWT which is written to an HttpOnly, Secure cookie rather than returned in the response body — reducing the attack surface for token exfiltration via client-side scripts.
- **jqGrid Server-Side Mode**: Grid endpoints accept paging, sorting, and search parameters and return only the requested slice of data from SQL Server, keeping the UI responsive even with large leave histories.
- **Stored-Procedure-Only Data Access**: Every Dapper call maps to a named stored procedure, keeping SQL logic centralized in the database layer and out of application code.

## Future Enhancements

- Email/notification integration for leave status updates
- Leave calendar view with team-wide visibility
- Export leave reports to Excel/PDF
- Multi-level approval workflows

## License

This project is for educational and portfolio purposes.
