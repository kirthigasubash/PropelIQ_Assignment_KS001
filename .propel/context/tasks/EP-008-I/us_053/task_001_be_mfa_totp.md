# Task - TASK_001

## Requirement Reference
- **User Story**: US_053 — MFA Enforcement for Admin Actions
- **Story Location**: `.propel/context/tasks/EP-008-I/us_053/us_053.md`
- **Acceptance Criteria**:
  - AC-1: Privileged admin action → prompted for 6-digit TOTP before execution.
  - AC-2: Correct TOTP → action proceeds; `AuditLog(action_type='mfa_verified')` created.
  - AC-3: 3 incorrect TOTP → admin session invalidated; 5-min lockout; security alert.
  - AC-4: First MFA setup → QR code scan + verification code before activation.
  - AC-5: Lost MFA device → single-use recovery code restores access; must reconfigure immediately.
- **Edge Cases**:
  - Clock drift → ±30-second TOTP window.
  - Local dev bypass → feature flag (not available in staging/production).

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-mfa-setup.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| MFA | Otp.NET (Google Authenticator compatible TOTP) | latest |
| Auth | ASP.NET Core Authorization | 8 |
| Database | PostgreSQL | 15+ |
| Frontend | React | 18.2+ |
| QR Code | qrcode.react | latest |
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
Implement TOTP MFA using `Otp.NET`. Setup flow: generate secret → QR URI → FE renders QR code → verify initial code → store AES-256 encrypted secret. Per-privileged-action: inject `[RequireMfa]` attribute that checks `mfa_verified` claim in current request context; prompts FE for TOTP code if absent. Wrong-code lockout via Redis. Recovery codes: 8 codes generated, hashed, stored. `MfaSetupPage.tsx` FE for QR code display and verification.

## Dependent Tasks
- `EP-008-I/us_048/task_001_be_oidc_jwt_auth.md` — JWT session must exist; MFA context added as claim.
- `EP-008-I/us_049/task_001_be_rbac_policies.md` — Admin role required.

## Impacted Components
- `server/PropelIQ.Api/Auth/MfaService.cs` — new
- `server/PropelIQ.Api/Auth/Attributes/RequireMfaAttribute.cs` — new action filter
- `client/src/pages/admin/MfaSetupPage.tsx` — new

## Implementation Plan
1. `MfaService.GenerateSetupAsync(adminId)`:
   - `OtpNet.Base32Encoding.ToString(secret)` → TOTP URI → return to FE for QR.
   - Store encrypted secret (AES-256) in `Staff.totp_secret_encrypted`.
2. `POST /api/auth/mfa/setup/verify`: verify provided 6-digit code; if correct → mark `mfa_enabled=true`; generate 8 single-use recovery codes (SHA-256 hashed in DB).
3. `POST /api/auth/mfa/verify`: increment `mfa_failures:{adminId}` in Redis; if ≥3 → revoke session + 5-min lockout + alert. On success → set `mfa_verified:session:{jti}` Redis key TTL 15 min; return MFA token.
4. `[RequireMfa]` action filter: check Redis `mfa_verified:session:{jti}`; if absent → return `{ requiresMfa: true }` HTTP 202; FE shows TOTP modal.
5. Recovery: `POST /api/auth/mfa/recover` → validate recovery code hash; invalidate used code; issue temporary MFA token; require setup reconfiguration.
6. `MfaSetupPage.tsx`: `GET /api/auth/mfa/setup` → QR URI; render `<QRCode value={totpUri} />`; submit verification input.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Auth/MfaService.cs` | TOTP generation, verify, recovery |
| CREATE | `server/PropelIQ.Api/Auth/Attributes/RequireMfaAttribute.cs` | Per-action MFA guard |
| CREATE | `client/src/pages/admin/MfaSetupPage.tsx` | QR code setup page |

## Build Commands
```bash
dotnet add package Otp.NET
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Setup: QR code displayed; verify code → `mfa_enabled=true` in DB
- Privileged action without MFA context → 202 `requiresMfa: true`
- Correct TOTP → action proceeds; AuditLog created
- 3 incorrect codes → session revoked; lockout applied; alert sent
- Recovery code → single-use access; second use fails

## Implementation Checklist
- [ ] Implement `MfaService.GenerateSetupAsync` with TOTP secret + QR URI
- [ ] Store encrypted TOTP secret; generate 8 hashed recovery codes
- [ ] Verify TOTP code in ±30s window (`Otp.NET`)
- [ ] Enforce 3-attempt lockout via Redis; send security alert
- [ ] Create `[RequireMfa]` action filter checking Redis MFA token
- [ ] Implement single-use recovery code path
- [ ] Build `MfaSetupPage` FE with QR display and code verification input
