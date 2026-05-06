# Task - TASK_001

## Requirement Reference
- **User Story**: US_009 — Clinical Document & Extracted Data Entity Schema
- **Story Location**: `.propel/context/tasks/EP-DATA/us_009/us_009.md`
- **Acceptance Criteria**:
  - AC-1: `clinical_documents` table has UUID PK, patient_id FK, upload_time (not-null), file_path (not-null), document_type enum (PDF/JPG/PNG/DOCX), extraction_status enum (pending/completed/failed), file_hash (SHA-256), created_at.
  - AC-2: Unique constraint on `(patient_id, file_hash)` prevents duplicate document upload; API returns HTTP 409.
  - AC-3: `extracted_data` table has UUID PK, patient_id FK, document_id FK, vitals JSONB, medications JSONB, conditions JSONB, extraction_confidence DECIMAL (0–1), ai_model_version, created_at.
  - AC-4: `extraction_confidence` outside 0–1 rejected by CHECK constraint.
  - AC-5: `extraction_status` transitions follow `pending → completed` or `pending → failed`; reverse transitions rejected by DB trigger.
- **Edge Cases**:
  - Deleted `file_path`: treated as logical pointer; physical deletion by scheduled cleanup job; DB record soft-deleted.
  - Large JSONB vitals: handled by PostgreSQL TOAST; queried via path operators.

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
Define EF Core entities and migration for `ClinicalDocument` and `ExtractedData`. Implements the document deduplication constraint `(patient_id, file_hash)`, enums for document type and extraction status, a CHECK constraint on confidence score, JSONB columns for clinical data fields, and a PostgreSQL trigger to enforce valid extraction_status state transitions.

## Dependent Tasks
- `EP-DATA/us_007/task_001_db_patient_staff_schema.md` — Patient entity must exist for FK.

## Impacted Components
- `server/PropelIQ.Api/Entities/ClinicalDocument.cs`
- `server/PropelIQ.Api/Entities/ExtractedData.cs`
- `server/PropelIQ.Api/Data/AppDbContext.cs`
- `server/PropelIQ.Api/Migrations/` — new migration with trigger SQL

## Implementation Plan
1. Create `ClinicalDocument.cs`: all DR-003 fields; `DocumentType` and `ExtractionStatus` enums; `FileHash (string)`.
2. Create `ExtractedData.cs`: all DR-004 fields; JSONB columns for Vitals, Medications, Conditions; `ExtractionConfidence (decimal)`.
3. Configure Fluent API: composite unique constraint on `(patient_id, file_hash)`; CHECK constraints on `document_type` and `extraction_status`; CHECK `extraction_confidence BETWEEN 0 AND 1`.
4. Add state-transition trigger via `migrationBuilder.Sql`: `CREATE OR REPLACE FUNCTION enforce_extraction_status_transition()` — rejects updates where `new.extraction_status < old.extraction_status` (ordinal guard).
5. Define `DocumentType` enum: `Pdf`, `Jpg`, `Png`, `Docx`.
6. Define `ExtractionStatus` enum: `Pending`, `Completed`, `Failed`.
7. Add soft-delete `DeletedAt` field on `ClinicalDocument` with global query filter.
8. Run migration; verify trigger and constraint SQL in generated file.

## Current Project State
```
server/PropelIQ.Api/
├── Entities/Patient.cs, Staff.cs, Session.cs
├── Entities/Enums/StaffRole.cs, AccountStatus.cs, AppointmentStatus.cs
├── Data/AppDbContext.cs
└── Migrations/…
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Entities/ClinicalDocument.cs` | Clinical document entity with deduplication hash |
| CREATE | `server/PropelIQ.Api/Entities/ExtractedData.cs` | Extracted data entity with JSONB fields |
| CREATE | `server/PropelIQ.Api/Entities/Enums/DocumentType.cs` | PDF/JPG/PNG/DOCX enum |
| CREATE | `server/PropelIQ.Api/Entities/Enums/ExtractionStatus.cs` | Pending/Completed/Failed enum |
| MODIFY | `server/PropelIQ.Api/Data/AppDbContext.cs` | Add ClinicalDocument/ExtractedData DbSets + Fluent API |
| CREATE | `server/PropelIQ.Api/Migrations/YYYYMMDD_AddClinicalDocumentSchema.*` | Migration including status-transition trigger SQL |

## External References
- [EF Core Composite Keys and Constraints](https://learn.microsoft.com/en-us/ef/core/modeling/keys)
- [PostgreSQL Trigger Functions](https://www.postgresql.org/docs/15/plpgsql-trigger.html)
- [Npgsql JSONB Column Mapping](https://www.npgsql.org/efcore/mapping/json.html)
- [EF Core HasCheckConstraint](https://learn.microsoft.com/en-us/ef/core/modeling/indexes#check-constraints)

## Build Commands
```bash
dotnet ef migrations add AddClinicalDocumentSchema --project server/PropelIQ.Api
dotnet ef database update --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] Migration applies cleanly; `clinical_documents` and `extracted_data` tables created
- [ ] INSERT duplicate `(patient_id, file_hash)` returns unique constraint error → maps to HTTP 409
- [ ] INSERT invalid `document_type` or `extraction_status` value triggers CHECK constraint
- [ ] INSERT `extraction_confidence = 1.5` triggers CHECK constraint
- [ ] UPDATE `extraction_status` from `completed → pending` is rejected by trigger
- [ ] JSONB vitals field stores and retrieves nested JSON structure correctly

## Implementation Checklist
- [ ] Create `ClinicalDocument.cs` with all DR-003 fields + soft-delete
- [ ] Create `ExtractedData.cs` with JSONB vitals/medications/conditions
- [ ] Define `DocumentType` and `ExtractionStatus` enums
- [ ] Configure composite unique constraint `(patient_id, file_hash)` in Fluent API
- [ ] Add CHECK constraints on `document_type`, `extraction_status`, `extraction_confidence`
- [ ] Add state-transition trigger via `migrationBuilder.Sql` in migration
- [ ] Apply migration and verify table schemas with psql
- [ ] Test duplicate file_hash insert → confirm unique constraint fires
