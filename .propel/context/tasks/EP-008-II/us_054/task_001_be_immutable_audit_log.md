# Task - TASK_001

## Requirement Reference
- **User Story**: US_054 — Immutable Audit Logging System
- **Story Location**: `.propel/context/tasks/EP-008-II/us_054/us_054.md`
- **Acceptance Criteria**:
  - AC-1: Every CUD on patient/appointment/document/code → `AuditLog` row in same transaction.
  - AC-2: `immutable_hash = SHA-256(user_id || action_type || resource_id || action_timestamp)`.
  - AC-3: `REVOKE UPDATE, DELETE ON audit_logs` for app DB role (enforced at DB level).
  - AC-4: Login attempts (success/failure) → `AuditLog(action_type='login_attempt')`.
  - AC-5: Audit write failure → rollback originating action; alert fires.
- **Edge Cases**:
  - Bulk batch → array-insert in single transaction; individual hashes per row.
  - Internal service call → `ip_address = "internal"`.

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
Implement `AuditInterceptor` (EF Core `SaveChangesInterceptor`) that intercepts every CUD operation and inserts a corresponding `AuditLog` row in the same transaction with a SHA-256 `immutable_hash`. The `DbContext` transaction ensures atomicity: audit fails → originating action rolls back. `REVOKE UPDATE, DELETE ON audit_logs` is enforced via the existing migration (EP-DATA/us_010). Login audit entries created in `AuthController`.

## Dependent Tasks
- `EP-DATA/us_010/task_001_db_medcode_audit_conflict_schema.md` — `AuditLog` entity with REVOKE migration.

## Impacted Components
- `server/PropelIQ.Api/Infrastructure/AuditInterceptor.cs` — new EF Core interceptor
- `server/PropelIQ.Api/Services/AuditService.cs` — SHA-256 hash + insert

## Implementation Plan
1. Create `AuditInterceptor : SaveChangesInterceptor`:
   - Override `SavingChangesAsync`; iterate `ChangeTracker.Entries()` for audited entity types.
   - For each Modified/Added/Deleted entry: create `AuditLog` entity; add to context.
   - `immutable_hash = SHA256($"{userId}|{actionType}|{resourceId}|{timestamp:O}")`.
   - Entities without user context (service calls) → `user_id = "internal"`, `ip_address = "internal"`.
2. Register interceptor in `AddDbContext` via `AddInterceptors(new AuditInterceptor(...))`.
3. Login audit: `AuthController.Login()` → explicit `AuditService.LogLoginAttempt(outcome, ip)`.
4. Batch insert optimisation: `context.AuditLogs.AddRange(batchEntries)` in `SavingChangesAsync` for bulk operations.
5. Failure path: `SaveChangesAsync` calls both the entity save and audit insert atomically; if audit insert fails (e.g., DB exception) → `ExecuteStrategy.Execute` rolls back entire transaction; Application Insights `TrackException`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Infrastructure/AuditInterceptor.cs` | EF Core CUD audit interceptor |
| CREATE | `server/PropelIQ.Api/Services/AuditService.cs` | Hash computation + login audit |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Create patient → `AuditLog(action_type='patient_created')` row in same transaction
- `UPDATE audit_logs` attempt by app role → PostgreSQL permission denied
- Audit INSERT failure simulation → originating action rolled back
- Login success/failure → `AuditLog(action_type='login_attempt', outcome=success/failure)`

## Implementation Checklist
- [ ] Create `AuditInterceptor` via EF Core `SaveChangesInterceptor`
- [ ] Compute SHA-256 immutable hash per audit row
- [ ] Batch-insert audit rows for bulk operations in single transaction
- [ ] Log service-to-service actions with `user_id="internal"`
- [ ] Add login audit in `AuthController` for both success and failure
- [ ] Ensure full transaction rollback if audit write fails
