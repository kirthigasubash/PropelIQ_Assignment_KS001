# Task - TASK_001

## Requirement Reference
- **User Story**: US_017 — PDF Appointment Confirmation via Email
- **Story Location**: `.propel/context/tasks/EP-001/us_017/us_017.md`
- **Acceptance Criteria**:
  - AC-1: PDF generation job enqueued immediately after HTTP 201 booking; completed within 10 seconds.
  - AC-2: Patient inbox receives email via SendGrid within 2 minutes; subject "Appointment Confirmed – [date/time]"; PDF attached.
  - AC-3: PDF contains clinic name, patient name, appointment date/time, location/instructions, reference number.
  - AC-4: Slot swap triggers updated PDF re-send with "Updated Appointment" subject and new time.
  - AC-5: Email delivery failure logged in Application Insights and flagged in audit log; no retry storms.
- **Edge Cases**:
  - PDF generation fails: appointment still created; retry up to 3 times with exponential back-off; alert after 3 failures.
  - Missing patient email: PDF skipped; staff dashboard flags appointment as "Confirmation pending – missing email".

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
| PDF Generation | QuestPDF | 2024.x |
| Email Service | SendGrid API | v3 |
| Message Queue | RabbitMQ | Latest |
| Monitoring | Application Insights | Latest |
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
Implement the PDF confirmation email pipeline as a RabbitMQ consumer worker. Consumes `AppointmentCreatedEvent` and `SlotSwappedEvent` messages, generates a PDF (clinic name, patient name, appointment time, instructions, reference number) using QuestPDF, and dispatches via SendGrid API v3. Implements 3-attempt exponential back-off retry (2s, 4s, 8s) on failure; logs delivery failures and service errors to Application Insights; tracks missing-email cases for staff dashboard.

## Dependent Tasks
- `EP-001/us_015/task_002_be_booking_api.md` — `AppointmentCreatedEvent` must be published.
- `EP-TECH/us_006/task_001_be_monitoring_serilog.md` — Application Insights logging plumbing.

## Impacted Components
- `server/PropelIQ.Api/Workers/PdfConfirmationWorker.cs`
- `server/PropelIQ.Api/Services/PdfGenerationService.cs`
- `server/PropelIQ.Api/Services/EmailDispatchService.cs`

## Implementation Plan
1. Add NuGet packages: `QuestPDF`, `SendGrid`.
2. Create `PdfGenerationService.GenerateConfirmationPdfAsync(AppointmentDto appointment): Task<byte[]>`: uses QuestPDF fluent API to build a document with clinic name (from config), patient name, appointment date/time, reference number (appointment ID last 8 chars), and instructions section; returns PDF bytes.
3. Create `EmailDispatchService.SendAppointmentConfirmationAsync(string toEmail, string subject, byte[] pdfBytes)`: uses SendGrid API v3 `SendEmailAsync`; attaches PDF bytes as Base64; logs success/failure to Application Insights; on non-transient failure (4xx), writes to audit log.
4. Create `PdfConfirmationWorker.cs`: subscribes to `appointment.confirmation` RabbitMQ queue; handles both `AppointmentCreatedEvent` (subject = "Appointment Confirmed – {date}") and `SlotSwappedEvent` (subject = "Updated Appointment – {date}"); fetches full appointment from DB; checks for patient email — if null, flags appointment `confirmation_pending = true`; retries up to 3 times with exponential back-off (2s, 4s, 8s) on transient errors; dead-letters after 3 failures and fires `Critical` alert.
5. Register `PdfConfirmationWorker` as hosted service.

## Current Project State
```
server/PropelIQ.Api/
├── Workers/SlotSwapWorker.cs, DatabaseBackupWorker.cs
├── Services/BookingService.cs
├── Messaging/Events/AppointmentCreatedEvent.cs, SlotSwappedEvent.cs
└── Program.cs
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Workers/PdfConfirmationWorker.cs` | RabbitMQ consumer for PDF gen + SendGrid dispatch |
| CREATE | `server/PropelIQ.Api/Services/PdfGenerationService.cs` | QuestPDF appointment confirmation document builder |
| CREATE | `server/PropelIQ.Api/Services/EmailDispatchService.cs` | SendGrid API v3 wrapper with retry and audit logging |
| MODIFY | `server/PropelIQ.Api/PropelIQ.Api.csproj` | Add QuestPDF + SendGrid NuGet packages |
| MODIFY | `server/PropelIQ.Api/Program.cs` | Register PdfConfirmationWorker |

## External References
- [QuestPDF Fluent API Docs](https://www.questpdf.com/documentation/getting-started.html)
- [SendGrid .NET SDK v3](https://github.com/sendgrid/sendgrid-csharp#readme)
- [SendGrid Email Attachments](https://docs.sendgrid.com/api-reference/mail-send/mail-send#request-body)
- [RabbitMQ Dead Letter Exchanges](https://www.rabbitmq.com/dlx.html)

## Build Commands
```bash
dotnet add server/PropelIQ.Api package QuestPDF
dotnet add server/PropelIQ.Api package SendGrid
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] Create a booking → PDF generation job enqueued and completed within 10 seconds
- [ ] Patient email receives SendGrid message with PDF attachment within 2 minutes
- [ ] PDF contains all required fields (clinic name, patient name, date/time, reference number)
- [ ] Slot swap → re-send triggered with "Updated Appointment" subject and new time in PDF
- [ ] Simulate SendGrid 500 error → 3 retries with back-off; after failures, `Critical` alert in Application Insights
- [ ] Patient with no email → `confirmation_pending` flag set on appointment; no error thrown

## Implementation Checklist
- [ ] Add QuestPDF and SendGrid NuGet packages
- [ ] Create `PdfGenerationService` with QuestPDF appointment document template
- [ ] Create `EmailDispatchService` with SendGrid API v3 + Application Insights logging
- [ ] Create `PdfConfirmationWorker` consuming `appointment.confirmation` queue
- [ ] Handle `AppointmentCreatedEvent` and `SlotSwappedEvent` with correct subjects
- [ ] Implement 3-attempt exponential back-off (2s, 4s, 8s) retry
- [ ] Handle missing patient email: set `confirmation_pending` flag, skip PDF
- [ ] Register worker in `Program.cs`
- [ ] Test end-to-end: booking → queue → PDF generated → email delivered
