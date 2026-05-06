# Task - TASK_001

## Requirement Reference
- **User Story**: US_052 — Rate Limiting & Brute-Force Protection
- **Story Location**: `.propel/context/tasks/EP-008-I/us_052/us_052.md`
- **Acceptance Criteria**:
  - AC-1: >5 login attempts/minute from same client → 429 with `Retry-After: 60`.
  - AC-2: Authenticated user >100 req/min → 429; per-user, not global.
  - AC-3: ≥10 401 failures in 5 min from same IP → 15-min IP block + security alert.
  - AC-4: Redis unavailable → graceful degradation to in-memory rate limit.
  - AC-5: `POST /admin/unblock-ip/{ip}` (admin only) → removes block; audit-logged.
- **Edge Cases**:
  - Fast-clicking FE → debounced at FE; BE still enforces as last line.
  - IP rotation attack → account-level limiting as additional layer.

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
| Rate Limiting | ASP.NET Core `RateLimiter` | 8 |
| Cache | Redis | 7.0+ |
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
Configure ASP.NET Core `RateLimiter` with two policies: `LoginPolicy` (5 req/min per IP, sliding window) and `ApiPolicy` (100 req/min per user ID, fixed window). Implement `IpBruteForceMiddleware` that counts 401 failures per IP in Redis; on ≥10 in 5 min → set `blocked:ip:{ip}` Redis key (TTL 15 min) + send security alert. Fallback to `MemoryCache` when Redis is unavailable.

## Dependent Tasks
- `EP-008-I/us_048/task_001_be_oidc_jwt_auth.md` — Login endpoint must exist to apply login rate limiting.

## Impacted Components
- `server/PropelIQ.Api/Middleware/IpBruteForceMiddleware.cs` — new
- `server/PropelIQ.Api/Auth/RateLimitPolicies.cs` — new
- `server/PropelIQ.Api/Controllers/AdminController.cs` — add unblock-ip endpoint

## Implementation Plan
1. `RateLimitPolicies.cs`:
   - `LoginPolicy`: `SlidingWindowRateLimiter` (5 permits/60s per remote IP).
   - `ApiPolicy`: `FixedWindowRateLimiter` (100 permits/60s per `user_id` claim; falls back to IP for unauthenticated).
2. Register both policies in `Program.cs`; apply `LoginPolicy` to `AuthController.Login`; apply `ApiPolicy` globally via middleware.
3. `IpBruteForceMiddleware`:
   - On 401 response: `INCR ip_failures:{ip}` in Redis; set TTL 300s on first increment.
   - If count ≥10 → set `blocked:ip:{ip}` TTL 900s; send email to `SECURITY_ALERT_EMAIL` via SendGrid.
   - On each request: check `blocked:ip:{ip}`; if exists → 429 "IP temporarily blocked".
4. Redis fallback: wrap Redis calls in try/catch; on failure → use `IMemoryCache` counters with reduced precision (no TTL precision).
5. `POST /admin/unblock-ip/{ip}` (`[Authorize(Policy="AdminOnly")]`): `DEL blocked:ip:{ip}` + `DEL ip_failures:{ip}`; log `AuditLog(action_type='ip_unblocked')`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Middleware/IpBruteForceMiddleware.cs` | 401-failure counter + IP block |
| CREATE | `server/PropelIQ.Api/Auth/RateLimitPolicies.cs` | Rate limiter policy definitions |
| MODIFY | `server/PropelIQ.Api/Controllers/AdminController.cs` | Add POST /admin/unblock-ip |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- 6 login attempts in 60s → 429 with `Retry-After: 60`
- User >100 req/min → 429 (other users unaffected)
- 10 × 401 in 5 min from same IP → IP blocked 15 min; alert email sent
- Redis down → in-memory fallback; API stays available with reduced precision

## Implementation Checklist
- [ ] Create `LoginPolicy` (5/min sliding window per IP) and `ApiPolicy` (100/min per user ID)
- [ ] Register and apply policies in `Program.cs` and `AuthController`
- [ ] Implement `IpBruteForceMiddleware` with Redis 401-failure counter
- [ ] Block IP (TTL 15 min) on ≥10 failures; send security alert
- [ ] Add Redis fallback to `MemoryCache` on connection failure
- [ ] Add `POST /admin/unblock-ip` Admin-only endpoint with AuditLog
