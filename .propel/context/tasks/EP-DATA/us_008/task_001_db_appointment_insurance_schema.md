# Task - TASK_001

## Requirement Reference
- **User Story**: US_008 — Appointment & Insurance Record Entity Schema
- **Story Location**: `.propel/context/tasks/EP-DATA/us_008/us_008.md`
- **Acceptance Criteria**:
  - AC-1: `appointments` table has UUID PK, patient_id FK (ON DELETE SET NULL), staff_id FK (ON DELETE SET NULL), slot_time (not-null), status enum, preferred_slot_time, swap_timestamp, created_at; indexes on patient_id, staff_id, slot_time.
  - AC-2: Invalid appointment status values rejected by CHECK constraint; valid: booked/waitlist/checked-in/cancelled.
  - AC-3: `insurance_records` table has UUID PK, unique insurance_name, id_pattern (not-null), validation_rules JSONB.
  - AC-4: Soft-deleted patient leaves appointment `patient_id` as NULL; records retained for audit.
  - AC-5: `LIKE '%Blue%'` query on `insurance_name` returns in <100ms via GIN index.
- **Edge Cases**:
  - Concurrent double-booking prevented by partial unique index on `(slot_time, status='booked')`.
  - Past appointments retained for compliance with `status = 'cancelled'` + `deleted_at` timestamp; no hard DELETE.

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
Define EF Core entity classes for `Appointment` and `InsuranceRecord` domain entities. Creates a migration that produces the exact table schema required by DR-002 and DR-008, including appointment status enum + CHECK constraint, foreign keys with `ON DELETE SET NULL`, a partial unique index to prevent double-booking, and a GIN index on `insurance_name` for fast `LIKE` lookups.

## Dependent Tasks
- `EP-DATA/us_007/task_001_db_patient_staff_schema.md` — Patient and Staff entities must exist for foreign keys.

## Impacted Components
- `server/PropelIQ.Api/Data/AppDbContext.cs` — new DbSets + Fluent API configuration
- `server/PropelIQ.Api/Entities/Appointment.cs` — Appointment EF entity
- `server/PropelIQ.Api/Entities/InsuranceRecord.cs` — InsuranceRecord EF entity
- `server/PropelIQ.Api/Migrations/` — new migration file

## Implementation Plan
1. Create `Appointment.cs`: `Id (Guid PK)`, `PatientId (Guid? FK ON DELETE SET NULL)`, `StaffId (Guid? FK ON DELETE SET NULL)`, `SlotTime (DateTime, required)`, `Status (AppointmentStatus enum)`, `PreferredSlotTime (DateTime?)`, `SwapTimestamp (DateTime?)`, `DeletedAt (DateTime?)`, `CreatedAt`.
2. Create `InsuranceRecord.cs`: `Id (Guid PK)`, `InsuranceName (string, unique, required)`, `IdPattern (string, required)`, `ValidationRules (string JSONB)`.
3. Configure Fluent API: `Appointment` FK with `OnDelete(DeleteBehavior.SetNull)` for both patient and staff; `HasCheckConstraint` for `status` values; composite partial unique index `(slot_time) WHERE status='booked'` via raw SQL in migration; indexes on `patient_id`, `staff_id`, `slot_time`.
4. Configure GIN index on `insurance_records.insurance_name` via raw SQL in migration for fast LIKE queries.
5. Add `AppointmentStatus` enum: `Booked`, `Waitlist`, `CheckedIn`, `Cancelled`.
6. Run `dotnet ef migrations add AddAppointmentInsuranceSchema`; review SQL output; apply.

## Current Project State
```
server/PropelIQ.Api/
├── Entities/Patient.cs
├── Entities/Staff.cs
├── Entities/Session.cs
├── Data/AppDbContext.cs  ← Extended with Patient/Staff/Session DbSets
└── Migrations/…
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Entities/Appointment.cs` | Appointment EF entity with nullable FKs |
| CREATE | `server/PropelIQ.Api/Entities/InsuranceRecord.cs` | InsuranceRecord entity with JSONB validation_rules |
| CREATE | `server/PropelIQ.Api/Entities/Enums/AppointmentStatus.cs` | Appointment status enum |
| MODIFY | `server/PropelIQ.Api/Data/AppDbContext.cs` | Add Appointment/InsuranceRecord DbSets + Fluent API |
| CREATE | `server/PropelIQ.Api/Migrations/YYYYMMDD_AddAppointmentInsuranceSchema.*` | EF Core migration with partial index + GIN index raw SQL |

## External References
- [EF Core Relationships — DeleteBehavior.SetNull](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/navigations#cascade-delete)
- [EF Core HasCheckConstraint](https://learn.microsoft.com/en-us/ef/core/modeling/indexes#check-constraints)
- [PostgreSQL Partial Indexes](https://www.postgresql.org/docs/15/indexes-partial.html)
- [PostgreSQL GIN Index for Text Search](https://www.postgresql.org/docs/15/gin-intro.html)
- [Npgsql EF Core JSONB Mapping](https://www.npgsql.org/efcore/mapping/json.html)

## Build Commands
```bash
dotnet ef migrations add AddAppointmentInsuranceSchema --project server/PropelIQ.Api
dotnet ef database update --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] `dotnet ef database update` applies without errors
- [ ] `appointments` table columns match AC-1 exactly
- [ ] Insertion of invalid `status` value triggers CHECK constraint error
- [ ] `insurance_records` table columns match AC-3; GIN index visible in `\d insurance_records`
- [ ] Deleting patient sets `appointments.patient_id` to NULL
- [ ] Concurrent INSERT of two appointments with same `slot_time` and status `booked` — second insert fails on partial unique index
- [ ] `LIKE '%Blue%'` query on `insurance_name` executes using index (verify with `EXPLAIN`)

## Implementation Checklist
- [ ] Create `Appointment.cs` entity with nullable patient_id/staff_id FKs
- [ ] Create `InsuranceRecord.cs` entity with JSONB validation_rules
- [ ] Define `AppointmentStatus` enum (Booked/Waitlist/CheckedIn/Cancelled)
- [ ] Configure Fluent API: `DeleteBehavior.SetNull` on patient/staff FKs
- [ ] Add CHECK constraint on appointment status via `HasCheckConstraint`
- [ ] Add partial unique index `(slot_time) WHERE status='booked'` in migration raw SQL
- [ ] Add GIN index on `insurance_name` via `migrationBuilder.Sql` in migration
- [ ] Add indexes on `patient_id`, `staff_id`, `slot_time`
- [ ] Apply and verify migration; inspect with psql
