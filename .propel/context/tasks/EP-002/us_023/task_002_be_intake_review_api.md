# Task - TASK_002

## Requirement Reference
- **User Story**: US_023 — Intake Data Review & Confirmation
- **Story Location**: `.propel/context/tasks/EP-002/us_023/us_023.md`
- **Acceptance Criteria**:
  - AC-3: `PATCH /api/intake/sessions/{id}/confirm` persists with `extraction_status = confirmed`.
  - AC-4: 15-min idle → session expires; no partial data persisted as confirmed.
  - AC-5: Manual correction sets `extraction_confidence = 0.95` for edited fields.
- **Edge Cases**:
  - Draft save: `PATCH /api/intake/sessions/{id}/draft` saves with `status = draft`.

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
| Cache | Redis (Upstash) | 7.0+ |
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
Implement two PATCH endpoints on `IntakeController`: (1) `/confirm` — reads session from Redis, persists final `ExtractedData` row with `extraction_status = confirmed`, deletes session from Redis, returns 200. (2) `/draft` — updates session state to `status = draft` in Redis (TTL extended to 24 hours for logged-in users). Manually corrected fields use `extraction_confidence = 0.95` per audit policy.

## Dependent Tasks
- `EP-002/us_019/task_002_be_intake_session_api.md` — Session management in Redis.
- `EP-DATA/us_009/task_001_db_clinical_document_schema.md` — `ExtractedData` entity.

## Impacted Components
- `server/PropelIQ.Api/Controllers/IntakeController.cs`
- `server/PropelIQ.Api/Services/IntakeSessionService.cs` — extend with confirm/draft

## Implementation Plan
1. Create `IntakeConfirmRequestDto.cs`: `SessionId (Guid)`, `ManuallyEditedFields (List<string>?)`.
2. Add `PATCH /api/intake/sessions/{id}/confirm` to `IntakeController`: loads session from Redis; maps session extracted data to `ExtractedData` entity; for fields in `ManuallyEditedFields`, sets `extraction_confidence = 0.95`; saves to DB; deletes Redis key; returns 200 with `extractedDataId`.
3. Add `PATCH /api/intake/sessions/{id}/draft` to `IntakeController`: updates session `status = draft`; extends Redis TTL to 24 hours; returns 204.
4. Add session expiry guard: if session key not found → return 410 Gone ("Session expired"); FE redirects to intake start.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/Controllers/IntakeController.cs` | Add PATCH /confirm and PATCH /draft |
| MODIFY | `server/PropelIQ.Api/Services/IntakeSessionService.cs` | Add ConfirmAsync and SaveDraftAsync |
| CREATE | `server/PropelIQ.Api/DTOs/IntakeConfirmRequestDto.cs` | Confirm request with edited fields list |

## External References
- [ASP.NET Core PATCH Methods](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-8.0)
- [Redis Key TTL Extension](https://redis.io/commands/expire/)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] `PATCH /confirm` → `extracted_data` row created with `extraction_status = confirmed`
- [ ] Edited fields have `extraction_confidence = 0.95`
- [ ] Redis session key deleted after confirm
- [ ] `PATCH /draft` → session TTL extended to 24h; status = draft
- [ ] Request on expired session returns 410 Gone

## Implementation Checklist
- [ ] Create `IntakeConfirmRequestDto` with optional edited fields list
- [ ] Implement `ConfirmAsync` in `IntakeSessionService`
- [ ] Implement `SaveDraftAsync` with 24-hour TTL extension
- [ ] Add PATCH `/confirm` and `/draft` endpoints
- [ ] Guard against expired sessions with 410 response
