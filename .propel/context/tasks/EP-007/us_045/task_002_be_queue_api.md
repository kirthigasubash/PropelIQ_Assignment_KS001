# Task - TASK_002

## Requirement Reference
- **User Story**: US_045 & US_046 — Queue Management & Arrival Marking API
- **Story Location**: `.propel/context/tasks/EP-007/us_045/us_045.md`, `.propel/context/tasks/EP-007/us_046/us_046.md`
- **Acceptance Criteria**:
  - `GET /api/appointments/today` → today's appointments sorted by `slot_time ASC`.
  - `PATCH /appointments/{id}/status` → update status; broadcast SSE push to all connected staff.
  - `PATCH /appointments/{id}/queue-position` → persist drag-reorder.
  - `GET /api/queue/stream` → SSE endpoint for real-time push.
  - Arrival/undo → `AuditLog` entry with staff ID.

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
| Realtime | SSE (Server-Sent Events) | ASP.NET Core |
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
Implement the queue backend: `GET /appointments/today`, `PATCH /appointments/{id}/status`, `PATCH /appointments/{id}/queue-position`, and `GET /queue/stream` (SSE). Use a singleton `IQueueBroadcaster` to push events to all SSE clients on status changes. Arrival/undo creates `AuditLog` entries.

## Dependent Tasks
- `EP-007/us_044/task_002_be_walkin_api.md` — Walk-in appointments appear in today's queue.

## Impacted Components
- `server/PropelIQ.Api/Controllers/QueueController.cs` — new
- `server/PropelIQ.Api/Services/QueueBroadcaster.cs` — new singleton SSE broadcaster

## Implementation Plan
1. Register `QueueBroadcaster` as singleton: maintains `ConcurrentDictionary<string, HttpResponse>` of connected SSE clients.
2. `GET /api/appointments/today` (`[Authorize(Roles="Staff")]`): query `WHERE slot_time::date = today ORDER BY queue_position, slot_time`; project to `AppointmentQueueItemDto`.
3. `PATCH /api/appointments/{id}/status` (`[Authorize(Roles="Staff")]`):
   - Validate transition (no `booked→booked`; `cancelled` not patchable).
   - Update `Appointment.Status`; `UpdatedAt = UtcNow`.
   - For `checked-in`: write `AuditLog(action_type='patient_arrived', user_id=staff.id, ip_address)`.
   - For revert to `booked`: write `AuditLog(action_type='patient_arrival_undone')`.
   - Call `QueueBroadcaster.PushAsync(appointmentId, newStatus)`.
4. `PATCH /api/appointments/{id}/queue-position`: update `queue_position` field.
5. `GET /api/queue/stream`: set `Content-Type: text/event-stream`; keep connection alive; `QueueBroadcaster` writes events as `data: {json}\n\n`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Controllers/QueueController.cs` | Queue endpoints + SSE stream |
| CREATE | `server/PropelIQ.Api/Services/QueueBroadcaster.cs` | SSE push broadcaster singleton |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- GET /today → appointments for today sorted by slot_time
- PATCH /status → status updated; SSE push received by FE client within 3s
- `checked-in` status → AuditLog entry created with staff ID
- PATCH /queue-position → persisted; FE order reflects new position
- SSE endpoint keeps connection alive with heartbeat comment lines

## Implementation Checklist
- [ ] Create `QueueBroadcaster` singleton with concurrent client registry
- [ ] Implement GET /appointments/today with queue_position sort
- [ ] Implement PATCH /status with transition validation and AuditLog writes
- [ ] Broadcast status change to all SSE clients via QueueBroadcaster
- [ ] Implement PATCH /queue-position for drag reorder
- [ ] Implement SSE stream endpoint with heartbeat (15s comment line)
