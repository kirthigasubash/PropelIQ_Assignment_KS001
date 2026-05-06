# Task - TASK_002

## Requirement Reference
- **User Story**: US_015 — Book Appointment with Preferred Slot Selection
- **Story Location**: `.propel/context/tasks/EP-001/us_015/us_015.md`
- **Acceptance Criteria**:
  - AC-2: `POST /api/appointments` creates appointment with `status = booked`, optional `preferred_slot_time`; returns HTTP 201.
  - AC-4: Concurrent booking of same slot → only one succeeds; loser receives HTTP 409.
  - AC-5: Booking without preferred slot creates appointment with `preferred_slot_time = NULL`.
- **Edge Cases**:
  - Past slot time: return HTTP 400 "Cannot book a slot in the past".
  - Same patient double-booking: return HTTP 409 "You already have an appointment at this time".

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
| Cache | Redis (Upstash) | 7.0+ |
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
Implement `POST /api/appointments` to create a new appointment. Uses a database-level optimistic concurrency lock (the partial unique index on `(slot_time, status='booked')`) to prevent double-booking races. Validates that `slot_time` is in the future. Optionally stores `preferred_slot_time`. On success, invalidates the Redis slot cache for the affected date and enqueues a PDF confirmation email job.

## Dependent Tasks
- `EP-DATA/us_008/task_001_db_appointment_insurance_schema.md` — Appointment entity + partial unique index.
- `EP-DATA/us_011/task_001_db_pgvector_redis_config.md` — Redis cache for slot invalidation.

## Impacted Components
- `server/PropelIQ.Api/Controllers/AppointmentsController.cs` — new POST action
- `server/PropelIQ.Api/Services/BookingService.cs`
- `server/PropelIQ.Api/DTOs/CreateBookingRequestDto.cs`

## Implementation Plan
1. Create `CreateBookingRequestDto.cs`: `SlotTime (DateTime, required)`, `PreferredSlotTime (DateTime?)`, `PatientId (Guid, required)`.
2. Create `BookingService.CreateBookingAsync`: validates `SlotTime > DateTime.UtcNow`; attempts INSERT into `appointments` table; catches `DbUpdateException` with unique-constraint violation code (`23505`) and translates to HTTP 409; on success, invalidates Redis key `slots:{SlotTime:yyyy-MM-dd}`.
3. Add `POST /api/appointments` action to `AppointmentsController`: accepts `CreateBookingRequestDto`; delegates to `BookingService`; returns `CreatedAtAction(201)` with appointment DTO on success.
4. Enqueue PDF confirmation job via RabbitMQ (message: `AppointmentCreatedEvent` with appointment ID) — consumed by PDF worker in US_017.
5. Register `BookingService` as scoped in DI.

## Current Project State
```
server/PropelIQ.Api/
├── Controllers/AppointmentsController.cs  ← Has GET /slots only
├── Services/SlotAvailabilityService.cs
└── Data/AppDbContext.cs (with Appointment entity + partial unique index)
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/Controllers/AppointmentsController.cs` | Add POST /api/appointments action |
| CREATE | `server/PropelIQ.Api/Services/BookingService.cs` | Booking creation with concurrency guard + cache invalidation |
| CREATE | `server/PropelIQ.Api/DTOs/CreateBookingRequestDto.cs` | Request DTO |
| CREATE | `server/PropelIQ.Api/DTOs/AppointmentResponseDto.cs` | Response DTO |
| CREATE | `server/PropelIQ.Api/Messaging/Events/AppointmentCreatedEvent.cs` | RabbitMQ message for PDF job |

## External References
- [PostgreSQL Unique Constraint Violation Code 23505](https://www.postgresql.org/docs/15/errcodes-appendix.html)
- [EF Core Handling DbUpdateException](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)
- [ASP.NET Core CreatedAtAction Response](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-8.0#createdataction)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
# Test: curl -X POST http://localhost:5000/api/appointments -H "Content-Type: application/json" -d '{"slotTime":"2026-04-16T09:00:00Z","patientId":"..."}'
```

## Implementation Validation Strategy
- [ ] POST with valid slot → 201 response with appointment DTO
- [ ] POST same slot twice concurrently → second request returns 409
- [ ] POST with `slot_time` in the past → 400 "Cannot book a slot in the past"
- [ ] Redis slot cache for the booking date is invalidated after successful POST
- [ ] `AppointmentCreatedEvent` is published to RabbitMQ queue
- [ ] Created appointment has correct `status = 'booked'` in DB

## Implementation Checklist
- [ ] Create `CreateBookingRequestDto` with slot_time + optional preferred_slot_time
- [ ] Create `BookingService.CreateBookingAsync` with past-date validation
- [ ] Translate `DbUpdateException` (code 23505) to HTTP 409 response
- [ ] Invalidate Redis `slots:{date}` key on successful booking
- [ ] Publish `AppointmentCreatedEvent` to RabbitMQ for PDF email worker
- [ ] Add POST action to `AppointmentsController`; return 201 with `CreatedAtAction`
- [ ] Register `BookingService` in DI
