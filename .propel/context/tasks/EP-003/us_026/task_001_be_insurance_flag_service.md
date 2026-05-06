# Task - TASK_001

## Requirement Reference
- **User Story**: US_026 — Soft Insurance Verification at Booking Submission
- **Story Location**: `.propel/context/tasks/EP-003/us_026/us_026.md`
- **Acceptance Criteria**:
  - AC-1: Booking with unrecognised carrier or mismatched ID → `insurance_flagged = true` on `Appointment`; appears in staff dashboard "Needs insurance review" queue.
  - AC-3: Staff "Override: Valid" → `insurance_flagged = false`; override recorded in `AuditLog` with staff ID.
  - AC-4: Booking passing all checks → `insurance_flagged = false`; no review entry.
  - AC-5: Walk-in without insurance → `insurance_flagged = true`, note "Walk-in – insurance pending".
- **Edge Cases**:
  - Nightly job re-validates flagged bookings against updated records; auto-clears valid ones.
  - Blank payer name → flagged with "Insurance Missing" label.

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
| Background Worker | .NET IHostedService | 8 |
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
Implement soft insurance verification logic that runs at booking submission: set `insurance_flagged = true` on the `Appointment` entity when the carrier is unrecognised, the ID format mismatches, or insurance is absent. Add a staff override endpoint (`PATCH /api/appointments/{id}/insurance-override`) that clears the flag and writes to `AuditLog`. Add a nightly `InsuranceRevalidationWorker` that re-validates flagged bookings. No live payer API is called — all checks are against the local `insurance_records` table.

## Dependent Tasks
- `EP-001/us_015/task_002_be_booking_api.md` — Booking creation flow.
- `EP-003/us_025/task_002_be_insurance_id_validation_api.md` — `InsuranceValidationService` reused here.
- `EP-DATA/us_010/task_001_db_medcode_audit_conflict_schema.md` — `AuditLog` entity.

## Impacted Components
- `server/PropelIQ.Api/Services/BookingService.cs` — extend with insurance flag logic
- `server/PropelIQ.Api/Controllers/AppointmentsController.cs` — add PATCH /insurance-override
- `server/PropelIQ.Api/Workers/InsuranceRevalidationWorker.cs` — new nightly worker

## Implementation Plan
1. Extend `BookingService.CreateBookingAsync`: after normal booking, call `InsuranceValidationService`; if `!valid` or carrier not found or insurance blank → set `Appointment.InsuranceFlagged = true`, `InsuranceNote = determinedNote`.
2. Add `PATCH /api/appointments/{id}/insurance-override` to `AppointmentsController` (`[Authorize(Roles = "Staff")]`):
   - Fetch appointment; set `InsuranceFlagged = false`; save.
   - Write `AuditLog` entry: `EntityType = "Appointment"`, `Action = "InsuranceOverride"`, `ActorId = currentUser.Id`, `Timestamp = UtcNow`.
3. Create `InsuranceRevalidationWorker : BackgroundService`:
   - Runs nightly at 01:00 UTC.
   - Queries all `WHERE insurance_flagged = true` appointments.
   - Re-runs `InsuranceValidationService` for each; auto-clears flag if now valid.
   - Logs results via Serilog (`insurance.revalidation.cleared` metric).

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/Services/BookingService.cs` | Set insurance_flagged at booking creation |
| MODIFY | `server/PropelIQ.Api/Controllers/AppointmentsController.cs` | Add PATCH /insurance-override |
| CREATE | `server/PropelIQ.Api/Workers/InsuranceRevalidationWorker.cs` | Nightly re-validation job |

## External References
- [.NET BackgroundService Docs](https://learn.microsoft.com/en-us/dotnet/core/extensions/hosted-services)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Booking with unrecognised carrier → `insurance_flagged = true` in DB
- Booking with blank insurance → `InsuranceNote = "Insurance Missing"`, flag = true
- `PATCH /insurance-override` (Staff role) → flag = false; `AuditLog` entry created
- Nightly worker: flagged booking with now-valid format → flag auto-cleared

## Implementation Checklist
- [ ] Extend `BookingService` to call insurance validation and set `insurance_flagged`
- [ ] Set `InsuranceNote` for blank/walk-in/mismatch cases
- [ ] Add `PATCH /insurance-override` Staff-only endpoint
- [ ] Write `AuditLog` entry on override with staff actor ID
- [ ] Create `InsuranceRevalidationWorker` running at 01:00 UTC nightly
- [ ] Register worker in `Program.cs` `AddHostedService`
