# Task - TASK_001

## Requirement Reference
- **User Story**: US_039 — Medical Code Audit Trail
- **Story Location**: `.propel/context/tasks/EP-005/us_039/us_039.md`
- **Acceptance Criteria**:
  - AC-1: AI recommendation stored → `AuditLog(action_type='code_recommended', user_id='ai_system')`.
  - AC-2: Staff approve → `AuditLog(action_type='code_approved', user_id, ip_address, verification_timestamp)` — immutable.
  - AC-3: Staff modify → two entries: `code_modified_from` (original) + `code_modified_to` (new).
  - AC-4: Reject → `AuditLog(action_type='code_rejected', reason)`.
  - AC-5: `GET /audit/logs?resource_type=medical_code&patient_id=X` → full lifecycle chronological.
- **Edge Cases**:
  - Audit write fails → retry ≤3 times; if all fail → rollback code action; fire alert.
  - Concurrent edits → ETag 409 (handled in us_036 task).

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
| **AIR Requirements** | AIR-S04 (AI invocation audit logging) |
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
Implement `CodeAuditService` that wraps every code lifecycle event in a transactional `AuditLog` write. Uses EF Core transactions: the code action and audit write either both commit or both roll back. If audit write fails after 3 retries, the application raises an alert and rolls back the code action. Add `GET /api/audit/logs` endpoint with `resource_type` + `patient_id` query parameters for compliance queries.

## Dependent Tasks
- `EP-DATA/us_010/task_001_db_medcode_audit_conflict_schema.md` — `AuditLog` entity (immutable via `REVOKE UPDATE, DELETE`).
- `EP-005/us_036/task_002_be_code_verification_api.md` — `CodeVerificationService` calls `CodeAuditService`.

## Impacted Components
- `server/PropelIQ.Api/Services/CodeAuditService.cs` — new
- `server/PropelIQ.Api/Controllers/AuditController.cs` — new or extend existing

## Implementation Plan
1. Create `CodeAuditService.WriteAsync(auditEntry)`:
   - Wraps DB write in transaction with the triggering code action.
   - Retry 3 times on `DbException`; throw and rollback if all fail + log `AuditWriteFailed` Serilog error.
   - AuditLog row: `id (UUID)`, `action_type`, `resource_id`, `resource_type='medical_code'`, `user_id`, `ip_address`, `timestamp=UtcNow`, `metadata (JSON)`, `outcome='success'`.
2. Inject `CodeAuditService` into `CodeVerificationService`; call in all three action flows.
3. For AI-generated recommendations: `user_id = 'ai_system'`; called from `Icd10RecommendationChain` producer side via API call after storage.
4. `GET /api/audit/logs` (`[Authorize(Roles="Staff,Compliance")]`):
   - Filter on `resource_type=medical_code` + `patient_id` via FK join.
   - Return `IOrderedEnumerable<AuditLogDto>` ordered by `timestamp asc`.
   - Support `?from=` and `?to=` date range filters.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Services/CodeAuditService.cs` | Transactional audit write with retry |
| MODIFY | `server/PropelIQ.Api/Controllers/AuditController.cs` | Add GET /audit/logs with filters |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Code approve → `AuditLog(code_approved)` row created; immutable (REVOKE UPDATE/DELETE verified)
- Code modify → two audit entries: `code_modified_from` and `code_modified_to`
- AI recommendation stored → `AuditLog(code_recommended, user_id='ai_system')` created
- Audit write failure simulation → code action rolled back; Serilog error logged

## Implementation Checklist
- [ ] Create `CodeAuditService.WriteAsync` with 3-retry + rollback on total failure
- [ ] Wrap code action + audit write in EF Core transaction
- [ ] Log `AuditWriteFailed` Serilog error on permanent failure
- [ ] Log `code_recommended` entry for AI-generated codes with `user_id='ai_system'`
- [ ] Add `GET /api/audit/logs` with `resource_type`, `patient_id`, date range filters
- [ ] Restrict audit query endpoint to Staff and Compliance roles
