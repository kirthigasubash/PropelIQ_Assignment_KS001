# Task - TASK_001

## Requirement Reference
- **User Story**: US_002 — .NET 8 Backend API Scaffold & Health Checks
- **Story Location**: `.propel/context/tasks/EP-TECH/us_002/us_002.md`
- **Acceptance Criteria**:
  - AC-1: `dotnet run` starts API on port 5000; `GET /health` returns HTTP 200.
  - AC-2: OPTIONS preflight from `http://localhost:3000` receives correct CORS headers without blocking.
  - AC-3: Undefined routes return structured JSON `{"status":404,"message":"Not Found"}` with no stack trace in production.
  - AC-4: Serilog writes structured JSON log with `RequestId`, `Method`, `Path`, `StatusCode`, `DurationMs` per request.
  - AC-5: `dotnet ef migrations list` shows at least one initial migration that applies cleanly to local PostgreSQL.
- **Edge Cases**:
  - Missing DB connection string: app fails fast with clear config error.
  - Secrets management: `dotnet user-secrets` in dev; environment variables in production; never in `appsettings.json`.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | No |
| **Figma URL** | N/A |
| **Wireframe Status** | N/A |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | N/A |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | N/A | N/A |
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| Database | PostgreSQL | 15+ |
| ORM | Entity Framework Core | 8.x |
| DB Driver | Npgsql | 8.x |
| Logging | Serilog | 3.0+ |
| AI/ML | N/A | N/A |
| Vector Store | N/A | N/A |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | No |
| **AIR Requirements** | N/A |
| **AI Pattern** | N/A |
| **Prompt Template Path** | N/A |
| **Guardrails Config** | N/A |
| **Model Provider** | N/A |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Bootstrap the .NET 8 ASP.NET Core Web API project that serves as the backend for the entire platform. Establishes the middleware pipeline (CORS, global exception handling, health-checks), configures Serilog structured logging, wires up Entity Framework Core with Npgsql for PostgreSQL, and creates the initial empty migration. Provides foundational patterns (controller base, response model, middleware order) that all feature controllers must follow.

## Dependent Tasks
- None — this is the foundational backend task.

## Impacted Components
- `server/` — new top-level backend project directory
- `server/PropelIQ.Api/` — main ASP.NET Core Web API project
- `server/PropelIQ.Api/Program.cs` — middleware pipeline + DI registration
- `server/PropelIQ.Api/appsettings.json` — non-secret configuration
- `server/PropelIQ.Api/Middlewares/` — global exception handler

## Implementation Plan
1. Create solution and project: `dotnet new sln -n PropelIQ && dotnet new webapi -n PropelIQ.Api -o server/PropelIQ.Api`; link to solution.
2. Add NuGet packages: `Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `Serilog.AspNetCore`, `Serilog.Sinks.Console`.
3. Configure CORS in `Program.cs`: named policy `AllowFrontend` allowing `http://localhost:3000` origin with headers and methods.
4. Configure Serilog: replace default logging with `UseSerilog()` and `WriteTo.Console(new JsonFormatter())` outputting structured fields (`RequestId`, `Method`, `Path`, `StatusCode`, `DurationMs`).
5. Implement `GlobalExceptionHandlerMiddleware`: catches all unhandled exceptions; returns `{"status":int,"message":string}` JSON; suppresses stack traces in `Production` environment.
6. Register ASP.NET Core Health Checks (`AddHealthChecks()`) with a PostgreSQL DB probe; map to `GET /health`.
7. Add `AppDbContext` (inherits `DbContext`) with empty constructor and Npgsql provider connection string read from `IConfiguration`.
8. Create and apply initial EF Core migration: `dotnet ef migrations add InitialCreate`.

## Current Project State
```
/ (workspace root)
├── .propel/
├── app/           ← Created by us_001 task
├── tests/
└── README.md
```
*(No `server/` directory exists yet — to be created by this task.)*

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.sln` | .NET solution file |
| CREATE | `server/PropelIQ.Api/PropelIQ.Api.csproj` | Project file with NuGet package references |
| CREATE | `server/PropelIQ.Api/Program.cs` | App builder: CORS, Serilog, EF Core, health checks, exception middleware |
| CREATE | `server/PropelIQ.Api/appsettings.json` | Non-secret config (log levels, CORS origins placeholder) |
| CREATE | `server/PropelIQ.Api/appsettings.Development.json` | Dev overrides; DB connection string placeholder |
| CREATE | `server/PropelIQ.Api/Middlewares/GlobalExceptionHandlerMiddleware.cs` | Unhandled exception → structured JSON error |
| CREATE | `server/PropelIQ.Api/Data/AppDbContext.cs` | EF Core DbContext with Npgsql configuration |
| CREATE | `server/PropelIQ.Api/Models/ApiErrorResponse.cs` | Shared `{"status","message"}` response model |
| CREATE | `server/PropelIQ.Api/Controllers/HealthController.cs` | `GET /health` endpoint returning 200 |
| CREATE | `server/PropelIQ.Api/Migrations/` | Initial EF Core migration files |
| CREATE | `server/.gitignore` | Excludes `bin/`, `obj/`, `*.user`, secrets |

## External References
- [ASP.NET Core 8 Minimal APIs / Web API](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?view=aspnetcore-8.0)
- [Serilog.AspNetCore Setup](https://github.com/serilog/serilog-aspnetcore#readme)
- [EF Core 8 + Npgsql Getting Started](https://www.npgsql.org/efcore/index.html)
- [ASP.NET Core Health Checks](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-8.0)
- [CORS in ASP.NET Core 8](https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-8.0)
- [dotnet user-secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-8.0)

## Build Commands
```bash
# Restore packages
dotnet restore server/PropelIQ.sln

# Build
dotnet build server/PropelIQ.sln

# Run API (port 5000)
dotnet run --project server/PropelIQ.Api

# Apply EF Core migration
dotnet ef database update --project server/PropelIQ.Api

# Add migration
dotnet ef migrations add InitialCreate --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] `dotnet run` starts without errors; `GET http://localhost:5000/health` returns HTTP 200
- [ ] OPTIONS preflight from origin `http://localhost:3000` receives `Access-Control-Allow-Origin` header
- [ ] `GET http://localhost:5000/nonexistent` returns JSON `{"status":404,"message":"Not Found"}` with no stack trace
- [ ] Request logs appear in stdout as JSON with all required fields (`RequestId`, `Method`, `Path`, `StatusCode`, `DurationMs`)
- [ ] `dotnet ef migrations list` shows `InitialCreate` migration; `dotnet ef database update` applies cleanly
- [ ] `appsettings.json` contains no connection strings or API keys
- [ ] `dotnet build` produces zero warnings/errors

## Implementation Checklist
- [x] Create solution + Web API project; link to solution
- [x] Add EF Core, Npgsql, Serilog NuGet packages
- [x] Configure CORS policy `AllowFrontend` in `Program.cs`
- [x] Implement `GlobalExceptionHandlerMiddleware` with structured JSON error response
- [x] Configure Serilog with JSON console formatter and request logging middleware
- [x] Create `AppDbContext` with Npgsql provider and connection string from `IConfiguration`
- [x] Register ASP.NET Core health checks with PostgreSQL probe; map `GET /health`
- [x] Create initial EF Core migration (`InitialCreate`)
- [x] Verify `dotnet ef migrations list` confirms migration exists
- [x] Confirm no secrets in `appsettings.json`; document `dotnet user-secrets` setup in README
