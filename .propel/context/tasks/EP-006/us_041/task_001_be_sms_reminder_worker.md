# Task - TASK_001

## Requirement Reference
- **User Story**: US_041 — SMS Appointment Reminder Dispatch
- **Story Location**: `.propel/context/tasks/EP-006/us_041/us_041.md`
- **Acceptance Criteria**:
  - AC-1: SMS sent within 5 min via Twilio: "Reminder: Your appt at [Clinic] is on [Date] at [Time]. Reply STOP to unsubscribe."
  - AC-2: `sms_opted_out = true` → no SMS; email-only channel used.
  - AC-3: Delivery failure → logged with error code; "SMS failed" flag on appointment.
  - AC-4: Appointment cancelled → SMS jobs removed from queue.
  - AC-5: Slot swap confirmation SMS sent immediately.
- **Edge Cases**:
  - Invalid phone → error logged; appointment flagged; email reminder still sent.
  - Reply START → re-subscribe; `sms_opted_out` flag cleared via webhook.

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
| SMS | Twilio | latest SDK |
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
Extend `ReminderSchedulerService` (us_040) to also enqueue SMS reminder jobs. Create `SmsReminderWorker` that checks `Patient.sms_opted_out` before calling Twilio. Handle Twilio STOP/START webhooks to update opt-out flag. Send immediate slot-swap confirmation SMS outside the scheduled reminder flow.

## Dependent Tasks
- `EP-006/us_040/task_001_be_email_reminder_worker.md` — Shared `ReminderSchedulerService`; SMS jobs use same queue infrastructure.

## Impacted Components
- `server/PropelIQ.Api/Workers/SmsReminderWorker.cs` — new
- `server/PropelIQ.Api/Services/TwilioSmsService.cs` — new

## Implementation Plan
1. Extend `ReminderSchedulerService`: alongside email jobs, publish `ReminderJobMessage(type=sms, ...)` for T-48h and T-24h.
2. `TwilioSmsService.SendAsync(phone, message)`:
   - Check `patient.sms_opted_out`; skip + log if true.
   - Call `MessageResource.CreateAsync()` with Twilio credentials from IConfiguration.
   - On Twilio error → log `{errorCode, errorMessage}`; set `Appointment.SmsFailed = true`.
3. `SmsReminderWorker`: consume `type=sms` jobs; check opt-out at dispatch time (not schedule time); call `TwilioSmsService`.
4. Slot swap: outside scheduled queue, call `TwilioSmsService.SendAsync` immediately with confirmation message.
5. `POST /webhooks/twilio/status`: Twilio status callback — on `STOP` → `sms_opted_out=true`; on `START` → `sms_opted_out=false`.
6. Validate Twilio webhook signature with `RequestValidator` to prevent spoofed callbacks.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Workers/SmsReminderWorker.cs` | Twilio SMS dispatch worker |
| CREATE | `server/PropelIQ.Api/Services/TwilioSmsService.cs` | Twilio SDK wrapper |
| MODIFY | `server/PropelIQ.Api/Services/ReminderSchedulerService.cs` | Add SMS job publication |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- T-48h job fires → SMS sent to patient phone
- `sms_opted_out=true` → no SMS; email reminder still sent
- Twilio STOP webhook → `sms_opted_out` set to true in DB
- Invalid phone → `Appointment.SmsFailed=true`; appointment flagged in dashboard
- Twilio webhook signature validation prevents spoofed STOP calls

## Implementation Checklist
- [ ] Create `TwilioSmsService` with opt-out check before sending
- [ ] Create `SmsReminderWorker` consuming SMS reminder queue
- [ ] Extend `ReminderSchedulerService` to publish SMS jobs
- [ ] Send immediate confirmation SMS on slot swap
- [ ] Add `POST /webhooks/twilio/status` with signature validation
- [ ] Handle STOP and START webhooks to update `sms_opted_out`
