# Task - TASK_001

## Requirement Reference
- **User Story**: US_025 — Insurance ID Format Validation
- **Story Location**: `.propel/context/tasks/EP-003/us_025/us_025.md`
- **Acceptance Criteria**:
  - AC-1: `onBlur` → green checkmark if valid pattern; red inline error if invalid.
  - AC-4: No carrier selected → validation skipped; tooltip "Please select a carrier first".
  - AC-5: Invalid format → soft warning banner on submit; booking proceeds and is flagged.
- **Edge Cases**:
  - `InsuranceRecord` has no `id_pattern` → validation skipped; field accepted as-is.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-insurance-validate.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| Forms | React Hook Form | v7 |
| State/Query | TanStack Query | v5 |
| Styling | Tailwind CSS | 3.4+ |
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
Add `InsuranceIdInput.tsx` to the insurance form. On `onBlur`, if a carrier is selected, call `POST /insurance/validate` and render a green checkmark or red inline error message. If no carrier is selected, show a tooltip ("Please select a carrier first") and skip the API call. On final form submit with a validation failure, show a `InsuranceSoftWarningBanner` and allow the booking to proceed (the FE passes `insurance_flagged = true` to the booking payload).

## Dependent Tasks
- `EP-003/us_024/task_001_fe_insurance_autocomplete.md` — Carrier selection state available.
- `EP-003/us_025/task_002_be_insurance_id_validation_api.md` — Validate endpoint.

## Impacted Components
- `client/src/components/insurance/InsuranceIdInput.tsx` — new
- `client/src/components/insurance/InsuranceSoftWarningBanner.tsx` — new

## Implementation Plan
1. Create `InsuranceIdInput.tsx`: RHF-controlled `<input type="text">`; `onBlur` handler calls `POST /api/insurance/validate` with `{ carrierId, insuranceId }`.
2. On success `valid: true` → render `<CheckCircleIcon class="text-green-500">`.
3. On `valid: false` → render `<p class="text-red-500 text-sm">{message}</p>`.
4. No carrier selected guard: skip fetch; render tooltip `title="Please select a carrier first"` via `<span title={...}>`.
5. Create `InsuranceSoftWarningBanner.tsx`: renders when `insuranceFlagged` form state is `true` after submit attempt; yellow banner: "Your insurance ID format may be incorrect – your booking is saved and flagged for staff review".
6. On form submit, pass `insurance_flagged` boolean in booking request payload.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/components/insurance/InsuranceIdInput.tsx` | ID field with onBlur validation |
| CREATE | `client/src/components/insurance/InsuranceSoftWarningBanner.tsx` | Soft warning on submit |

## External References
- [React Hook Form validate](https://react-hook-form.com/docs/useform/register)

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- onBlur with valid pattern → green checkmark rendered
- onBlur with invalid pattern → red inline error with carrier-specific message
- No carrier selected → tooltip shown; no API call fired
- Submit with invalid ID → banner shown; booking submission proceeds with `insurance_flagged: true`

## Implementation Checklist
- [ ] Create `InsuranceIdInput` with onBlur → POST /api/insurance/validate
- [ ] Render green checkmark or red error based on API response
- [ ] Guard no-carrier state with tooltip; skip API call
- [ ] Create `InsuranceSoftWarningBanner` for submit-time soft warning
- [ ] Pass `insurance_flagged` boolean in booking payload
