# Task - TASK_002

## Requirement Reference
- **User Story**: US_026 — Soft Insurance Verification at Booking Submission
- **Story Location**: `.propel/context/tasks/EP-003/us_026/us_026.md`
- **Acceptance Criteria**:
  - AC-1: Flagged appointments appear in staff "Needs insurance review" section.
  - AC-2: Staff sees entered carrier name, ID, validation result, and "Override: Valid" button.
  - AC-3: After override → flag disappears from review queue.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-insurance-review.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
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
Add an `InsuranceReviewQueue.tsx` section to the staff dashboard that fetches all appointments where `insurance_flagged = true`. Each row shows the carrier name, insurance ID, validation result note, and an "Override: Valid" button. Clicking override calls `PATCH /api/appointments/{id}/insurance-override`, then invalidates the query cache to remove the row.

## Dependent Tasks
- `EP-003/us_026/task_001_be_insurance_flag_service.md` — PATCH /insurance-override endpoint.

## Impacted Components
- `client/src/pages/staff/StaffDashboard.tsx` — add `<InsuranceReviewQueue />`
- `client/src/components/staff/InsuranceReviewQueue.tsx` — new
- `client/src/components/staff/InsuranceReviewRow.tsx` — new

## Implementation Plan
1. Add `GET /api/appointments?insurance_flagged=true` query in `useInsuranceFlaggedAppointments.ts` hook.
2. Create `InsuranceReviewQueue.tsx`: renders a collapsible `<section>` labeled "Needs Insurance Review"; shows count badge.
3. Create `InsuranceReviewRow.tsx`:
   - Columns: Patient name, carrier entered, insurance ID, note (e.g., "Format mismatch"), action button.
   - "Override: Valid" button calls `PATCH /api/appointments/{id}/insurance-override`; on success calls `queryClient.invalidateQueries(['insurance-flagged'])`.
   - Loading/disabled state during mutation.
4. Empty state: "No pending insurance reviews" with a checkmark icon.
5. Mount `<InsuranceReviewQueue />` as a section on `StaffDashboard.tsx`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/components/staff/InsuranceReviewQueue.tsx` | Flagged appointments section |
| CREATE | `client/src/components/staff/InsuranceReviewRow.tsx` | Single row with override button |
| MODIFY | `client/src/pages/staff/StaffDashboard.tsx` | Mount InsuranceReviewQueue section |

## External References
- [TanStack Query invalidateQueries](https://tanstack.com/query/v5/docs/framework/react/guides/query-invalidation)

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- Flagged appointment appears in review queue
- Override button calls PATCH; row disappears after success (cache invalidated)
- Empty state renders correctly when no flagged appointments exist
- Staff-only route guard prevents patient access

## Implementation Checklist
- [ ] Create `useInsuranceFlaggedAppointments` TanStack Query hook
- [ ] Create `InsuranceReviewRow` with carrier, ID, note, and override button
- [ ] Create `InsuranceReviewQueue` with count badge and empty state
- [ ] Invalidate query cache after successful override
- [ ] Mount section in `StaffDashboard.tsx` with staff-only route guard
