# Task - TASK_001

## Requirement Reference
- **User Story**: US_032 — Document De-duplication & Critical Conflict Detection
- **Story Location**: `.propel/context/tasks/EP-004/us_032/us_032.md`
- **Acceptance Criteria**:
  - AC-1: Identical medication (name+dosage+frequency) across 2 docs → single stored instance; source recorded as alias.
  - AC-2: Conflicting vital values → `DataConflict` record with both values + source doc IDs + severity.
  - AC-3: Drug-drug interaction (e.g., warfarin+aspirin) → `DataConflict(severity=critical)` + real-time staff queue notification.
  - AC-5: Staff resolves conflict → `resolution_status = resolved`; accepted value marked canonical; audit log entry created.
- **Edge Cases**:
  - 10 docs with different BP readings → all retained; most recent shown as current; others form historical trend.
  - Conflict detection is rule-based (deterministic), not LLM-driven.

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
Implement `DeduplicationService` and `ConflictDetectionService` in the .NET API layer. Deduplication runs after each extraction event: exact-match on normalised medication name+dosage+frequency → merge. Conflict detection uses threshold-based rules (BP diff >20mmHg, drug-drug interaction lookup table) — no LLM. Adds a `PATCH /api/conflicts/{id}/resolve` endpoint for staff resolution. Publishes real-time conflict notifications via a staff notification RabbitMQ queue.

## Dependent Tasks
- `EP-004/us_030/task_001_ai_vitals_extraction.md` — Vitals stored in `extracted_data`.
- `EP-004/us_031/task_001_ai_medication_extraction.md` — Medications stored in `extracted_data`.
- `EP-DATA/us_010/task_001_db_medcode_audit_conflict_schema.md` — `DataConflict` entity.

## Impacted Components
- `server/PropelIQ.Api/Services/DeduplicationService.cs` — new
- `server/PropelIQ.Api/Services/ConflictDetectionService.cs` — new
- `server/PropelIQ.Api/Controllers/ConflictsController.cs` — new PATCH resolve endpoint
- `server/PropelIQ.Api/Data/drug_interaction_rules.json` — DDI rule list

## Implementation Plan
1. `DeduplicationService.DeduplicateMedicationsAsync(patientId)`:
   - Group by `(normalised_name, dosage, frequency)`; if count >1 → keep first `extracted_data_id` as canonical; others → set `is_alias = true, alias_of = canonicalId`.
2. `ConflictDetectionService.DetectAsync(patientId)`:
   - Vital conflicts: for each vital field, compare all patient docs; BP diff >20mmHg → `DataConflict(severity=high)`.
   - Drug-drug interactions: load `drug_interaction_rules.json`; check patient medication list; match → `DataConflict(severity=critical)`; publish `StaffConflictNotificationEvent`.
3. Add `PATCH /api/conflicts/{id}/resolve` (`[Authorize(Roles="Staff")]`):
   - Set `resolution_status = resolved`, `canonical_value = chosenValue`, `resolved_by = staffId`, `resolved_at = UtcNow`.
   - Write `AuditLog` entry.
4. Both services triggered by `ExtractionCompleteEvent` on RabbitMQ.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Services/DeduplicationService.cs` | Medication dedup logic |
| CREATE | `server/PropelIQ.Api/Services/ConflictDetectionService.cs` | Rule-based conflict detection |
| CREATE | `server/PropelIQ.Api/Controllers/ConflictsController.cs` | Staff resolution endpoint |
| CREATE | `server/PropelIQ.Api/Data/drug_interaction_rules.json` | DDI rules (warfarin+aspirin, etc.) |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Duplicate medication across 2 docs → single canonical stored; source aliased
- BP diff >20mmHg → `DataConflict(severity=high)` created
- warfarin + aspirin both in med list → `DataConflict(severity=critical)` + notification
- `PATCH /conflicts/{id}/resolve` → status=resolved; AuditLog written

## Implementation Checklist
- [ ] Implement `DeduplicationService` with exact-match grouping and alias tracking
- [ ] Implement `ConflictDetectionService` with threshold-based vital rules
- [ ] Load DDI interaction rules from JSON; detect known interactions
- [ ] Publish `StaffConflictNotificationEvent` for critical conflicts
- [ ] Create `PATCH /conflicts/{id}/resolve` Staff-only endpoint
- [ ] Write `AuditLog` entry on resolution
