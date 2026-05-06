# Task - TASK_002

## Requirement Reference
- **User Story**: US_014 — Browse Available Appointment Slots
- **Story Location**: `.propel/context/tasks/EP-001/us_014/us_014.md`
- **Acceptance Criteria**:
  - AC-1: Available slots for next 7 days returned within <2 seconds (p95).
  - AC-2: Response distinguishes available vs. unavailable slots with status field.
  - AC-3: Empty-day scenario returns empty array (not 404).
  - AC-4: Slots modified after booking are reflected in the next cache miss (max 60 seconds).
  - AC-5: Slots endpoint supports `?start=&end=` date range query parameters.
- **Edge Cases**:
  - Invalid date range: return HTTP 400 with validation message.
  - Date range >30 days: request capped to 30 days; extra range truncated with warning header.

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
Implement `GET /api/appointments/slots` endpoint that returns available and unavailable appointment slots for a date range. Queries the `appointments` table for booked slots and generates a slot grid (e.g., every 30 minutes from 08:00–17:00) with availability status. Response cached in Redis for 60 seconds per date key (`slots:{date}`) to meet NFR-001 p95 <2 seconds. Implements date range validation and 30-day cap.

## Dependent Tasks
- `EP-DATA/us_007/task_001_db_patient_staff_schema.md` — Staff entity needed for appointment owner.
- `EP-DATA/us_008/task_001_db_appointment_insurance_schema.md` — Appointment entity needed.
- `EP-DATA/us_011/task_001_db_pgvector_redis_config.md` — Redis cache configured.

## Impacted Components
- `server/PropelIQ.Api/Controllers/AppointmentsController.cs`
- `server/PropelIQ.Api/Services/SlotAvailabilityService.cs`
- `server/PropelIQ.Api/DTOs/SlotDto.cs`

## Implementation Plan
1. Create `SlotDto.cs`: `SlotTime (DateTime)`, `Status (SlotStatus enum: Available/Booked/Blocked)`, `AppointmentId (Guid?)`.
2. Create `SlotAvailabilityService.cs`: accepts `DateOnly start, DateOnly end`; validates range ≤30 days; generates all slot times at 30-minute intervals (08:00–17:00); queries `appointments` for the range to identify booked slots; checks Redis cache key `slots:{date}` first; on miss, queries DB and caches result with 60s TTL.
3. Create `AppointmentsController.cs` with `GET /api/appointments/slots`: accepts `?start=yyyy-MM-dd&end=yyyy-MM-dd`; delegates to `SlotAvailabilityService`; returns `IEnumerable<SlotDto>` with 200; date range >30 days returns 400.
4. Add `[ResponseCache(Duration = 60)]` attribute for CDN-level hints.
5. Wire controller into DI; register `SlotAvailabilityService` as scoped.

## Current Project State
```
server/PropelIQ.Api/
├── Controllers/HealthController.cs
├── Data/AppDbContext.cs (with Appointment entity)
├── Services/
└── DTOs/
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Controllers/AppointmentsController.cs` | GET /api/appointments/slots endpoint |
| CREATE | `server/PropelIQ.Api/Services/SlotAvailabilityService.cs` | Slot grid generation + Redis caching |
| CREATE | `server/PropelIQ.Api/DTOs/SlotDto.cs` | Slot response DTO |
| CREATE | `server/PropelIQ.Api/DTOs/Enums/SlotStatus.cs` | Available/Booked/Blocked enum |

## External References
- [ASP.NET Core Controller Actions](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/actions?view=aspnetcore-8.0)
- [EF Core Date Range Queries](https://learn.microsoft.com/en-us/ef/core/querying/comparisons)
- [Redis Distributed Cache in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/distributed?view=aspnetcore-8.0)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
# Test: curl "http://localhost:5000/api/appointments/slots?start=2026-04-15&end=2026-04-22"
```

## Implementation Validation Strategy
- [ ] `GET /api/appointments/slots?start=2026-04-15&end=2026-04-22` returns 200 with slot array
- [ ] Response time <2 seconds p95 (measure with 10 sequential requests)
- [ ] Date with no bookings returns all slots as `Available`
- [ ] Cache hit: second identical request served from Redis (log shows cache hit)
- [ ] Invalid date format returns HTTP 400 with validation message
- [ ] Date range >30 days returns HTTP 400

## Implementation Checklist
- [ ] Create `SlotDto.cs` and `SlotStatus` enum
- [ ] Create `SlotAvailabilityService`: 30-min slot grid generator
- [ ] Implement Redis cache check (`slots:{date}`) with 60s TTL
- [ ] Create `AppointmentsController` with `GET /api/appointments/slots`
- [ ] Add date range validation (max 30 days, no past dates)
- [ ] Register `SlotAvailabilityService` in DI
- [ ] Verify response time <2 seconds with caching enabled
