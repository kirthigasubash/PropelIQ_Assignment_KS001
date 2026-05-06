# Task - TASK_001

## Requirement Reference
- **User Story**: US_023 — Intake Data Review & Confirmation
- **Story Location**: `.propel/context/tasks/EP-002/us_023/us_023.md`
- **Acceptance Criteria**:
  - AC-1: Review page shows all extracted fields with "Edit" link per section.
  - AC-2: Inline edit updates section; other sections preserved.
  - AC-3: "Confirm & Submit" persists with `extraction_status = confirmed`; redirect to confirmation page.
  - AC-4: 15-minute idle timeout → session expired; redirect to intake start; no partial data stored.
  - AC-5: Mobile single-column collapsible card layout.
- **Edge Cases**:
  - Navigate away without confirming: data stored as `draft`; reminder banner on next login.
  - Manual correction overrides confidence to 0.95 for edited field.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | TODO: Upload to `.propel/context/wireframes/Hi-Fi/wireframe-SCR-intake-review.[html\|png\|jpg]` or provide external URL |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| Frontend Styling | Tailwind CSS | 3.4+ |
| State Management | TanStack Query | 5.x |
| Backend | .NET / ASP.NET Core (API consumed) | 8 (LTS) |
| AI/ML | N/A | N/A |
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
Build the `IntakeReviewPage` React component that renders extracted intake data in collapsible sections with inline edit capability. Implements a 15-minute idle timer that clears session and redirects on expiry. Calls `PATCH /api/intake/sessions/{id}/confirm` on "Confirm & Submit". Saves draft status on navigation-away via `beforeunload` event.

## Dependent Tasks
- `EP-002/us_020/task_001_fe_intake_chat_ui.md` OR `EP-002/us_022/task_001_fe_manual_intake_form.md` — Either path must produce extracted data for review.
- `EP-002/us_023/task_002_be_intake_review_api.md` — PATCH confirm endpoint.

## Impacted Components
- `app/src/pages/IntakeReviewPage.tsx`
- `app/src/components/IntakeSection/IntakeSection.tsx`
- `app/src/hooks/useIdleTimer.ts`
- `app/src/services/intakeService.ts` — `confirmIntake()`, `saveDraft()`

## Implementation Plan
1. Create `useIdleTimer.ts` hook: tracks last user interaction; fires `onIdle` callback after 15 minutes of inactivity using `setTimeout`; resets on user events (`mousemove`, `keydown`, `touchstart`).
2. Create `IntakeSection.tsx`: collapsible card (Tailwind `details/summary`); "Edit" button reveals inline editable version of the section; "Update" saves changes; one section editable at a time.
3. Create `IntakeReviewPage.tsx`: renders `IntakeSection` for each field group; "Confirm & Submit" button calls `confirmIntake(sessionId)`; on 200 → navigate to `/intake/confirmed`; uses `useIdleTimer` with 15-min callback → clear session + navigate to `/intake`; adds `beforeunload` listener that calls `saveDraft(sessionId)`.
4. Extend `intakeService.ts`: `confirmIntake(sessionId): Promise<void>` calling `PATCH /api/intake/sessions/{id}/confirm`; `saveDraft(sessionId)`: calling `PATCH /api/intake/sessions/{id}/draft`.
5. On mobile (screen width <768px), sections stack as single-column collapsible cards (Tailwind `sm:flex-col` grid).

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `app/src/pages/IntakeReviewPage.tsx` | Intake review page with idle timeout |
| CREATE | `app/src/components/IntakeSection/IntakeSection.tsx` | Collapsible section with inline edit |
| CREATE | `app/src/hooks/useIdleTimer.ts` | 15-minute idle detection hook |
| MODIFY | `app/src/services/intakeService.ts` | Add confirmIntake() and saveDraft() |
| MODIFY | `app/src/App.tsx` | Add `/intake/review` route |

## External References
- [HTML details/summary for Accordion](https://developer.mozilla.org/en-US/docs/Web/HTML/Element/details)
- [beforeunload Event](https://developer.mozilla.org/en-US/docs/Web/API/Window/beforeunload_event)
- [React useEffect cleanup for event listeners](https://react.dev/learn/synchronizing-with-effects)

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- [ ] Review page renders all intake sections with Edit links
- [ ] Click Edit on one section → inline edit form; Update saves; other sections unchanged
- [ ] "Confirm & Submit" → redirected to confirmation page
- [ ] Idle 15 minutes → session cleared + redirected to intake start
- [ ] Navigate away → `beforeunload` saves draft; reminder banner on next visit
- [ ] Mobile (375px) → single-column collapsible cards; no overflow

## Implementation Checklist
- [ ] Create `useIdleTimer.ts` with 15-minute inactivity callback
- [ ] Create `IntakeSection.tsx` collapsible card with inline edit
- [ ] Create `IntakeReviewPage.tsx` with all sections + confirm + idle timer
- [ ] Add `beforeunload` draft save
- [ ] Add `confirmIntake()` and `saveDraft()` to `intakeService.ts`
- [ ] Add `/intake/review` route
- [ ] **[UI Tasks - MANDATORY]** Validate UI matches wireframe before marking task complete
