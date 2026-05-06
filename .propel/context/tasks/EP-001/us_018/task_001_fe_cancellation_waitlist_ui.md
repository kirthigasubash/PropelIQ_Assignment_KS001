# Task - TASK_001

## Requirement Reference
- **User Story**: US_018 — Appointment Cancellation & Waitlist Management
- **Story Location**: `.propel/context/tasks/EP-001/us_018/us_018.md`
- **Acceptance Criteria**:
  - AC-1: "Cancel Appointment" + confirm → status = `cancelled`, `deleted_at = NOW()`, slot available within 30 seconds.
  - AC-2: Cancellation with preferred slot → preferred slot monitoring cleared, pending swap aborted.
  - AC-3: All slots booked → "Join Waitlist" creates waitlist record with queue position shown.
  - AC-4: Slot freed → waitlisted patient notified (email + SMS) within 5 minutes; 30-minute acceptance window.
  - AC-5: No response within 30 minutes → slot offered to next in queue.
- **Edge Cases**:
  - Cancellation <24h: standard rules; no-show risk flag added to patient profile.
  - Empty waitlist: slot simply becomes available for normal booking.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | TODO: Upload to `.propel/context/wireframes/Hi-Fi/wireframe-SCR-waitlist.[html\|png\|jpg]` or provide external URL |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| Frontend Styling | Tailwind CSS | 3.4+ |
| State Management | TanStack Query | 5.x |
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
Build two React UI flows: (1) Appointment cancellation — "Cancel" button with confirmation modal; on confirm, calls `DELETE /api/appointments/{id}`; shows success toast; refreshes appointment list. (2) Waitlist join — on fully-booked date shows "Join Waitlist" button; on click, calls `POST /api/waitlist`; confirms queue position on-screen. Shows waitlist status badge on appointments page when patient is on waitlist.

## Dependent Tasks
- `EP-001/us_015/task_001_fe_booking_ui.md` — Booking UI must exist (appointments page).

## Impacted Components
- `app/src/components/AppointmentCard/AppointmentCard.tsx` — cancel button integration
- `app/src/components/CancelConfirmModal/CancelConfirmModal.tsx`
- `app/src/components/WaitlistButton/WaitlistButton.tsx`
- `app/src/pages/MyAppointmentsPage.tsx`
- `app/src/services/appointmentService.ts` — cancel + waitlist API calls

## Implementation Plan
1. Extend `appointmentService.ts`: `cancelAppointment(appointmentId: string): Promise<void>` calling `DELETE /api/appointments/{id}`; `joinWaitlist(dto: JoinWaitlistDto): Promise<WaitlistResponseDto>` calling `POST /api/waitlist`.
2. Create `CancelConfirmModal.tsx`: modal with "Are you sure?" message, "Confirm Cancel" (danger button) and "Keep Appointment" buttons; on confirm calls `cancelAppointment` via React Query mutation; optimistic UI update; on error shows inline error.
3. Create `AppointmentCard.tsx`: displays appointment details + status badge; renders "Cancel" button triggering `CancelConfirmModal`; if appointment has `preferred_slot_time`, shows "Watching for preferred slot" chip.
4. Update `SlotBrowser.tsx`: if date has `status = 'all_booked'`, show `WaitlistButton` instead of empty message.
5. Create `WaitlistButton.tsx`: on click calls `joinWaitlist`; on success shows "You're #[position] in line" confirmation inline.
6. Create `MyAppointmentsPage.tsx`: lists patient's active appointments using `useQuery`; renders `AppointmentCard` for each.

## Current Project State
```
app/src/
├── pages/BookingPage.tsx, BookingConfirmationPage.tsx
├── components/SlotBrowser/, BookingForm/
└── services/appointmentService.ts (getSlots, createBooking)
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `app/src/components/AppointmentCard/AppointmentCard.tsx` | Appointment card with cancel button |
| CREATE | `app/src/components/CancelConfirmModal/CancelConfirmModal.tsx` | Cancellation confirmation modal |
| CREATE | `app/src/components/WaitlistButton/WaitlistButton.tsx` | Waitlist join flow with queue position |
| CREATE | `app/src/pages/MyAppointmentsPage.tsx` | Patient appointments list page |
| MODIFY | `app/src/services/appointmentService.ts` | Add cancelAppointment + joinWaitlist |
| MODIFY | `app/src/components/SlotBrowser/SlotBrowser.tsx` | Show WaitlistButton for all-booked dates |
| MODIFY | `app/src/App.tsx` | Add `/my-appointments` route |

## External References
- [React Query Mutations (TanStack)](https://tanstack.com/query/v5/docs/react/guides/mutations)
- [Tailwind CSS Modal / Dialog](https://tailwindcss.com/docs/overflow)
- [WCAG Alert Pattern for Modals](https://www.w3.org/WAI/ARIA/apg/patterns/alertdialog/)

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- [ ] Click "Cancel" → modal appears; click "Confirm Cancel" → appointment cancelled; list refreshes
- [ ] Cancellation with `preferred_slot_time` → preferred slot chip removed from UI
- [ ] All-booked date → "Join Waitlist" button renders; click → "You're #N in line" shown
- [ ] Network error during cancel → inline error shown; appointment unchanged
- [ ] Mobile viewport (375px): cancel button and modal render correctly with ≥44px tap targets

## Implementation Checklist
- [ ] Extend `appointmentService.ts` with `cancelAppointment()` and `joinWaitlist()`
- [ ] Create `CancelConfirmModal.tsx` with optimistic cancel mutation
- [ ] Create `AppointmentCard.tsx` with status badge + cancel + preferred-slot chip
- [ ] Update `SlotBrowser.tsx` for all-booked date → show `WaitlistButton`
- [ ] Create `WaitlistButton.tsx` with queue position confirmation
- [ ] Create `MyAppointmentsPage.tsx` listing active appointments
- [ ] Add `/my-appointments` route
- [ ] **[UI Tasks - MANDATORY]** Validate UI matches wireframe before marking task complete (update when wireframe provided)
