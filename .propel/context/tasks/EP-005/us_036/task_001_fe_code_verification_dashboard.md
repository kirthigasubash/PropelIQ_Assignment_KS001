# Task - TASK_001

## Requirement Reference
- **User Story**: US_036 — Staff Code Verification Dashboard
- **Story Location**: `.propel/context/tasks/EP-005/us_036/us_036.md`
- **Acceptance Criteria**:
  - AC-1: Patient list sorted by appointment date (soonest first) with code count badge.
  - AC-2: ICD-10 and CPT shown side-by-side with code, description, AI confidence badge, source citation link.
  - AC-3: "Approve" → `staff_verified=true`; code leaves pending queue.
  - AC-4: "Edit" → inline edit pre-filled with AI recommendation; saveable.
  - AC-5: "Reject" → soft-delete with audit log "code_rejected".
- **Edge Cases**:
  - Stale recommendation (model re-run) → "This recommendation has been superseded" banner; shows latest.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-code-verify.[html\|png\|jpg]` |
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
Build `CodeVerificationDashboard.tsx` — a staff-only page showing patients with pending code verifications. Each patient row expands to show ICD-10 and CPT codes side-by-side in a `CodeVerificationPanel`. Each code row has Approve / Edit / Reject actions. Edit opens inline RHF field. Optimistic updates via TanStack Query mutation.

## Dependent Tasks
- `EP-005/us_036/task_002_be_code_verification_api.md` — Verification endpoints.

## Impacted Components
- `client/src/pages/staff/CodeVerificationDashboard.tsx` — new
- `client/src/components/codes/CodeVerificationPanel.tsx` — new
- `client/src/components/codes/CodeRow.tsx` — new

## Implementation Plan
1. `usePendingCodes()` hook: `GET /api/codes/pending` sorted by `appointment_date asc`.
2. `CodeVerificationDashboard.tsx`: renders patient rows with code count badge; accordion expand.
3. `CodeVerificationPanel.tsx`:
   - Side-by-side table: ICD-10 column | CPT column.
   - Confidence badge colours: green (≥0.90) / amber (0.85–0.90, "Review Suggested") / red (<0.85).
   - Source citation icon (opens tooltip or navigates to document viewer per us_037).
4. `CodeRow.tsx`:
   - "Approve" → `PATCH /codes/{id}/approve`; remove from list on success.
   - "Edit" → toggle inline RHF `<input>` pre-filled with AI code; "Save" → `PATCH /codes/{id}/update`.
   - "Reject" → confirm dialog → `DELETE /codes/{id}`; remove from list.
5. Stale recommendation: if `is_superseded=true` → show banner; display latest code instead.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/pages/staff/CodeVerificationDashboard.tsx` | Main verification dashboard |
| CREATE | `client/src/components/codes/CodeVerificationPanel.tsx` | Per-patient ICD-10/CPT panel |
| CREATE | `client/src/components/codes/CodeRow.tsx` | Code row with action buttons |

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- Dashboard lists patients with pending codes sorted by appointment date
- Approve → code removed from pending list
- Edit → inline field editable; Save persists new code
- Reject → confirmation dialog; code soft-deleted
- Stale recommendation → "superseded" banner displayed

## Implementation Checklist
- [ ] Create `usePendingCodes` hook with appointment-date sort
- [ ] Build `CodeVerificationDashboard` with accordion patient rows and count badge
- [ ] Build `CodeVerificationPanel` with ICD-10/CPT side-by-side layout
- [ ] Build `CodeRow` with Approve/Edit/Reject actions
- [ ] Implement inline edit with React Hook Form
- [ ] Handle stale recommendation with superseded banner
