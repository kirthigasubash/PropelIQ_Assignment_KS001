# Task - TASK_001

## Requirement Reference
- **User Story**: US_044 — Staff Walk-in Appointment Creation
- **Story Location**: `.propel/context/tasks/EP-007/us_044/us_044.md`
- **Acceptance Criteria**:
  - AC-1: Modal with: Patient Name, Phone, Email (optional), DoB, Insurance (optional), "Create patient account?" checkbox.
  - AC-2: Submit → appointment `status=booked, walk_in=true`; patient account created if checkbox checked.
  - AC-3: Existing patient match by phone/email → "Existing patient found" prompt before creation.
  - AC-4: Without account creation → appointment shows name + phone with "Click to create account" CTA.
  - AC-5: Walk-in appears in same-day queue immediately; no PDF email sent.
- **Edge Cases**:
  - Same patient already has appointment today → warn staff; require confirmation to proceed.
  - No insurance → `insurance_flagged=true`.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-walkin-form.[html\|png\|jpg]` |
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
Build `WalkInModal.tsx` — a staff-only RHF form modal that collects patient data, checks for existing patient matches before submission (debounced phone/email lookup), and conditionally flags a "create account" intent. On submit, calls `POST /api/appointments/walk-in`. On success, closes modal and optimistically adds the new appointment to TanStack Query cache so the queue updates immediately.

## Dependent Tasks
- `EP-007/us_044/task_002_be_walkin_api.md` — `POST /api/appointments/walk-in` endpoint.

## Impacted Components
- `client/src/components/staff/WalkInModal.tsx` — new
- `client/src/hooks/usePatientLookup.ts` — new debounced lookup hook

## Implementation Plan
1. `usePatientLookup(phone, email)`: debounced `GET /api/patients/search?phone=&email=` query; `enabled` only when phone ≥10 chars or email is valid.
2. `WalkInModal.tsx`:
   - RHF fields: `patientName` (required), `phone` (required), `email`, `dob`, `insuranceCarrierId`, `createAccount` (checkbox).
   - Phone/email onBlur → `usePatientLookup`; if match → show `ExistingPatientAlert` with "Use existing" / "Proceed as new" options.
   - Submit → `POST /api/appointments/walk-in`; on 200 → close modal; invalidate `['today-queue']` query.
   - Duplicate same-day booking (409 response): show warning dialog with "Confirm anyway" button.
3. Add "New Walk-in" button to `StaffDashboard.tsx` opening the modal.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/components/staff/WalkInModal.tsx` | Walk-in creation modal |
| CREATE | `client/src/hooks/usePatientLookup.ts` | Debounced patient duplicate check |
| MODIFY | `client/src/pages/staff/StaffDashboard.tsx` | Add "New Walk-in" button |

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- Submit valid walk-in → modal closes; patient in queue within 5 seconds
- Phone matches existing patient → "Existing patient found" alert shown
- Same-day duplicate → 409 warning dialog; staff confirms to proceed
- No insurance submitted → UI proceeds; `insurance_flagged` handled server-side

## Implementation Checklist
- [ ] Create `usePatientLookup` hook with onBlur trigger for phone/email fields
- [ ] Build `WalkInModal` with RHF and all required/optional fields
- [ ] Show `ExistingPatientAlert` on duplicate match
- [ ] Handle 409 same-day duplicate with confirmation dialog
- [ ] On success invalidate `['today-queue']` TanStack Query cache
- [ ] Add "New Walk-in" button to `StaffDashboard`
