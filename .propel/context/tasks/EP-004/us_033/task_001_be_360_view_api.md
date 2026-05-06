# Task - TASK_001

## Requirement Reference
- **User Story**: US_033 — 360-Degree Patient View Generation
- **Story Location**: `.propel/context/tasks/EP-004/us_033/us_033.md`
- **Acceptance Criteria**:
  - AC-1: `GET /patients/{id}/360-view` → unified JSON: vitals (latest), medications (de-duped), conditions, allergies, open conflicts.
  - AC-3: New document processed → view reflects latest extractions on refresh (cached snapshot rebuilt).
  - AC-5: No documents uploaded → dedicated empty state; no null arrays in response.
- **Edge Cases**:
  - 50+ documents → view pre-built by async job on each extraction; staff accesses cached snapshot.
  - Patient role → HTTP 403.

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
| Cache | Redis | 7.0+ |
| Database | PostgreSQL | 15+ |
| Messaging | RabbitMQ | latest |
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
Implement `GET /api/patients/{id}/360-view` that returns a pre-computed cached snapshot. A `PatientViewRebuildWorker` listens to `ExtractionCompleteEvent`, aggregates `extracted_data` (vitals latest, medications canonical, conditions, allergies), open conflicts, and stores the snapshot in Redis (`patient:360:{id}` TTL 1 hour). Cache invalidated on each new extraction. Staff-only endpoint via RBAC.

## Dependent Tasks
- `EP-004/us_032/task_001_be_conflict_detection_service.md` — Open conflicts aggregated.
- `EP-DATA/us_009/task_001_db_clinical_document_schema.md` — `ExtractedData` entity.

## Impacted Components
- `server/PropelIQ.Api/Controllers/PatientsController.cs` — add GET /360-view action
- `server/PropelIQ.Api/Services/PatientViewAggregationService.cs` — new
- `server/PropelIQ.Api/Workers/PatientViewRebuildWorker.cs` — new

## Implementation Plan
1. Create `PatientView360Dto`: `{ Vitals, Medications[], Conditions[], Allergies[], OpenConflicts[], GeneratedAt }`.
2. `PatientViewAggregationService.BuildAsync(patientId)`:
   - Vitals: latest values per field from `extracted_data` ordered by `source_document.upload_date desc`.
   - Medications: canonical only (`is_alias = false`).
   - Conditions/allergies: distinct from `extracted_data`.
   - Conflicts: `WHERE patient_id = X AND resolution_status = open`.
   - If zero documents → return `{ hasDocuments: false, ... }` with no null arrays (empty lists).
3. Cache with `patient:360:{patientId}` Redis key TTL 1 hour.
4. `PatientViewRebuildWorker`: subscribe to `extraction.complete`; call `BuildAsync`; store in Redis.
5. `GET /api/patients/{id}/360-view`: `[Authorize(Roles="Staff")]`; read from Redis; on miss → call `BuildAsync` synchronously.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/Controllers/PatientsController.cs` | Add GET /360-view Staff-only endpoint |
| CREATE | `server/PropelIQ.Api/Services/PatientViewAggregationService.cs` | Aggregation logic |
| CREATE | `server/PropelIQ.Api/Workers/PatientViewRebuildWorker.cs` | Async rebuild on extraction complete |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- GET /360-view with Documents → returns vitals/medications/conditions with latest values
- Patient role → 403 Forbidden
- No documents → `{ hasDocuments: false }` with empty lists (no null arrays)
- New extraction → cache invalidated; next GET returns updated snapshot

## Implementation Checklist
- [ ] Create `PatientView360Dto` with complete field structure
- [ ] Implement `PatientViewAggregationService.BuildAsync` with all data sources
- [ ] Return empty lists (never null arrays) when no documents
- [ ] Cache snapshot in Redis with 1-hour TTL
- [ ] Create `PatientViewRebuildWorker` triggered by `ExtractionCompleteEvent`
- [ ] Add Staff-only `GET /360-view` endpoint with Redis cache lookup
