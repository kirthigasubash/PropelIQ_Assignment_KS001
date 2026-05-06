# Task - TASK_001

## Requirement Reference
- **User Story**: US_045 & US_046 — Same-Day Queue Management & Patient Arrival Marking
- **Story Location**: `.propel/context/tasks/EP-007/us_045/us_045.md`, `.propel/context/tasks/EP-007/us_046/us_046.md`
- **Acceptance Criteria (us_045)**:
  - AC-1: All today's appointments sorted by `slot_time ASC`; status badge + wait time estimate.
  - AC-2: Walk-in appears in queue within 5 seconds.
  - AC-3: Drag-to-reorder persists `queue_position`.
  - AC-4: Status update → visual section move (Active/Completed) + wait recalculation.
  - AC-5: Tablet: full-width, large tap targets, swipe gestures for status updates.
- **Acceptance Criteria (us_046)**:
  - AC-1: "Mark Arrived" → status `checked-in`; green badge within 1 second.
  - AC-3: "Undo Arrival" → reverts to `booked` within 1 second.
  - AC-4: Swipe-right on row → reveals "Mark Arrived" action.
  - AC-5: Real-time push; other staff see update within 3 seconds.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-queue.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| State/Query | TanStack Query | v5 |
| Drag-and-Drop | @dnd-kit/core | latest |
| Virtual Scroll | @tanstack/react-virtual | v3 |
| Realtime | WebSocket / Server-Sent Events | native |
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
Build `QueueView.tsx` — a real-time queue page powered by SSE (`/api/queue/stream`) for live updates, `@dnd-kit/core` for drag-to-reorder, `@tanstack/react-virtual` for 50+ appointment virtual scrolling. Each `QueueRow.tsx` includes a "Mark Arrived" button and swipe-right gesture (Pointer Events API) that reveals the action. Status sections: Active and Completed.

## Dependent Tasks
- `EP-007/us_045/task_002_be_queue_api.md` — Queue endpoints and SSE stream.

## Impacted Components
- `client/src/pages/staff/QueueView.tsx` — new
- `client/src/components/queue/QueueRow.tsx` — new

## Implementation Plan
1. `useQueueSSE()` hook: connect to `GET /api/queue/stream` (SSE); on `appointment_updated` event → `queryClient.setQueryData(['today-queue'], updater)`.
2. `QueueView.tsx`:
   - `useQuery(['today-queue'])` initial load from `GET /api/appointments/today`.
   - `DndContext` from `@dnd-kit/core` wrapping the list; on `onDragEnd` → `PATCH /api/appointments/{id}/queue-position`.
   - `useVirtualizer` from `@tanstack/react-virtual` for 50+ rows.
   - Two sections: Active (all non-completed) | Completed.
3. `QueueRow.tsx`:
   - Status badge: Scheduled (grey), Checked-In (green), In-Progress (blue), Completed (faded).
   - "Mark Arrived" button → `PATCH /api/appointments/{id}/status { status: 'checked-in' }`; optimistic update.
   - "Undo Arrival" appears when status = `checked-in`.
   - Swipe-right (Pointer Events): `onPointerMove` → if delta.x > 80px → show action slot.
   - Disabled state for "Mark Arrived" on cancelled appointments (tooltip).

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/pages/staff/QueueView.tsx` | Main queue view with SSE + virtual scroll |
| CREATE | `client/src/components/queue/QueueRow.tsx` | Queue row with status + arrival actions |

## External References
- [@dnd-kit/core Docs](https://docs.dndkit.com/)
- [TanStack Virtual Docs](https://tanstack.com/virtual/v3)

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- Queue loads with today's appointments sorted by slot_time
- Walk-in added → SSE push; new row appears within 5 seconds
- Drag reorder → `queue_position` persisted; row moves visually
- "Mark Arrived" → green badge within 1s; other clients see update via SSE ≤3s
- 50+ appointments → virtual scroll renders only visible rows

## Implementation Checklist
- [ ] Implement `useQueueSSE` hook subscribing to SSE appointment updates
- [ ] Build `QueueView` with DndContext for drag-to-reorder
- [ ] Integrate `useVirtualizer` for 50+ row performance
- [ ] Create `QueueRow` with status badge, Mark Arrived, and Undo actions
- [ ] Implement swipe-right gesture to reveal action button (Pointer Events)
- [ ] Disable "Mark Arrived" for cancelled appointments with tooltip
