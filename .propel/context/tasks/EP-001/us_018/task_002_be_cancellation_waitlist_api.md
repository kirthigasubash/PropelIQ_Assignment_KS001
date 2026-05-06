# Task - TASK_002

## Requirement Reference
- **User Story**: US_018 — Appointment Cancellation & Waitlist Management
- **Story Location**: `.propel/context/tasks/EP-001/us_018/us_018.md`
- **Acceptance Criteria**:
  - AC-1: `DELETE /api/appointments/{id}` sets `status = cancelled`, `deleted_at = NOW()`; slot available within 30 seconds.
  - AC-2: Cancellation clears `preferred_slot_time` and aborts any pending swap.
  - AC-3: `POST /api/waitlist` creates waitlist record with FIFO position returned.
  - AC-4: Freed slot triggers waitlist notification (email + SMS) within 5 minutes; 30-minute acceptance window.
  - AC-5: No response within 30 min → slot offered to next in queue.
- **Edge Cases**:
  - Early cancellation (<24h): record cancellation; add no-show risk flag to patient.
  - Empty waitlist: slot becomes available normally; no notifications sent.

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
Implement two backend endpoints: (1) `DELETE /api/appointments/{id}` — soft-cancels the appointment, clears `preferred_slot_time`, publishes `SlotReleasedEvent` for the swap worker, publishes `WaitlistNotificationRequired` event for the notification worker. (2) `POST /api/waitlist` — creates a Waitlist entity with FIFO position. Implements a `WaitlistNotificationWorker` that sends email + SMS via SendGrid/Twilio, sets a 30-minute Redis expiry on the offer, and advances the queue on expiry.

## Dependent Tasks
- `EP-DATA/us_008/task_001_db_appointment_insurance_schema.md` — Appointment entity.
- `EP-001/us_016/task_001_be_slot_swap_service.md` — SlotReleasedEvent contract.

## Impacted Components
- `server/PropelIQ.Api/Controllers/AppointmentsController.cs` — DELETE action
- `server/PropelIQ.Api/Controllers/WaitlistController.cs`
- `server/PropelIQ.Api/Services/CancellationService.cs`
- `server/PropelIQ.Api/Services/WaitlistService.cs`
- `server/PropelIQ.Api/Entities/Waitlist.cs`
- `server/PropelIQ.Api/Workers/WaitlistNotificationWorker.cs`

## Implementation Plan
1. Create `Waitlist.cs` entity: `Id (Guid PK)`, `PatientId (Guid FK)`, `RequestedDate (DateOnly)`, `Position (int)`, `Status (enum: Waiting/OfferSent/Accepted/Expired)`, `OfferExpiresAt (DateTime?)`, `CreatedAt`.
2. Create `CancellationService.CancelAppointmentAsync(Guid id)`: sets `status = cancelled`, `deleted_at = UtcNow`, `preferred_slot_time = null`; publishes `SlotReleasedEvent`; if <24h before appointment, increments `patient.no_show_risk_score`.
3. Add `DELETE /api/appointments/{id}` action to `AppointmentsController`: delegates to `CancellationService`; returns 204 No Content.
4. Create `WaitlistService.JoinWaitlistAsync`: creates `Waitlist` entity with `Position = count(waiting entries for date) + 1`; returns position.
5. Create `WaitlistController` with `POST /api/waitlist`.
6. Create `WaitlistNotificationWorker`: subscribes to `SlotReleasedEvent`; queries FIFO waitlist entry for the released date; sends email + SMS (via existing email/SMS services from US_040/US_041); sets Redis key `waitlist:offer:{waitlistId}` with 30-minute TTL; on TTL expiry callback, marks offer `Expired`, advances to next waitlisted patient.

## Current Project State
```
server/PropelIQ.Api/
├── Controllers/AppointmentsController.cs (GET /slots, POST)
├── Services/BookingService.cs, SlotSwapService.cs
├── Messaging/Events/SlotReleasedEvent.cs
└── Entities/ (no Waitlist yet)
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Entities/Waitlist.cs` | Waitlist entity |
| CREATE | `server/PropelIQ.Api/Services/CancellationService.cs` | Soft-cancel + preferred slot clear + event publish |
| CREATE | `server/PropelIQ.Api/Services/WaitlistService.cs` | Waitlist creation with FIFO positioning |
| CREATE | `server/PropelIQ.Api/Controllers/WaitlistController.cs` | POST /api/waitlist |
| CREATE | `server/PropelIQ.Api/Workers/WaitlistNotificationWorker.cs` | Waitlist offer → email+SMS + 30-min expiry |
| MODIFY | `server/PropelIQ.Api/Controllers/AppointmentsController.cs` | Add DELETE /api/appointments/{id} |
| CREATE | `server/PropelIQ.Api/Migrations/YYYYMMDD_AddWaitlistEntity.*` | Waitlist table migration |

## External References
- [ASP.NET Core DELETE Action (204 No Content)](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-8.0)
- [Redis Key Expiry Events](https://redis.io/docs/manual/keyspace-notifications/)
- [Twilio SMS .NET SDK](https://www.twilio.com/docs/sms/api/message-resource?code-sample=code-create-a-message&code-language=C%23)

## Build Commands
```bash
dotnet ef migrations add AddWaitlistEntity --project server/PropelIQ.Api
dotnet ef database update --project server/PropelIQ.Api
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] `DELETE /api/appointments/{id}` returns 204; appointment `deleted_at` set; slot available in next cache refresh
- [ ] `SlotReleasedEvent` published on cancellation; received by `SlotSwapWorker`
- [ ] `POST /api/waitlist` returns 201 with `position` field
- [ ] Create a booking, cancel it, have a waitlisted patient → notification sent within 5 minutes
- [ ] 30-minute acceptance window: simulate expiry; next in queue notified

## Implementation Checklist
- [ ] Create `Waitlist.cs` entity and EF Core migration
- [ ] Create `CancellationService` with soft-cancel + event publish + no-show risk flag
- [ ] Add `DELETE /api/appointments/{id}` to `AppointmentsController`
- [ ] Create `WaitlistService.JoinWaitlistAsync` with FIFO position
- [ ] Create `WaitlistController` POST endpoint
- [ ] Create `WaitlistNotificationWorker` with 30-min Redis offer TTL
- [ ] Handle empty waitlist: slot released normally; no notifications
