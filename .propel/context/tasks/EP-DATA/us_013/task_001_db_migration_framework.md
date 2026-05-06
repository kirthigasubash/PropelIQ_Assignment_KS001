# Task - TASK_001

## Requirement Reference
- **User Story**: US_013 — Zero-Downtime Migration Framework
- **Story Location**: `.propel/context/tasks/EP-DATA/us_013/us_013.md`
- **Acceptance Criteria**:
  - AC-1: `dotnet ef database update` applies migration to live DB without dropping open connections or generating HTTP 503s.
  - AC-2: CI pipeline detects destructive migrations (DROP COLUMN, DROP TABLE) and requires explicit approval before production.
  - AC-3: Mid-migration failure triggers automatic rollback to previous version with dev team alert.
  - AC-4: Concurrent migration branches detected; EF Core requires manual merge/reorder before proceeding.
  - AC-5: `dotnet ef migrations list` shows all applied migrations with timestamps in ascending order, matching production state.
- **Edge Cases**:
  - Migration taking >5 minutes: convert to two-phase expansion-contraction pattern to avoid long locks.
  - All migration scripts committed to source control with PR approval requirement.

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
| ORM | Entity Framework Core | 8.x |
| Database | PostgreSQL | 15+ |
| CI/CD | GitHub Actions | Latest |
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
Establish the migration governance framework that ensures zero-downtime schema changes for a live healthcare system. Adds EF Core migration tooling with a startup auto-migrate call (non-blocking), a CI pipeline step that static-analyzes migration files for destructive operations and gates them behind a manual approval, and a rollback-on-error handler. Documents the expansion-contraction pattern for long migrations and the branch-conflict resolution procedure.

## Dependent Tasks
- `EP-TECH/us_002/task_001_be_api_scaffold.md` — .NET backend with EF Core must exist.
- `EP-DATA/us_007/task_001_db_patient_staff_schema.md` — Initial schema must exist to validate migration framework.

## Impacted Components
- `server/PropelIQ.Api/Program.cs` — startup migration apply with error handling
- `server/PropelIQ.Api/Infrastructure/MigrationRunner.cs` — migration wrapper with rollback
- `.github/workflows/ci.yml` — destructive migration detection step
- `docs/migration-guide.md` — expansion-contraction pattern documentation

## Implementation Plan
1. Create `MigrationRunner.cs`: calls `dbContext.Database.MigrateAsync()` at startup inside a `try/catch`; on failure, logs `Critical` error with migration name and re-throws to prevent app from starting in an inconsistent state; does NOT attempt automatic rollback (rollback is handled by EF Core migration state table).
2. Modify `Program.cs`: call `MigrationRunner.RunAsync()` inside `app.Services.CreateScope()` before `app.Run()`.
3. Add destructive migration check to `.github/workflows/ci.yml`: a step using `dotnet ef migrations script` to generate SQL, then `grep -E "DROP TABLE|DROP COLUMN|ALTER COLUMN.*TYPE"` to detect destructive patterns; if found, set a `required-approval` status check via GitHub Environments.
4. Add migration branch conflict detection documentation: describe the `__EFMigrationsHistory` table conflict error and the `dotnet ef migrations remove` + rebase procedure.
5. Create `docs/migration-guide.md`: covers three scenarios — (a) additive migrations (safe, auto-apply), (b) destructive migrations (expansion-contraction pattern), (c) data migrations (idempotent batch updates).
6. Add `MIGRATION_GUIDE` badge to README pointing to the guide.

## Current Project State
```
server/PropelIQ.Api/
├── Program.cs        ← Runs without migration logic
├── Data/AppDbContext.cs
└── Migrations/ (multiple migrations)
.github/workflows/ci.yml  ← Build + test only; no migration check
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Infrastructure/MigrationRunner.cs` | Startup migration executor with error handling |
| MODIFY | `server/PropelIQ.Api/Program.cs` | Call MigrationRunner before app.Run() |
| MODIFY | `.github/workflows/ci.yml` | Add destructive migration detection step |
| CREATE | `docs/migration-guide.md` | Expansion-contraction pattern + conflict resolution docs |
| MODIFY | `README.md` | Add migration guide reference |

## External References
- [EF Core Migrations in Production (Apply at Startup)](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying#apply-migrations-at-runtime)
- [EF Core Migrations — Resolving Conflicts](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing#resolving-conflicts)
- [Zero-Downtime DB Migrations — Expand and Contract Pattern](https://martinfowler.com/bliki/ParallelChange.html)
- [GitHub Actions Manual Approval (Environments)](https://docs.github.com/en/actions/managing-workflow-runs/reviewing-deployments)

## Build Commands
```bash
# Generate migration SQL for CI check
dotnet ef migrations script --project server/PropelIQ.Api --output migration.sql

# Check for destructive operations
grep -E "DROP TABLE|DROP COLUMN" migration.sql

# List migrations (verify order)
dotnet ef migrations list --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] Start API against live DB; `MigrationRunner` applies pending migrations without 503 errors
- [ ] Add a migration with `DROP COLUMN`; CI step detects it and blocks deployment pending approval
- [ ] Simulate mid-migration error; verify app starts in failed state with `Critical` log; DB remains at previous version
- [ ] Create two conflicting migration branches; `dotnet ef database update` reports `__EFMigrationsHistory` conflict
- [ ] `dotnet ef migrations list` output shows all migrations with timestamps in ascending order

## Implementation Checklist
- [ ] Create `MigrationRunner.cs` with `MigrateAsync` wrapped in try/catch + Critical log
- [ ] Register `MigrationRunner` call in `Program.cs` before `app.Run()`
- [ ] Add destructive migration grep step to `ci.yml` with manual approval gate
- [ ] Create `docs/migration-guide.md` covering additive, destructive, and data migration patterns
- [ ] Document branch conflict resolution (`dotnet ef migrations remove` + rebase) in migration guide
- [ ] Test startup migration on fresh DB; verify all migrations apply in order
- [ ] Test destructive migration detection in CI; confirm manual approval required
