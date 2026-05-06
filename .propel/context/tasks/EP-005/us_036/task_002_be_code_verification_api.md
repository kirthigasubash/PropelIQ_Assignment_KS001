# Task - TASK_002

## Requirement Reference
- **User Story**: US_036 — Staff Code Verification Dashboard
- **Story Location**: `.propel/context/tasks/EP-005/us_036/us_036.md`
- **Acceptance Criteria**:
  - AC-3: `PATCH /codes/{id}/approve` → `staff_verified=true`, `verified_by_id`, `verification_timestamp`.
  - AC-4: `PATCH /codes/{id}/update` → inline edit; original recommendation soft-replaced.
  - AC-5: `DELETE /codes/{id}` → soft-delete; `AuditLog` "code_rejected".
- **Edge Cases**:
  - Two staff members act simultaneously → ETag optimistic concurrency; second gets 409.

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
Implement `CodesController` with three action endpoints: PATCH approve, PATCH update, DELETE reject. Each action requires `[Authorize(Roles="Staff")]`. ETag concurrency check prevents silent overwrites. All actions write `AuditLog` entries via `CodeAuditService`. `GET /api/codes/pending` returns pending codes grouped by patient.

## Dependent Tasks
- `EP-005/us_034/task_001_ai_icd10_recommendation_engine.md` — `MedicalCode` entity populated.
- `EP-005/us_039/task_001_be_medical_code_audit_trail.md` — `CodeAuditService` shared.

## Impacted Components
- `server/PropelIQ.Api/Controllers/CodesController.cs` — new
- `server/PropelIQ.Api/Services/CodeVerificationService.cs` — new

## Implementation Plan
1. `GET /api/codes/pending`: return `MedicalCode` rows where `staff_verified=false` and `is_deleted=false`, grouped by `patient_id`, ordered by `Appointment.SlotTime ASC`.
2. `PATCH /api/codes/{id}/approve` (`[Authorize(Roles="Staff")]`):
   - ETag check via `[Concurrency]` attribute (`RowVersion`); on mismatch → 409.
   - Set `staff_verified=true`, `verified_by_id=currentUser.Id`, `verification_timestamp=UtcNow`.
   - Write `AuditLog(action_type="code_approved")`.
3. `PATCH /api/codes/{id}/update`:
   - Soft-replace original: set `is_superseded=true`; insert new `MedicalCode` row with modified value.
   - Write two `AuditLog` entries: `code_modified_from` and `code_modified_to`.
4. `DELETE /api/codes/{id}`:
   - Set `is_deleted=true`, `staff_verified=false`.
   - Write `AuditLog(action_type="code_rejected", reason=requestDto.Reason)`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Controllers/CodesController.cs` | Approve/Update/Reject endpoints |
| CREATE | `server/PropelIQ.Api/Services/CodeVerificationService.cs` | Business logic for verification actions |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- PATCH /approve → `staff_verified=true`; `AuditLog` entry created
- PATCH /update → original set `is_superseded=true`; new code inserted
- DELETE → `is_deleted=true`; `AuditLog(code_rejected)` created
- Concurrent approve attempts → second gets 409 via ETag

## Implementation Checklist
- [ ] Create `CodesController` with Staff-only authorization
- [ ] Implement `GET /pending` grouped by patient ordered by appointment date
- [ ] Implement approve with ETag concurrency guard
- [ ] Implement update with soft-replace and dual audit log entries
- [ ] Implement reject with soft-delete and audit log
- [ ] Register `CodeVerificationService` in DI container
