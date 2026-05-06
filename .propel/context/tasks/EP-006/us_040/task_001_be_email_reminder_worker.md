# Task - TASK_001

## Requirement Reference
- **User Story**: US_040 — Email Appointment Reminder Dispatch
- **Story Location**: `.propel/context/tasks/EP-006/us_040/us_040.md`
- **Acceptance Criteria**:
  - AC-1: Appointment booked → enqueue T-48h and T-24h RabbitMQ reminder jobs.
  - AC-2: T-48h email: clinic name, date/time, Reschedule link, Cancel link.
  - AC-3: T-24h email: same + "Pre-visit instructions" section.
  - AC-4: Appointment cancelled → both pending jobs dequeued.
  - AC-5: Slot swap → old jobs cancelled; new ones scheduled for updated `slot_time`.
- **Edge Cases**:
  - Email bounce → SendGrid webhook logs bounce; patient flagged in staff dashboard.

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
| Email | SendGrid | API v3 |
| Messaging | RabbitMQ | latest |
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
Implement `ReminderSchedulerService` that publishes two `ReminderJobMessage` payloads to the `appointment.reminders` RabbitMQ exchange (with `scheduled_at` headers for T-48h and T-24h). `EmailReminderWorker` consumes them, renders an HTML email template with Razor, and dispatches via SendGrid API v3. Handles cancellation/swap by dequeuing pending jobs via a job registry in Redis.

## Dependent Tasks
- `EP-001/us_015/task_002_be_booking_api.md` — `AppointmentCreatedEvent` triggers reminder scheduling.

## Impacted Components
- `server/PropelIQ.Api/Services/ReminderSchedulerService.cs` — new
- `server/PropelIQ.Api/Workers/EmailReminderWorker.cs` — new
- `server/PropelIQ.Api/Templates/Email/reminder_48h.html` — new Razor template
- `server/PropelIQ.Api/Templates/Email/reminder_24h.html` — new Razor template

## Implementation Plan
1. `ReminderSchedulerService.ScheduleAsync(appointment)`:
   - Compute `T48 = slot_time - 48h`; `T24 = slot_time - 24h`.
   - Publish `ReminderJobMessage(type=email, template=48h, appointmentId, scheduledAt=T48)` to RabbitMQ delayed exchange.
   - Store job IDs in Redis `reminders:appointment:{id}` with TTL = `slot_time + 1h`.
2. On cancellation/swap: call `ReminderSchedulerService.CancelJobsAsync(appointmentId)` → remove Redis keys + publish tombstone message.
3. `EmailReminderWorker`:
   - Consume from delayed exchange; check if appointment still active (not cancelled); skip if cancelled.
   - Render Razor template with `{clinicName, slotTime, rescheduleUrl, cancelUrl}`.
   - 24h template adds `{{preVisitInstructions}}` section.
   - Send via `SendGridClient.SendEmailAsync`; log delivery status.
4. `POST /webhooks/sendgrid` endpoint: receives bounce/spam events; logs to `AuditLog`; sets `appointment.email_bounce=true`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Services/ReminderSchedulerService.cs` | Schedule + cancel reminder jobs |
| CREATE | `server/PropelIQ.Api/Workers/EmailReminderWorker.cs` | SendGrid dispatch worker |
| CREATE | `server/PropelIQ.Api/Templates/Email/reminder_48h.html` | 48h email template |
| CREATE | `server/PropelIQ.Api/Templates/Email/reminder_24h.html` | 24h email with pre-visit section |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Appointment created → 2 Redis job IDs stored; 2 RabbitMQ messages published with correct `scheduledAt`
- T-48h job fires → HTML email dispatched via SendGrid with reschedule/cancel links
- Cancellation → Redis keys cleared; worker skips stale job
- Swap → old jobs cancelled; new T-48h/T-24h jobs scheduled for new `slot_time`

## Implementation Checklist
- [ ] Implement `ReminderSchedulerService` publishing T-48h and T-24h jobs with Redis job registry
- [ ] Implement `EmailReminderWorker` consuming delayed queue
- [ ] Render 48h and 24h Razor HTML email templates
- [ ] Dispatch via SendGrid v3; log send outcome
- [ ] Cancel jobs on appointment cancellation or slot swap
- [ ] Add `POST /webhooks/sendgrid` bounce handler
