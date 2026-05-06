# Task - TASK_001

## Requirement Reference
- **User Story**: US_010 — MedicalCode, AuditLog & DataConflict Entity Schema
- **Story Location**: `.propel/context/tasks/EP-DATA/us_010/us_010.md`
- **Acceptance Criteria**:
  - AC-1: `medical_codes` table has UUID PK, patient_id FK, icd10_code, cpt_code, source_document_id FK, ai_confidence_score DECIMAL, staff_verified BOOLEAN (default false), verified_by_id FK (ON DELETE SET NULL), verification_timestamp.
  - AC-2: `audit_logs` table has UUID PK, user_id, action_type, resource_id, resource_type, action_timestamp (not-null), ip_address, outcome, immutable_hash; NO UPDATE/DELETE granted to the application DB role.
  - AC-3: Application DB user cannot UPDATE or DELETE from `audit_logs`; PostgreSQL returns PERMISSION DENIED.
  - AC-4: `data_conflicts` table has UUID PK, patient_id FK, conflicting_fields TEXT[], severity_level enum (critical/high/medium), resolution_status enum (open/resolved), created_at, resolved_at.
  - AC-5: Composite query on `(patient_id, severity_level='critical', resolution_status='open')` served in <50ms via composite index.
- **Edge Cases**:
  - Deleted staff on `verified_by_id`: FK `ON DELETE SET NULL`; approval event preserved.
  - `immutable_hash` = SHA256(user_id || action_type || resource_id || action_timestamp) computed at application insert time.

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
Define EF Core entities and migration for `MedicalCode`, `AuditLog`, and `DataConflict`. The critical compliance requirement is the `audit_logs` table immutability: the application DB role is granted only INSERT + SELECT privileges, enforced via a `REVOKE UPDATE, DELETE` SQL statement in the migration. Implements PostgreSQL TEXT[] array for `conflicting_fields`, severity/resolution enums, composite index for conflict queries, and `immutable_hash` computed at app layer.

## Dependent Tasks
- `EP-DATA/us_007/task_001_db_patient_staff_schema.md` — Patient/Staff entities needed for FKs.
- `EP-DATA/us_009/task_001_db_clinical_document_schema.md` — ClinicalDocument entity needed for MedicalCode source_document_id FK.

## Impacted Components
- `server/PropelIQ.Api/Entities/MedicalCode.cs`
- `server/PropelIQ.Api/Entities/AuditLog.cs`
- `server/PropelIQ.Api/Entities/DataConflict.cs`
- `server/PropelIQ.Api/Data/AppDbContext.cs`
- `server/PropelIQ.Api/Migrations/` — migration with REVOKE SQL

## Implementation Plan
1. Create `MedicalCode.cs`: `Id (Guid PK)`, `PatientId (Guid FK)`, `Icd10Code`, `CptCode`, `SourceDocumentId (Guid FK)`, `AiConfidenceScore (decimal)`, `StaffVerified (bool default false)`, `VerifiedById (Guid? FK ON DELETE SET NULL)`, `VerificationTimestamp (DateTime?)`.
2. Create `AuditLog.cs`: `Id (Guid PK)`, `UserId (string)`, `ActionType`, `ResourceId`, `ResourceType`, `ActionTimestamp (DateTime, required)`, `IpAddress`, `Outcome`, `ImmutableHash`; configure as append-only via EF convention (no update/delete tracking).
3. Create `DataConflict.cs`: `Id (Guid PK)`, `PatientId (Guid FK)`, `ConflictingFields (string[] mapped as TEXT[])`, `SeverityLevel (ConflictSeverity enum)`, `ResolutionStatus (ResolutionStatus enum)`, `CreatedAt`, `ResolvedAt (DateTime?)`.
4. Configure Fluent API: CHECK constraints on `SeverityLevel` and `ResolutionStatus`; composite index on `(patient_id, severity_level, resolution_status)`.
5. In migration Up(), add raw SQL: `REVOKE UPDATE, DELETE ON TABLE audit_logs FROM [app_user]`; add to Down() a corresponding GRANT.
6. Define `ConflictSeverity` enum (Critical, High, Medium) and `ResolutionStatus` enum (Open, Resolved).
7. Run `dotnet ef migrations add AddMedicalCodeAuditConflictSchema`.

## Current Project State
```
server/PropelIQ.Api/
├── Entities/{Patient, Staff, Session, Appointment, InsuranceRecord, ClinicalDocument, ExtractedData}.cs
├── Data/AppDbContext.cs
└── Migrations/…
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Entities/MedicalCode.cs` | Medical code entity with AI confidence and verification |
| CREATE | `server/PropelIQ.Api/Entities/AuditLog.cs` | Immutable audit log entity |
| CREATE | `server/PropelIQ.Api/Entities/DataConflict.cs` | Data conflict entity with TEXT[] array |
| CREATE | `server/PropelIQ.Api/Entities/Enums/ConflictSeverity.cs` | Critical/High/Medium enum |
| CREATE | `server/PropelIQ.Api/Entities/Enums/ResolutionStatus.cs` | Open/Resolved enum |
| MODIFY | `server/PropelIQ.Api/Data/AppDbContext.cs` | Add MedicalCode/AuditLog/DataConflict DbSets |
| CREATE | `server/PropelIQ.Api/Migrations/YYYYMMDD_AddMedicalCodeAuditConflictSchema.*` | Migration with REVOKE SQL for audit_logs immutability |

## External References
- [PostgreSQL REVOKE Privileges](https://www.postgresql.org/docs/15/sql-revoke.html)
- [Npgsql Array Type Mapping (TEXT[])](https://www.npgsql.org/efcore/mapping/array.html)
- [EF Core HasCheckConstraint](https://learn.microsoft.com/en-us/ef/core/modeling/indexes#check-constraints)
- [SHA-256 in .NET (System.Security.Cryptography)](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.sha256)

## Build Commands
```bash
dotnet ef migrations add AddMedicalCodeAuditConflictSchema --project server/PropelIQ.Api
dotnet ef database update --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] Migration applies; all three tables created with correct columns
- [ ] Application DB user attempts `UPDATE audit_logs SET outcome='test' WHERE id=...` → PERMISSION DENIED
- [ ] Application DB user attempts `DELETE FROM audit_logs WHERE id=...` → PERMISSION DENIED
- [ ] INSERT into `data_conflicts` with invalid `severity_level` → CHECK constraint error
- [ ] Query `(patient_id, severity_level='critical', resolution_status='open')` uses composite index (verify with EXPLAIN)
- [ ] TEXT[] column `conflicting_fields` stores and retrieves string arrays correctly

## Implementation Checklist
- [ ] Create `MedicalCode.cs` with all DR-005 fields
- [ ] Create `AuditLog.cs` configured as append-only; `ImmutableHash` computed at application layer
- [ ] Create `DataConflict.cs` with TEXT[] `conflicting_fields` and enum columns
- [ ] Define `ConflictSeverity` and `ResolutionStatus` enums
- [ ] Configure composite index on `(patient_id, severity_level, resolution_status)`
- [ ] Add `REVOKE UPDATE, DELETE ON audit_logs` via `migrationBuilder.Sql` in migration Up()
- [ ] Apply migration; verify REVOKE by attempting UPDATE/DELETE as app user
- [ ] Verify TEXT[] column round-trips correctly
