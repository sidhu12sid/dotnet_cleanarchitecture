# Clean Architecture in .NET 10

A learning project demonstrating **Clean Architecture** principles using **ASP.NET Core Web API (.NET 10)** and **Entity Framework Core 10 (Code-First)** with **SQL Server**.

---

## Solution Structure

```text
cleanarchitecture/
├── cleanarchitecture.slnx
├── Domain/                    # Core entities, base classes, exceptions (zero dependencies)
│   ├── Common/
│   │   └── BaseEntity.cs
│   ├── Entities/
│   │   └── Users.cs
│   └── Exceptions/
│       └── DomainException.cs
├── Application/               # Use cases, DTOs, interfaces, service registrations
│   └── DependencyInjection.cs
├── Infrastructure/            # EF Core DbContext, configurations, migrations, external services
│   ├── Migrations/
│   │   └── ..._AddUsersTable.cs
│   ├── Persistence/
│   │   ├── AppDbContext.cs
│   │   └── Configurations/
│   │       └── UserConfiguration.cs
│   └── DependencyInjection.cs
├── Controllers/               # API endpoints (Presentation / WebApi layer)
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── appsettings.json           # Connection strings & app configuration
└── Program.cs                 # Composition root (DI wiring & HTTP pipeline)
```

---

## Dependency Rule

Dependencies always point **inward**:

```text
cleanarchitecture (WebApi) ──► Application ──► Domain
cleanarchitecture (WebApi) ──► Infrastructure ──► Application ──► Domain
```

| Project | References | Responsibility |
| :--- | :--- | :--- |
| **`Domain`** | *None* | Pure business models, rules, and exceptions |
| **`Application`** | `Domain` | Interfaces, DTOs, and application services/use cases |
| **`Infrastructure`** | `Application` | EF Core `DbContext`, migrations, repositories, and external service implementations |
| **`cleanarchitecture`** | `Application`, `Infrastructure` | HTTP API, middleware, and DI composition root (`Program.cs`) |

> **Note:** `cleanarchitecture.csproj` uses `<DefaultItemExcludes>` to avoid compiling files inside `Domain/`, `Application/`, and `Infrastructure/`.

---

## Tech Stack

- **.NET 10** (`net10.0`) — ASP.NET Core Web API
- **Entity Framework Core 10** (`10.0.16`) — Code-First migrations
- **SQL Server** (`Microsoft.EntityFrameworkCore.SqlServer 10.*`)
- **OpenAPI** (`Microsoft.AspNetCore.OpenApi 10.0.16`)

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/) (or Visual Studio with .NET 10 support)
- SQL Server (Express / Developer Edition / LocalDB) & SSMS

### 1. Configure the Connection String
Update `ConnectionStrings:DefaultConnection` in `appsettings.json` to match your local SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=CleanArchitectureDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 2. Apply Database Migrations
In Visual Studio **Package Manager Console** (with **Default project** set to `Infrastructure`):

```powershell
Update-Database
```

Or via the .NET CLI:

```powershell
dotnet ef database update --project Infrastructure --startup-project cleanarchitecture.csproj
```

This creates the `CleanArchitectureDb` database and applies the `Users` table migration (with a unique index on `Email`).

### 3. Run the API

```powershell
dotnet run --project cleanarchitecture.csproj
```

---

## Current Status & Roadmap

- [x] 4-layer Clean Architecture solution structure
- [x] Dependency Injection setup (`AddApplication()` / `AddInfrastructure()`)
- [x] Global exception handling middleware (`DomainException` → `400`, unhandled → `500`)
- [x] EF Core 10 + SQL Server Code-First setup
- [x] `User` entity, `UserConfiguration`, and `AddUsersTable` migration
- [ ] User Registration API (`POST /api/auth/register`) with salted password hashing
- [ ] User Login API (`POST /api/auth/login`)
- [ ] JWT authentication & protected endpoints
- [ ] Input validation & unit tests
