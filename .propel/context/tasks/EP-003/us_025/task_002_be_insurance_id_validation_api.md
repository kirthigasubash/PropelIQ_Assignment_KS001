# Task - TASK_002

## Requirement Reference
- **User Story**: US_025 — Insurance ID Format Validation
- **Story Location**: `.propel/context/tasks/EP-003/us_025/us_025.md`
- **Acceptance Criteria**:
  - AC-2: `POST /insurance/validate` returns `{"valid":true,"message":"Format looks correct"}` in <500ms.
  - AC-3: Invalid → `{"valid":false,"message":"ID format does not match [Carrier Name] pattern. Expected format: XXX-XXXXXXXX"}` — raw regex NOT exposed.
  - AC-5: Soft warning; booking proceeds regardless with flag.
- **Edge Cases**:
  - No `id_pattern` on carrier → return `{"valid":true,"message":"Not validated","skipped":true}`.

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
Implement `POST /api/insurance/validate` on `InsuranceController`. Lookup the carrier's `id_pattern` regex from the `insurance_records` table, evaluate the submitted ID against it using `Regex.IsMatch`, and return a structured validation response. Never return the raw regex to the client. If `id_pattern` is null, return a `skipped: true` response.

## Dependent Tasks
- `EP-003/us_024/task_002_be_insurance_lookup_api.md` — `InsuranceRecord` already accessible via `InsuranceLookupService`.

## Impacted Components
- `server/PropelIQ.Api/Controllers/InsuranceController.cs` — add POST action
- `server/PropelIQ.Api/Services/InsuranceValidationService.cs` — new

## Implementation Plan
1. Create `InsuranceValidateRequestDto.cs`: `{ CarrierId (Guid), InsuranceId (string, max 100) }`.
2. Create `InsuranceValidateResponseDto.cs`: `{ Valid (bool), Message (string), Skipped (bool?) }`.
3. Create `InsuranceValidationService.ValidateAsync(carrierId, insuranceId)`:
   - Fetch `InsuranceRecord` by id; if no `id_pattern` → return `Skipped = true, Valid = true`.
   - `Regex.IsMatch(insuranceId, idPattern, RegexOptions.Compiled, TimeSpan.FromMilliseconds(100))`.
   - Match → `Valid = true, Message = "Format looks correct"`.
   - No match → `Valid = false, Message = $"ID format does not match {carrier.Name} pattern. Expected format: {carrier.IdFormatHint}"`.
   - `IdFormatHint` is a human-readable column, NOT the raw regex (OWASP: avoid regex leakage).
4. Add `[HttpPost("validate")]` to `InsuranceController`; require `[Authorize]`.
5. Timeout guard: wrap `Regex.IsMatch` with `RegexOptions.None` timeout; catch `RegexMatchTimeoutException` → return 422 "Validation timeout".

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/Controllers/InsuranceController.cs` | Add POST /validate action |
| CREATE | `server/PropelIQ.Api/Services/InsuranceValidationService.cs` | Regex validation logic |
| CREATE | `server/PropelIQ.Api/DTOs/InsuranceValidateRequestDto.cs` | Request model |
| CREATE | `server/PropelIQ.Api/DTOs/InsuranceValidateResponseDto.cs` | Response model |

## External References
- [.NET Regex Timeout (ReDoS prevention)](https://learn.microsoft.com/en-us/dotnet/standard/base-types/best-practices-regex)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Valid format → `{"valid":true,"message":"Format looks correct"}`
- Invalid format → `{"valid":false,"message":"... Expected format: ..."}` without raw regex
- Null `id_pattern` → `{"valid":true,"skipped":true}`
- ReDoS guard: regex with 100ms timeout; returns 422 on timeout

## Implementation Checklist
- [ ] Create `InsuranceValidateRequestDto` and `InsuranceValidateResponseDto`
- [ ] Implement `InsuranceValidationService.ValidateAsync` with Regex.IsMatch
- [ ] Use compiled regex with 100ms timeout to prevent ReDoS
- [ ] Return human-readable hint; never expose raw regex in response
- [ ] Add `POST /api/insurance/validate` endpoint with `[Authorize]`
- [ ] Handle null `id_pattern` with `skipped: true` response
