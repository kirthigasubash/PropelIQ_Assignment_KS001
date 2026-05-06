# Task - TASK_001

## Requirement Reference
- **User Story**: US_014 — Browse Available Appointment Slots
- **Story Location**: `.propel/context/tasks/EP-001/us_014/us_014.md`
- **Acceptance Criteria**:
  - AC-1: Booking page loads slots for next 7 days in calendar grid within <2 seconds (p95).
  - AC-2: Date selection highlights available slots; unavailable slots show "Taken" grayed-out.
  - AC-3: No-slot date shows "No available slots – join waitlist?" with waitlist CTA.
  - AC-4: UI refreshes availability within 60 seconds if another user books a slot.
  - AC-5: Responsive layout on mobile with 44×44px minimum tap-targets; no horizontal scroll.
- **Edge Cases**:
  - API error: inline error banner + retry button; no broken layout.
  - 100+ slots: paginated in 20-slot segments with "Show more" toggle.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | TODO: Upload to `.propel/context/wireframes/Hi-Fi/wireframe-SCR-booking-slots.[html\|png\|jpg]` or provide external URL |
| **Screen Spec** | N/A (figma_spec.md not present) |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A (designsystem.md not present) |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| Frontend Build | Vite | 5.0+ |
| Frontend Styling | Tailwind CSS | 3.4+ |
| State Management | React Query (TanStack Query) | 5.x |
| Backend | N/A (API consumed, not built here) | N/A |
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
Build the `SlotBrowser` React component that displays a 7-day forward-looking appointment slot calendar. Slots are fetched via `GET /api/appointments/slots` using React Query (with 60-second stale time for auto-refresh). Available slots are rendered in a selectable grid; unavailable slots are grayed-out with "Taken" label; empty dates show the waitlist CTA. Implements pagination (20 slots per page) and a responsive Tailwind layout with WCAG-compliant 44px minimum tap-targets.

## Dependent Tasks
- `EP-TECH/us_001/task_001_fe_frontend_scaffold.md` — React project must be scaffolded.
- `EP-001/us_014/task_002_be_slot_availability_api.md` — Slot API endpoint must be available (or mocked).

## Impacted Components
- `app/src/pages/BookingPage.tsx` — page wrapper
- `app/src/components/SlotBrowser/SlotBrowser.tsx` — calendar grid component
- `app/src/components/SlotBrowser/SlotCard.tsx` — individual slot card (available/taken/waitlist states)
- `app/src/services/appointmentService.ts` — API call abstraction
- `app/src/hooks/useAppointmentSlots.ts` — React Query hook

## Implementation Plan
1. Install TanStack Query: `npm install @tanstack/react-query`; configure `QueryClientProvider` in `App.tsx`.
2. Create `appointmentService.ts`: `getSlots(startDate, endDate): Promise<SlotDto[]>` calling `GET /api/appointments/slots?start=&end=`.
3. Create `useAppointmentSlots.ts` hook: wraps `useQuery` with `staleTime: 60_000` (60-second auto-refresh), `retry: 2`.
4. Create `SlotCard.tsx`: props `slot: SlotDto`; renders available (clickable, blue border), taken (gray, disabled), and waitlist CTA states; minimum 44×44px height via Tailwind `min-h-[44px]`.
5. Create `SlotBrowser.tsx`: 7-day horizontal scroll container (desktop grid, mobile column via Tailwind `grid-cols-7 sm:grid-cols-1`); groups `SlotDto[]` by date; renders `SlotCard` per slot; "no slots" date cell with "Join Waitlist" button; pagination via local state (20 per page, "Show more" toggle).
6. Add error boundary / inline error banner: if query `isError`, render `Alert` component with retry button that calls `refetch()`.
7. Create `BookingPage.tsx`: renders `SlotBrowser`; passes selected slot up to parent state for `BookingForm` (US_015).

## Current Project State
```
app/src/
├── components/index.ts   ← barrel (empty)
├── pages/index.ts        ← barrel (HealthCheck only)
├── services/index.ts     ← barrel (empty)
└── hooks/index.ts        ← barrel (empty)
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `app/src/pages/BookingPage.tsx` | Booking page container integrating SlotBrowser |
| CREATE | `app/src/components/SlotBrowser/SlotBrowser.tsx` | 7-day calendar slot grid with search/date filter |
| CREATE | `app/src/components/SlotBrowser/SlotCard.tsx` | Individual slot card component (3 states) |
| CREATE | `app/src/services/appointmentService.ts` | `getSlots()` API call |
| CREATE | `app/src/hooks/useAppointmentSlots.ts` | React Query hook with 60s stale time |
| CREATE | `app/src/types/appointment.ts` | `SlotDto` TypeScript type |
| MODIFY | `app/src/App.tsx` | Add `/booking` route for BookingPage |
| MODIFY | `app/src/main.tsx` | Wrap with `QueryClientProvider` |
| MODIFY | `app/src/pages/index.ts` | Export BookingPage |

## External References
- [TanStack Query v5 Docs](https://tanstack.com/query/v5/docs/react/overview)
- [React Query staleTime Guide](https://tanstack.com/query/v5/docs/react/guides/caching)
- [Tailwind CSS Responsive Grid](https://tailwindcss.com/docs/grid-template-columns)
- [WCAG 2.5.5 Target Size AA (44×44px)](https://www.w3.org/WAI/WCAG22/Understanding/target-size-minimum.html)

## Build Commands
```bash
npm install @tanstack/react-query
npm run dev
npm run build
```

## Implementation Validation Strategy
- [ ] Booking page loads and displays slots within 2 seconds (measured with DevTools Network tab)
- [ ] Available slots render with clickable styling; taken slots render grayed-out with "Taken" label
- [ ] Empty date shows "No available slots – join waitlist?" with functioning CTA
- [ ] Slot auto-refreshes after 60 seconds (simulate by mutating DB and waiting)
- [ ] On mobile (375px viewport), layout renders without horizontal scroll; tap-targets are ≥44×44px
- [ ] API error state renders inline error banner with retry button
- [ ] 100+ slots → first 20 shown + "Show more" paginates correctly

## Implementation Checklist
- [ ] Install and configure TanStack Query provider in `App.tsx`
- [ ] Create `SlotDto` TypeScript interface
- [ ] Create `appointmentService.ts` with `getSlots()` function
- [ ] Create `useAppointmentSlots` hook with 60s stale time and retry:2
- [ ] Create `SlotCard.tsx` with available/taken/waitlist states + 44px min height
- [ ] Create `SlotBrowser.tsx` with 7-day grid, date grouping, pagination
- [ ] Add inline error banner with `refetch()` retry
- [ ] Create `BookingPage.tsx` and wire to `/booking` route
- [ ] **[UI Tasks - MANDATORY]** Validate UI matches wireframe before marking task complete (update when wireframe provided)
