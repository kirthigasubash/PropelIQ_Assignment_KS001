# Task - TASK_001

## Requirement Reference
- **User Story**: US_006 — Monitoring, Observability & Serilog Structured Logging
- **Story Location**: `.propel/context/tasks/EP-TECH/us_006/us_006.md`
- **Acceptance Criteria**:
  - AC-1: Application Insights captures requests with `RequestId`, `Url`, `StatusCode`, `DurationMs`, `UserId`.
  - AC-2: Unhandled exceptions appear in Application Insights within 60 seconds with full stack trace and `Critical` severity.
  - AC-3: Serilog writes `Warning`+ entries to the audit-adjacent DB table with ISO 8601 timestamp and immutable hash.
  - AC-4: Custom metrics via `TelemetryClient.TrackMetric` visible in Application Insights Metrics Explorer.
  - AC-5: Production only writes `Information`+ to stdout; `Debug`/`Trace` suppressed.
- **Edge Cases**:
  - Application Insights unreachable: logs fall back to file sink (`/logs/app.json`) with auto-rotation.
  - PII in logs: Serilog destructuring policies strip all PII-matching fields before writing.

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
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| Monitoring | Application Insights | Latest |
| Logging | Serilog | 3.0+ |
| Serilog Sinks | Serilog.Sinks.ApplicationInsights, Serilog.Sinks.File | Latest |
| Database | PostgreSQL | 15+ |
| AI/ML | N/A | N/A |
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
Wire Application Insights SDK and Serilog structured logging into the .NET 8 backend. Configures request telemetry middleware (request ID, duration, user ID enrichment), a PII-scrubbing destructuring policy, environment-based log level filters, a file-sink fallback for when Application Insights is unreachable, and `TelemetryClient` custom metric emission. Establishes the audit log write path: `Warning`+ entries hashed and persisted to the `system_logs` DB table, satisfying NFR-007 immutability requirements.

## Dependent Tasks
- `EP-TECH/us_002/task_001_be_api_scaffold.md` — Backend API must exist before logging middleware is added.

## Impacted Components
- `server/PropelIQ.Api/Program.cs` — Serilog + Application Insights registration
- `server/PropelIQ.Api/Middlewares/RequestLoggingEnricher.cs` — custom Serilog enricher
- `server/PropelIQ.Api/Services/AuditLogWriteService.cs` — immutable hash + DB write
- `server/PropelIQ.Api/Infrastructure/PiiDestructurePolicy.cs` — PII redaction policy
- `server/PropelIQ.Api/appsettings.json` — Serilog MinimumLevel config per environment

## Implementation Plan
1. Add NuGet packages: `Microsoft.ApplicationInsights.AspNetCore`, `Serilog.AspNetCore`, `Serilog.Sinks.ApplicationInsights`, `Serilog.Sinks.File`, `Serilog.Enrichers.Environment`, `Serilog.Enrichers.Thread`.
2. Configure `UseSerilog()` in `Program.cs`: read minimum level from config; production = `Information`, development = `Debug`; add console JSON formatter + Application Insights sink + file sink fallback at `/logs/app.json` with rolling every 1 day.
3. Implement `PiiDestructurePolicy`: implements `IDestructuringPolicy`; strips fields matching PII patterns (`email`, `phone`, `ssn`, `dob`, `name`, `mrn`); register in Serilog pipeline.
4. Implement `RequestLoggingEnricher`: reads `IHttpContextAccessor`; enriches log events with `UserId` (from JWT claim), `RequestId`, `ClientIp` (masked last octet).
5. Register `AddApplicationInsightsTelemetry(config["ApplicationInsights:ConnectionString"])` in DI; inject `TelemetryClient` for custom metrics.
6. Create `AuditLogWriteService`: computes SHA-256 hash of log content; persists to `system_logs` table via `AppDbContext`; sets `is_immutable = true` flag.
7. Configure environment-specific log level overrides in `appsettings.Production.json` (`Serilog.MinimumLevel.Default = "Information"`).

