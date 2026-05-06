# Task - TASK_001

## Requirement Reference
- **User Story**: US_015 — Book Appointment with Preferred Slot Selection
- **Story Location**: `.propel/context/tasks/EP-001/us_015/us_015.md`
- **Acceptance Criteria**:
  - AC-1: Clicking "Book Now" on a slot shows booking form with optional preferred slot selector from unavailable slots.
  - AC-2: Form submission saves appointment with `status = booked` and optional `preferred_slot_time`; returns HTTP 201.
  - AC-3: Appointments page shows "Booked" status + "Preferred slot: [time] – watching" if preferred nominated.
  - AC-4: Concurrent booking of same slot → only one succeeds; loser receives HTTP 409.
  - AC-5: Booking without preferred slot creates appointment with `preferred_slot_time = NULL`.
- **Edge Cases**:
  - Preferred slot becomes available mid-form: notify user; allow direct booking.
  - Past slot booking: HTTP 400 "Cannot book a slot in the past".

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | TODO: Upload to `.propel/context/wireframes/Hi-Fi/wireframe-SCR-booking-form.[html\|png\|jpg]` or provide external URL |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| Frontend Styling | Tailwind CSS | 3.4+ |
| State Management | React Hook Form | 7.x |
| HTTP Client | Axios / fetch | Latest |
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
Build the `BookingForm` React component that appears when a patient selects an available slot. The form includes an optional "preferred slot" selector (rendered from unavailable slots in the `SlotBrowser`) and a submit button. On success (HTTP 201), the user is redirected to the confirmation page with booking details. On conflict (HTTP 409), an inline error informs the user the slot is gone and prompts re-selection. Implements loading/submitting states and client-side validation.

## Dependent Tasks
- `EP-001/us_014/task_001_fe_slot_browsing_ui.md` — `SlotBrowser` must exist to pass selected slot.

## Impacted Components
- `app/src/components/BookingForm/BookingForm.tsx`
- `app/src/components/BookingForm/PreferredSlotSelector.tsx`
- `app/src/pages/BookingPage.tsx` — updated to host BookingForm below SlotBrowser
- `app/src/services/appointmentService.ts` — new `createBooking()` function
- `app/src/pages/BookingConfirmationPage.tsx`

## Implementation Plan
1. Install React Hook Form: `npm install react-hook-form`.
2. Extend `appointmentService.ts` with `createBooking(dto: CreateBookingDto): Promise<BookingResponseDto>` calling `POST /api/appointments`.
3. Create `PreferredSlotSelector.tsx`: renders unavailable slots from `SlotBrowser` as a dropdown or list; optional (`isRequired = false`); renders "No preferred slot" default option.
4. Create `BookingForm.tsx`: uses `react-hook-form` with fields `selectedSlot`, `preferredSlotTime (optional)`; POST on submit; shows loading spinner during in-flight request; on 201 → navigate to `/booking/confirmation`; on 409 → inline "Slot no longer available, please select another" error; clears slot selection.
5. Create `BookingConfirmationPage.tsx`: displays appointment details from navigation state; back-to-home link.
6. Update `BookingPage.tsx`: renders `SlotBrowser` + conditionally renders `BookingForm` when a slot is selected.

## Current Project State
```
app/src/
├── pages/BookingPage.tsx  ← Has SlotBrowser only
├── components/SlotBrowser/
├── services/appointmentService.ts  ← Has getSlots() only
└── types/appointment.ts
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `app/src/components/BookingForm/BookingForm.tsx` | Booking form with preferred slot selector + submission |
| CREATE | `app/src/components/BookingForm/PreferredSlotSelector.tsx` | Optional preferred slot picker |
| CREATE | `app/src/pages/BookingConfirmationPage.tsx` | Post-booking confirmation page |
| MODIFY | `app/src/services/appointmentService.ts` | Add `createBooking()` function |
| MODIFY | `app/src/pages/BookingPage.tsx` | Integrate BookingForm below SlotBrowser |
| MODIFY | `app/src/App.tsx` | Add `/booking/confirmation` route |
| CREATE | `app/src/types/booking.ts` | `CreateBookingDto`, `BookingResponseDto` TypeScript types |

## External References
- [React Hook Form v7 Docs](https://react-hook-form.com/docs)
- [React Router v6 useNavigate](https://reactrouter.com/en/main/hooks/use-navigate)
- [Tailwind CSS Form Styling](https://tailwindcss.com/docs/plugins#forms)

## Build Commands
```bash
npm install react-hook-form
npm run dev
```

## Implementation Validation Strategy
- [ ] Click available slot → `BookingForm` appears with chosen slot pre-filled
- [ ] Submit without preferred slot → appointment created with `preferred_slot_time = NULL`
- [ ] Submit with preferred slot → appointment created with `preferred_slot_time` populated
- [ ] HTTP 201 response → redirect to `/booking/confirmation` with appointment details
- [ ] Simulate HTTP 409 response → inline error displayed; slot selection cleared
- [ ] Submit with past slot time → client-side validation prevents submission

## Implementation Checklist
- [ ] Install and configure React Hook Form
- [ ] Extend `appointmentService.ts` with `createBooking()`
- [ ] Create `PreferredSlotSelector.tsx` with unavailable slot list
- [ ] Create `BookingForm.tsx` with form submission and error handling
- [ ] Create `BookingConfirmationPage.tsx` displaying booking details
- [ ] Update `BookingPage.tsx` to integrate BookingForm
- [ ] Add `/booking/confirmation` route to `App.tsx`
- [ ] Test concurrent submission simulation (HTTP 409 handling)
- [ ] **[UI Tasks - MANDATORY]** Validate UI matches wireframe before marking task complete (update when wireframe provided)
