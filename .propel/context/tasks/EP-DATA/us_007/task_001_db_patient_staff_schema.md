# Task - TASK_001

## Requirement Reference
- **User Story**: US_007 — Patient, Staff & Session Entity Schema
- **Story Location**: `.propel/context/tasks/EP-DATA/us_007/us_007.md`
- **Acceptance Criteria**:
  - AC-1: `patients` table has UUID PK, unique email, phone, dob, insurance_id, demographics JSONB, account_status, timestamps; index on `email`.
  - AC-2: `staff` table has UUID PK, unique email, role enum (front_desk/call_center/admin), last_login, permissions JSONB, status; indexes on `email` and `role`.
  - AC-3: `sessions` table has UUID PK, staff_id FK, unique session_token, login_timestamp, last_activity, timeout_minutes (default 15); index on `session_token`.
  - AC-4: Duplicate email insert raises unique constraint violation; no duplicate row.
  - AC-5: Soft-deleted Patient does not appear in default EF Core queries (`deleted_at IS NULL` global query filter).
- **Edge Cases**:
  - Unexpected JSONB keys: stored silently; validated at app layer.
  - `staff.role` checked by PostgreSQL `CHECK` constraint and EF Core enum mapping; invalid values rejected at DB level.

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
| DB Driver | Npgsql | 8.x |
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
Define EF Core entity classes and `DbContext` configuration for the `Patient`, `Staff`, and `Session` domain entities. Creates a migration that produces the exact table schema required by DR-001 and DR-007, including JSONB column typing, UUID primary keys, soft-delete global query filter, role enum CHECK constraint, and all required indexes.

## Dependent Tasks
- `EP-TECH/us_002/task_001_be_api_scaffold.md` — .NET backend with EF Core must be scaffolded first.

## Impacted Components
- `server/PropelIQ.Api/Data/AppDbContext.cs` — DbSets + Fluent API configuration
- `server/PropelIQ.Api/Entities/Patient.cs` — Patient EF entity
- `server/PropelIQ.Api/Entities/Staff.cs` — Staff EF entity
- `server/PropelIQ.Api/Entities/Session.cs` — Session EF entity
- `server/PropelIQ.Api/Migrations/` — new migration file

## Implementation Plan
1. Create `Patient.cs`: `Id (Guid PK)`, `Email (string, required)`, `Phone`, `DateOfBirth`, `InsuranceId`, `Demographics (string JSONB)`, `AccountStatus (enum)`, `DeletedAt (DateTime?)`, `CreatedAt`, `UpdatedAt`.
2. Create `Staff.cs`: `Id (Guid PK)`, `Email (string, required)`, `Role (StaffRole enum)`, `LastLogin`, `Permissions (string JSONB)`, `Status`, `CreatedAt`.
3. Create `Session.cs`: `Id (Guid PK)`, `StaffId (Guid FK)`, `SessionToken (string, required)`, `LoginTimestamp`, `LastActivity`, `TimeoutMinutes (int default 15)`.
4. Configure Fluent API in `AppDbContext.OnModelCreating`: unique constraints on `Patient.Email`, `Staff.Email`, `Session.SessionToken`; indexes on `Patient.Email`, `Staff.Email`, `Staff.Role`, `Session.SessionToken`; `HasCheckConstraint` for `staff.role`; JSONB column type via `HasColumnType("jsonb")`.
5. Apply global query filter on `Patient`: `.HasQueryFilter(p => p.DeletedAt == null)`.
6. Run `dotnet ef migrations add AddPatientStaffSessionSchema` and inspect the migration file; verify column types match spec.

## Current Project State
```
server/PropelIQ.Api/
├── Data/AppDbContext.cs   ← Has empty constructor; to be extended
├── Migrations/InitialCreate.*
└── Program.cs
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Entities/Patient.cs` | Patient EF entity with soft-delete support |
| CREATE | `server/PropelIQ.Api/Entities/Staff.cs` | Staff EF entity with role enum |
| CREATE | `server/PropelIQ.Api/Entities/Session.cs` | Session EF entity with staff FK |
| CREATE | `server/PropelIQ.Api/Entities/Enums/StaffRole.cs` | StaffRole enum: FrontDesk, CallCenter, Admin |
| CREATE | `server/PropelIQ.Api/Entities/Enums/AccountStatus.cs` | AccountStatus enum |
| MODIFY | `server/PropelIQ.Api/Data/AppDbContext.cs` | Add DbSets + Fluent API (constraints, indexes, JSONB, global filter) |
| CREATE | `server/PropelIQ.Api/Migrations/YYYYMMDD_AddPatientStaffSessionSchema.*` | EF Core migration files |

## External References
- [EF Core 8 Global Query Filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)
- [Npgsql EF Core — PostgreSQL-Specific Types (JSONB)](https://www.npgsql.org/efcore/mapping/json.html)
- [EF Core Indexes with Fluent API](https://learn.microsoft.com/en-us/ef/core/modeling/indexes)
- [EF Core Check Constraints](https://learn.microsoft.com/en-us/ef/core/modeling/indexes#check-constraints)
- [PostgreSQL UUID Primary Keys](https://www.postgresql.org/docs/15/datatype-uuid.html)

## Build Commands
```bash
# Add migration
dotnet ef migrations add AddPatientStaffSessionSchema --project server/PropelIQ.Api

# Apply migration
dotnet ef database update --project server/PropelIQ.Api

# List migrations
dotnet ef migrations list --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] `dotnet ef database update` applies migration without errors
- [ ] `\d patients` in psql confirms all columns, types, and constraints match AC-1
- [ ] `\d staff` confirms AC-2 columns, role CHECK constraint, and indexes
- [ ] `\d sessions` confirms AC-3 columns and `session_token` unique index
- [ ] INSERT duplicate email into `patients` returns unique constraint error
- [ ] Query a soft-deleted patient record; verify it is excluded from default EF Core query results
- [ ] INSERT invalid `staff.role` value; verify PostgreSQL CHECK constraint violation

## Implementation Checklist
- [x] Create `Patient.cs` entity with all DR-001 fields + soft-delete `DeletedAt`
- [x] Create `Staff.cs` entity with `StaffRole` enum and permissions JSONB
- [x] Create `Session.cs` entity with staff FK and default timeout
- [x] Define `StaffRole` and `AccountStatus` enums
- [x] Configure Fluent API in `AppDbContext`: JSONB types, unique constraints, indexes, CHECK constraint
- [x] Apply `HasQueryFilter` soft-delete filter on `Patient`
- [ ] Generate and review EF Core migration; confirm SQL matches expected schema
- [ ] Apply migration to local PostgreSQL; verify with psql inspection
