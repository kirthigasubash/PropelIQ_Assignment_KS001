# Task - TASK_001

## Requirement Reference
- **User Story**: US_059 — Database Query Optimization & Indexing
- **Story Location**: `.propel/context/tasks/EP-009/us_059/us_059.md`
- **Acceptance Criteria**:
  - AC-1: Queries >500ms → listed in performance report with execution plan.
  - AC-2: After indexes applied → p95 latency ≤200ms for indexed columns under 1,000 concurrent users.
  - AC-3: `GET /appointments/available-slots` → p95 ≤2s under 1,000 concurrent users.
  - AC-4: N+1 queries fixed with `Include()` or batch fetching; query count reduced from N+1 to 2.
  - AC-5: No `SELECT *` in production code paths.
- **Edge Cases**:
  - Index degrades writes >20% → revisit index strategy.
  - Covering index too large → split into partial indexes.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | No |
| **Figma URL** | N/A |
| **Wireframe Status** | N/A |
| **Wireframe Path/URL** | N/A |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| ORM | Entity Framework Core | 8.x |
| Database | PostgreSQL | 15+ |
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
Enable `LogTo` slow query logging in EF Core (threshold 500ms). Profile the critical paths: slot availability, patient lookup, and appointment list. Apply targeted indexes via EF Core `HasIndex()` in model builder and migrations. Fix identified N+1 patterns with `.Include()`. Add a `docs/db-performance-notes.md` summarising applied indexes and benchmarks.

## Dependent Tasks
- `EP-DATA/us_007` through `EP-DATA/us_013` — All entities must exist before indexing.

## Impacted Components
- `server/PropelIQ.Api/Data/AppDbContext.cs` — add `HasIndex` configurations
- `server/PropelIQ.Api/Data/Migrations/` — new migration for performance indexes
- `docs/db-performance-notes.md` — new performance documentation

## Implementation Plan
1. Enable EF Core slow-query logging: `optionsBuilder.LogTo(Log.Information, [DbLoggerCategory.Database.Command.Name], LogLevel.Information).EnableSensitiveDataLogging(false)`. Threshold: `CommandTimeout = 30` (EF); log queries >500ms.
2. Identify and add missing indexes via `HasIndex` in `OnModelCreating`:
   - `Appointment.SlotTime` + `Appointment.Status` composite index.
   - `Appointment.PatientId` index.
   - `Patient.email_hash` unique index (from encryption task).
   - `AuditLog.(action_timestamp, user_id)` composite index.
   - `MedicalCode.(patient_id, staff_verified)` partial index.
3. Fix N+1 in `AppointmentsService.GetTodayQueueAsync`: add `.Include(a => a.Patient)`.
4. Replace any `SELECT *` EF queries with explicit `.Select(a => new AppointmentDto(...))` projections.
5. Generate migration `Add_PerformanceIndexes_YYYYMMDDHHMMSS`; include write-benchmark step in migration script comments.
6. Create `docs/db-performance-notes.md` with p95 before/after metrics and index rationale.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/Data/AppDbContext.cs` | Add performance indexes |
| CREATE | `server/PropelIQ.Api/Data/Migrations/Add_PerformanceIndexes_*.cs` | New EF Core migration |
| CREATE | `docs/db-performance-notes.md` | Index documentation + benchmark results |

## Build Commands
```bash
dotnet ef migrations add Add_PerformanceIndexes
dotnet ef database update
```

## Implementation Validation Strategy
- Run `EXPLAIN ANALYZE` on slot query before/after: confirm index scan used
- Load test 1,000 concurrent users: p95 ≤200ms for indexed slot query
- N+1 fix: log query count before/after; confirm reduction from N+1 to 2
- No `SELECT *` in non-test code (grep verify)

## Implementation Checklist
- [ ] Enable EF Core slow query logging at 500ms threshold
- [ ] Add composite index on `(slot_time, status)` for slot availability query
- [ ] Add composite index on `(action_timestamp, user_id)` for audit log queries
- [ ] Fix N+1 in queue service with `.Include(a => a.Patient)`
- [ ] Replace all SELECT * patterns with explicit DTO projections
- [ ] Create `Add_PerformanceIndexes` migration
- [ ] Document indexes and benchmark results in `docs/db-performance-notes.md`
