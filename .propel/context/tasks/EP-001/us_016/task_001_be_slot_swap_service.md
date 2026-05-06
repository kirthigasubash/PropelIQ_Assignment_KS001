# Task - TASK_001

## Requirement Reference
- **User Story**: US_016 — Automatic Preferred Slot Swap
- **Story Location**: `.propel/context/tasks/EP-001/us_016/us_016.md`
- **Acceptance Criteria**:
  - AC-1: Within 30 seconds of a cancellation, system detects opening and swaps appointment to preferred slot with `swap_timestamp = NOW()`.
  - AC-2: Original slot released before new slot assigned; no double-allocation.
  - AC-3: Appointment reflects new time with "Upgraded to preferred slot" status; `preferred_slot_time` cleared.
  - AC-4: Multiple nominees for same slot → swap granted to earliest `created_at` (FIFO).
  - AC-5: Preferred slot never released before appointment date → `preferred_slot_time` cleared; original booking intact.
- **Edge Cases**:
  - Swap service down when slot opens: resilient queue processes swap on recovery; slot held "reserved for swap" for 5 minutes.
  - Patient cancels after swap: both swapped slot and `preferred_slot_time` released; audit log captures sequence.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | No |
| **Figma URL** | N/A |
| **Wireframe Status** | N/A |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | N/A |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| ORM | Entity Framework Core | 8.x |
| Database | PostgreSQL | 15+ |
| Message Queue | RabbitMQ | Latest |
| Scheduler | .NET BackgroundService | 8 (LTS) |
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
Implement the preferred slot swap service as a RabbitMQ consumer + background worker. When a slot is cancelled (`SlotReleasedEvent`), the worker queries appointments with `preferred_slot_time = cancelledSlotTime`, ordered by `created_at ASC` (FIFO), and atomically: (1) releases original slot, (2) assigns new slot, (3) sets `swap_timestamp`, (4) clears `preferred_slot_time`, (5) publishes a `SlotSwappedEvent` for email notification. Uses a DB transaction for atomicity. Implements 5-minute "reserved" state during recovery scenarios.

## Dependent Tasks
- `EP-001/us_015/task_002_be_booking_api.md` — Booking API with preferred_slot_time must exist.
- `EP-DATA/us_008/task_001_db_appointment_insurance_schema.md` — Appointment entity.

## Impacted Components
- `server/PropelIQ.Api/Workers/SlotSwapWorker.cs`
- `server/PropelIQ.Api/Services/SlotSwapService.cs`
- `server/PropelIQ.Api/Messaging/Events/SlotReleasedEvent.cs`
- `server/PropelIQ.Api/Messaging/Events/SlotSwappedEvent.cs`

## Implementation Plan
1. Create `SlotReleasedEvent.cs`: `AppointmentId (Guid)`, `ReleasedSlotTime (DateTime)`, `PatientId (Guid)`.
2. Create `SlotSwapService.ExecuteSwapAsync(DateTime releasedSlot)`: in a PostgreSQL transaction — find FIFO candidate (`preferred_slot_time = releasedSlot ORDER BY created_at ASC LIMIT 1`); if found: set candidate `slot_time = releasedSlot`, `swap_timestamp = UtcNow`, `preferred_slot_time = null`; release the candidate's original slot (set status `available`); commit; publish `SlotSwappedEvent`.
3. Create `SlotSwapWorker.cs`: `IHostedService` that subscribes to RabbitMQ `slot.released` queue; on message receive, calls `SlotSwapService.ExecuteSwapAsync`; on service-down recovery, message remains in queue (RabbitMQ durability); 5-minute TTL on "reserved" lock via Redis key `swap:lock:{slotTime}`.
4. Add `SlotReleasedEvent` publish to `CancellationService` (US_018) on appointment cancellation.
5. Register `SlotSwapWorker` as `AddHostedService`.
6. Add nightly cleanup job: clear `preferred_slot_time` for appointments whose preferred slot date has passed.

## Current Project State
```
server/PropelIQ.Api/
├── Workers/DatabaseBackupWorker.cs
├── Services/BookingService.cs
├── Messaging/Events/AppointmentCreatedEvent.cs
└── Program.cs
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Workers/SlotSwapWorker.cs` | RabbitMQ consumer for slot.released queue |
| CREATE | `server/PropelIQ.Api/Services/SlotSwapService.cs` | Atomic swap transaction logic |
| CREATE | `server/PropelIQ.Api/Messaging/Events/SlotReleasedEvent.cs` | Event published on appointment cancellation |
| CREATE | `server/PropelIQ.Api/Messaging/Events/SlotSwappedEvent.cs` | Event published after successful swap |
| MODIFY | `server/PropelIQ.Api/Program.cs` | Register SlotSwapWorker as hosted service |

## External References
- [RabbitMQ .NET Client (RabbitMQ.Client)](https://www.rabbitmq.com/dotnet.html)
- [EF Core Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [.NET IHostedService](https://learn.microsoft.com/en-us/dotnet/core/extensions/hosted-services)

## Build Commands
```bash
docker run -d -p 5672:5672 rabbitmq:3-management
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] Cancel an appointment with another patient having `preferred_slot_time` for that slot → swap occurs within 30 seconds
- [ ] DB transaction confirmed: old slot released and new slot assigned atomically (no double-allocation)
- [ ] Swapped appointment has `swap_timestamp` set and `preferred_slot_time = null`
- [ ] Two patients with same preferred slot → first `created_at` gets FIFO swap; second remains on preferred watch
- [ ] Appointment date passes without swap → `preferred_slot_time` cleared by nightly cleanup job

## Implementation Checklist
- [ ] Create `SlotReleasedEvent` and `SlotSwappedEvent` message contracts
- [ ] Create `SlotSwapService.ExecuteSwapAsync` with PostgreSQL transaction (FIFO select + atomic swap)
- [ ] Create `SlotSwapWorker` subscribing to `slot.released` RabbitMQ queue
- [ ] Implement 5-minute Redis lock for slot reservation during recovery
- [ ] Register `SlotSwapWorker` as hosted service in `Program.cs`
- [ ] Add `SlotReleasedEvent` publish in cancellation flow (US_018)
- [ ] Add nightly cleanup for expired `preferred_slot_time` values
- [ ] Test atomic swap: verify no double-booking in concurrent scenario
