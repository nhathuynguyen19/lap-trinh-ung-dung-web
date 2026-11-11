# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**QuanLyNhanSu** is an ASP.NET Core MVC web application for employee management, built with .NET 8. It follows a classic 3-layer architecture:

- **QuanLyNhanSu.Models** - Domain models (Employee, Department)
- **QuanLyNhanSu.DAL** - Data Access Layer using ADO.NET (SqlClient) with SQL Server
- **QuanLyNhanSu.BLL** - Business Logic Layer with validation
- **QuanLyNhanSu.Web** - ASP.NET Core MVC presentation layer

## Architecture & Dependencies

```
QuanLyNhanSu.Web (Controllers, Views)
    ↓ references
QuanLyNhanSu.BLL (Business Logic + Validation)
    ↓ references
QuanLyNhanSu.DAL (Data Access with SqlClient)
    ↓ references
QuanLyNhanSu.Models (POCO classes)
```

**Key patterns:**
- Repository pattern via DAL classes (DepartmentDAL, EmployeeDAL)
- Service pattern via BLL classes (DepartmentBLL, EmployeeBLL)
- Dependency Injection configured in `Program.cs`
- BLL returns `(bool Success, string? Error)` tuples for validation results
- SQL parameterized queries throughout (no EF Core)

## Common Development Commands

Run from the solution root (`/home/huy/mygit/lap-trinh-ung-dung-web/projects/QuanLyNhanSu`):

| Task | Command |
|------|---------|
| Restore packages | `dotnet restore` |
| Build solution | `dotnet build` |
| Run web app | `dotnet run --project QuanLyNhanSu.Web` |
| Run with hot reload | `dotnet watch --project QuanLyNhanSu.Web` |
| Build for release | `dotnet build -c Release` |
| Publish for Docker | `dotnet publish QuanLyNhanSu.Web -c Release -o ./publish` |

## Database Configuration

Connection string in `QuanLyNhanSu.Web/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=QuanLyNhanSu;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
- Uses **SQL Server** (local instance with Windows Auth)
- `TrustServerCertificate=True` for local dev without cert setup
- Database name: `QuanLyNhanSu`
- Tables expected: `Department` (DeptId, DeptName), `Employee` (EmpId, FirstName, LastName, Gender, Birthday, Address, DeptId)

## Key Files to Know

| File | Purpose |
|------|---------|
| `Program.cs` | DI registration, middleware pipeline, routing |
| `QuanLyNhanSu.DAL/DbHelper.cs` | Connection string management |
| `QuanLyNhanSu.DAL/DepartmentDAL.cs` | Department CRUD |
| `QuanLyNhanSu.DAL/EmployeeDAL.cs` | Employee CRUD with JOIN for DeptName |
| `QuanLyNhanSu.BLL/DepartmentBLL.cs` | Department validation + logic |
| `QuanLyNhanSu.BLL/EmployeeBLL.cs` | Employee validation + logic |
| `QuanLyNhanSu.Web/Controllers/EmployeeController.cs` | Main CRUD controller |
| `QuanLyNhanSu.Web/Views/Employee/*.cshtml` | Razor views for list/create/edit/delete |

## Adding New Features

1. **Add model** in `QuanLyNhanSu.Models/`
2. **Add DAL** in `QuanLyNhanSu.DAL/` (inherit pattern from EmployeeDAL)
3. **Add BLL** in `QuanLyNhanSu.BLL/` (validation + delegate to DAL)
4. **Register in DI** in `Program.cs` (AddScoped for DAL and BLL)
5. **Add Controller** in `QuanLyNhanSu.Web/Controllers/`
6. **Add Views** in `QuanLyNhanSu.Web/Views/{ControllerName}/`

## Docker

Dockerfile uses multi-stage build:
- Base: `mcr.microsoft.com/dotnet/aspnet:8.0`
- Build: `mcr.microsoft.com/dotnet/sdk:8.0`
- Exposes ports 8080/8081
- Entry point: `dotnet QuanLyNhanSu.Web.dll`

Build image:
```bash
docker build -t quanlynhansu .
docker run -p 8080:8080 quanlynhansu
```

## Notes

- No test projects currently exist
- No EF Core / migrations — raw SQL in DAL
- Vietnamese UI strings in validation messages and views
- .NET 8 with nullable reference types enabled
- Uses `Microsoft.Data.SqlClient` (not legacy `System.Data.SqlClient`)