## Current Project State
```
server/PropelIQ.Api/
├── Program.cs
├── Data/AppDbContext.cs
├── Controllers/HealthController.cs
├── Middlewares/GlobalExceptionHandlerMiddleware.cs
├── Models/ApiErrorResponse.cs
└── appsettings.json
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/PropelIQ.Api.csproj` | Add Application Insights + Serilog sink NuGet packages |
| MODIFY | `server/PropelIQ.Api/Program.cs` | Register Serilog, Application Insights, AuditLogWriteService |
| MODIFY | `server/PropelIQ.Api/appsettings.json` | Add Serilog MinimumLevel + ApplicationInsights:ConnectionString placeholder |
| CREATE | `server/PropelIQ.Api/appsettings.Production.json` | Production log overrides (minimum level = Information) |
| CREATE | `server/PropelIQ.Api/Infrastructure/PiiDestructurePolicy.cs` | Serilog destructuring policy stripping PII fields |
| CREATE | `server/PropelIQ.Api/Infrastructure/RequestLoggingEnricher.cs` | Custom enricher for UserId, RequestId, masked IP |
| CREATE | `server/PropelIQ.Api/Services/AuditLogWriteService.cs` | SHA-256 hash + append-only DB write for Warning+ entries |
| MODIFY | `server/PropelIQ.Api/Data/AppDbContext.cs` | Add `SystemLogs` DbSet for audit-adjacent log persistence |

## External References
- [Application Insights for ASP.NET Core](https://learn.microsoft.com/en-us/azure/azure-monitor/app/asp-net-core)
- [Serilog.AspNetCore 8.x](https://github.com/serilog/serilog-aspnetcore#readme)
- [Serilog Sinks — Application Insights](https://github.com/serilog/serilog-sinks-applicationinsights#readme)
- [Serilog Destructuring Policies](https://github.com/serilog/serilog/wiki/Destructuring)
- [Application Insights Custom Metrics (TelemetryClient)](https://learn.microsoft.com/en-us/azure/azure-monitor/app/api-custom-events-metrics)
- [Serilog File Sink with Rolling Interval](https://github.com/serilog/serilog-sinks-file#readme)

## Build Commands
```bash
# Run API with logging output
dotnet run --project server/PropelIQ.Api --environment Production

# View rolling log file
type server\logs\app.json

# Test Application Insights connection
dotnet run --project server/PropelIQ.Api --environment Development
```

## Implementation Validation Strategy
- [ ] Make HTTP request; Application Insights Live Metrics shows request with `RequestId`, `DurationMs`, `StatusCode`
- [ ] Trigger an unhandled exception; verify Application Insights shows `Critical` severity alert within 60 seconds
- [ ] Emit a `Warning` log entry; verify it appears in `system_logs` DB table with SHA-256 hash
- [ ] Call `TelemetryClient.TrackMetric("extraction_duration_ms", value)`; verify metric visible in Metrics Explorer
- [ ] Run in Production environment; confirm no `Debug`/`Trace` entries in stdout
- [ ] Disconnect Application Insights (set invalid key); verify log entries write to `/logs/app.json` fallback
- [ ] Verify no PII fields (`email`, `phone`, `ssn`) appear in log output

## Implementation Checklist
- [x] Add Application Insights + Serilog NuGet packages
- [x] Configure `UseSerilog()` with JSON console + Application Insights + file fallback sinks
- [x] Implement `PiiDestructurePolicy` to strip PII-matching object properties
- [x] Implement `RequestLoggingEnricher` enriching with UserId, RequestId, masked IP
- [x] Register `AddApplicationInsightsTelemetry` with connection string from config
- [x] Create `AuditLogWriteService` with SHA-256 hash and DB append-only write
- [x] Configure environment-specific log level in `appsettings.Production.json`
- [x] Add `SystemLogs` DbSet to `AppDbContext`; create EF Core migration
- [x] Verify PII scrubbing: log a test object with email field; confirm email absent from output
- [ ] Verify file fallback: disable Application Insights; confirm entries appear in `/logs/app.json`
