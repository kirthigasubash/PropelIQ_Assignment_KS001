# Task - TASK_001

## Requirement Reference
- **User Story**: US_048 — OIDC Authentication & JWT Session Management
- **Story Location**: `.propel/context/tasks/EP-008-I/us_048/us_048.md`
- **Acceptance Criteria**:
  - AC-1: Azure AD OIDC login → signed JWT (15-min expiry) + refresh token in `HttpOnly` cookie.
  - AC-2: JWT validated by ASP.NET Core middleware; expired/tampered → 401.
  - AC-3: <2 min remaining → FE silently refreshes JWT.
  - AC-4: 15 min idle → session invalidated; `sessions` table marked expired.
  - AC-5: Logout → cookie cleared; session removed from DB + Redis revocation list.
- **Edge Cases**:
  - Azure AD unavailable → show "Login service temporarily unavailable".
  - Stolen JWT after logout → Redis revocation list checked per request.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-login.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| Auth | Azure AD OIDC | MSAL.NET / Microsoft.Identity.Web |
| Auth | JWT | 15-min expiry |
| Cache | Redis | 7.0+ |
| Database | PostgreSQL | 15+ |
| Frontend | React | 18.2+ |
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
Configure Azure AD OIDC in `Program.cs` using `Microsoft.Identity.Web`. Issue a short-lived JWT on successful login; store long-lived refresh token in `HttpOnly, Secure, SameSite=Strict` cookie. Implement `POST /api/auth/refresh` and `POST /api/auth/logout`. Maintain Redis token revocation list. FE uses `useTokenRefresh` hook for silent renewal.

## Dependent Tasks
- `EP-DATA/us_007/task_001_db_patient_staff_schema.md` — `Session` entity.

## Impacted Components
- `server/PropelIQ.Api/Auth/AuthController.cs` — new
- `server/PropelIQ.Api/Auth/TokenRevocationMiddleware.cs` — new
- `client/src/hooks/useTokenRefresh.ts` — new

## Implementation Plan
1. Configure `builder.Services.AddMicrosoftIdentityWebApiAuthentication(builder.Configuration)` with Azure AD tenant/client settings.
2. Custom JWT generation: claims `{sub, email, role, jti (UUID)}`; `expires = UtcNow + 15min`.
3. Refresh token: generate opaque 256-bit random token; store hashed SHA-256 in `sessions.refresh_token_hash`; set `HttpOnly, Secure, SameSite=Strict` cookie; 30-day expiry.
4. `TokenRevocationMiddleware`: on each request, check Redis `revoked:{jti}`; if found → 401.
5. `POST /api/auth/refresh`: validate refresh token cookie hash; issue new JWT + rotate refresh token (token rotation).
6. `POST /api/auth/logout`: set `revoked:{jti}` in Redis (TTL = remaining JWT lifetime); clear cookie; delete `Session` row.
7. FE `useTokenRefresh.ts`: on app mount and every 10 min, check `exp - now < 120s`; if true → call `/api/auth/refresh`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Auth/AuthController.cs` | Login callback, refresh, logout |
| CREATE | `server/PropelIQ.Api/Auth/TokenRevocationMiddleware.cs` | Per-request jti revocation check |
| CREATE | `client/src/hooks/useTokenRefresh.ts` | Silent token renewal hook |

## External References
- [Microsoft.Identity.Web Docs](https://learn.microsoft.com/en-us/azure/active-directory/develop/microsoft-identity-web)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Login flow → JWT returned; refresh token in HttpOnly cookie
- Expired JWT → 401 from middleware
- POST /refresh → new JWT issued; old refresh token invalidated (rotation)
- POST /logout → Redis jti revoked; subsequent JWT use → 401
- FE: 13-min mark → silent refresh fires; no user interruption

## Implementation Checklist
- [ ] Configure Azure AD OIDC via Microsoft.Identity.Web
- [ ] Issue 15-min JWT with `jti` claim
- [ ] Store refresh token hashed in `Session` table; set HttpOnly Secure cookie
- [ ] Create `TokenRevocationMiddleware` checking Redis `revoked:{jti}`
- [ ] Implement `POST /auth/refresh` with token rotation
- [ ] Implement `POST /auth/logout` with revocation + cookie clear
- [ ] Create `useTokenRefresh` FE hook for silent renewal
