# Task - TASK_002

## Requirement Reference
- **User Story**: US_044 — Staff Walk-in Appointment Creation
- **Story Location**: `.propel/context/tasks/EP-007/us_044/us_044.md`
- **Acceptance Criteria**:
  - AC-2: Appointment created with `status=booked, walk_in=true`; patient account created if requested.
  - AC-3: Phone/email match → return existing patient suggestion before creation.
  - AC-5: Walk-in added to today's queue immediately; no reminder emails dispatched.
- **Edge Cases**:
  - Same patient has appointment today → 409 "Patient already has an appointment today".
  - No insurance → `insurance_flagged=true`.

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
Implement `POST /api/appointments/walk-in` and `GET /api/patients/search` endpoints. Walk-in creation skips reminder job scheduling. Same-day duplicate check returns 409. Patient account optionally created in a single transaction with the appointment.

## Dependent Tasks
- `EP-001/us_015/task_002_be_booking_api.md` — Walk-in reuses `AppointmentEntity` but skips reminder scheduling.

## Impacted Components
- `server/PropelIQ.Api/Controllers/AppointmentsController.cs` — add POST /walk-in
- `server/PropelIQ.Api/Services/WalkInService.cs` — new
- `server/PropelIQ.Api/Controllers/PatientsController.cs` — add GET /search

## Implementation Plan
1. `GET /api/patients/search?phone=&email=` (`[Authorize(Roles="Staff")]`):
   - Search `Patient WHERE phone_number = phone OR email = email`; return `{id, name, phone, email}` or null.
2. `POST /api/appointments/walk-in` (`[Authorize(Roles="Staff")]`):
   - Check `WHERE patient_id = X AND slot_time::date = today`; if found and `forceCreate=false` → 409.
   - In a transaction: optionally create `Patient` account (if `createAccount=true`); create `Appointment(status=booked, walk_in=true, insurance_flagged = insuranceMissing)`.
   - Do NOT publish reminder job messages (walk-ins skip automated reminders).
   - Return 201 with `appointmentId`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Services/WalkInService.cs` | Walk-in creation with optional patient account |
| MODIFY | `server/PropelIQ.Api/Controllers/AppointmentsController.cs` | Add POST /walk-in |
| MODIFY | `server/PropelIQ.Api/Controllers/PatientsController.cs` | Add GET /search |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- `POST /walk-in` → appointment created with `walk_in=true`; no RabbitMQ reminder events
- `createAccount=true` → patient row created in same transaction
- Same-day duplicate → 409; `forceCreate=true` overrides
- No insurance → `insurance_flagged=true`

## Implementation Checklist
- [ ] Add `GET /patients/search` Staff-only endpoint
- [ ] Implement same-day duplicate check with 409 response
- [ ] Create walk-in appointment without publishing reminder events
- [ ] Optionally create patient account in same EF Core transaction
- [ ] Set `insurance_flagged=true` when insurance is blank
