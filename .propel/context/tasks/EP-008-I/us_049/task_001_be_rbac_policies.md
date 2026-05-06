# Task - TASK_001

## Requirement Reference
- **User Story**: US_049 — Role-Based Access Control (RBAC)
- **Story Location**: `.propel/context/tasks/EP-008-I/us_049/us_049.md`
- **Acceptance Criteria**:
  - AC-1: Patient token → 403 on other patients' records.
  - AC-2: Staff token → patient reads allowed; admin actions → 403.
  - AC-3: Admin token → all operations with extra audit logging.
  - AC-4: No token → 401 with `{"error":"Unauthorized"}`.
  - AC-5: Role change → existing JWTs revoked via Redis; new permissions on next login.
- **Edge Cases**:
  - Forged `role` in JWT → re-read from DB for sensitive operations.
  - Misconfigured policy → startup validation check; app fails to start.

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
| Auth | ASP.NET Core Authorization Policies | 8 |
| Cache | Redis | 7.0+ |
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
Define ASP.NET Core authorization policies for `Patient`, `Staff`, and `Admin` roles. Add a `ResourceOwnershipHandler` that enforces `patient_id` ownership for patient-scope endpoints. Add a startup validation step for policy completeness. For sensitive Admin operations, re-read role from DB (not JWT claim).

## Dependent Tasks
- `EP-008-I/us_048/task_001_be_oidc_jwt_auth.md` — JWT must include `role` claim.

## Impacted Components
- `server/PropelIQ.Api/Auth/Policies/RbacPolicies.cs` — new
- `server/PropelIQ.Api/Auth/Handlers/ResourceOwnershipHandler.cs` — new
- `server/PropelIQ.Api/Startup/PolicyStartupValidator.cs` — new

## Implementation Plan
1. Define ASP.NET Core authorization policies:
   - `"PatientOnly"`: `RequireClaim("role", "patient")`.
   - `"StaffOrAbove"`: `RequireAssertion(ctx => role is "staff" or "admin")`.
   - `"AdminOnly"`: `RequireClaim("role", "admin")` + re-read role from DB.
2. Create `ResourceOwnershipHandler`: for patient-scoped requests, compare `{id}` route param with `HttpContext.User.FindFirst("sub")`; fail if mismatch → 403.
3. Apply `[Authorize(Policy="PatientOnly")]` to patient self-service endpoints; `[Authorize(Policy="StaffOrAbove")]` to staff endpoints; `[Authorize(Policy="AdminOnly")]` with DB role re-read to admin actions.
4. `PolicyStartupValidator`: validate all policies are registered in `IAuthorizationOptions`; throw on missing policy at startup.
5. Role change: call `TokenRevocationService.RevokeAllForUser(userId)` → set `revoked:user:{userId}` Redis key; middleware checks this key.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Auth/Policies/RbacPolicies.cs` | Policy definitions |
| CREATE | `server/PropelIQ.Api/Auth/Handlers/ResourceOwnershipHandler.cs` | Patient ownership enforcement |
| CREATE | `server/PropelIQ.Api/Startup/PolicyStartupValidator.cs` | Startup policy completeness check |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Patient token on `GET /patients/{otherId}` → 403
- Staff token on patient read → 200
- No token on protected endpoint → 401 with correct JSON body
- Role change → subsequent requests with old JWT → 401 (revoked)
- Startup with missing policy → app refuses to start

## Implementation Checklist
- [ ] Define Patient / StaffOrAbove / AdminOnly ASP.NET Core policies
- [ ] Create `ResourceOwnershipHandler` for patient self-scope enforcement
- [ ] Apply policies via `[Authorize(Policy=...)]` on all controllers
- [ ] Add DB role re-read for Admin-sensitive operations
- [ ] Create `PolicyStartupValidator` that throws on missing policies
- [ ] Implement `RevokeAllForUser` for role-change token invalidation
