# Task - TASK_001

## Requirement Reference
- **User Story**: US_042 — Google Calendar Appointment Sync
- **Story Location**: `.propel/context/tasks/EP-006/us_042/us_042.md`
- **Acceptance Criteria**:
  - AC-1: Booking → Google Calendar event created within 60s with title, date/time, clinic location.
  - AC-2: Slot swap → existing event updated; no duplicate.
  - AC-3: Cancellation → `DELETE /calendars/primary/events/{eventId}` within 60s.
  - AC-4: Not connected → "Add to Google Calendar" button → OAuth2 consent flow.
  - AC-5: Token expired → refresh via stored refresh token silently.
- **Edge Cases**:
  - API rate-limit → queue + exponential back-off; appointment confirmed to patient regardless.
  - Access revoked → auth error caught; patient prompted to re-connect.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-calendar-connect.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| External API | Google Calendar API | v3 |
| Auth | OAuth2 (Google) | latest |
| Messaging | RabbitMQ | latest |
| Frontend | React | 18.2+ |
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
Implement `GoogleCalendarService` (backend) that handles create/update/delete calendar events using Google Calendar API v3 via stored OAuth tokens. Tokens stored AES-256 encrypted in DB. Automatic token refresh via `Google.Apis.Auth` library. Events processed via `CalendarSyncWorker` consuming `AppointmentCreatedEvent`, `SlotSwappedEvent`, and `AppointmentCancelledEvent`. Frontend renders "Add to Google Calendar" button + OAuth redirect for unconnected patients.

## Dependent Tasks
- `EP-001/us_015/task_002_be_booking_api.md` — `AppointmentCreatedEvent` triggers calendar sync.

## Impacted Components
- `server/PropelIQ.Api/Services/GoogleCalendarService.cs` — new
- `server/PropelIQ.Api/Workers/CalendarSyncWorker.cs` — new
- `client/src/components/appointments/AddToCalendarButton.tsx` — new

## Implementation Plan
1. OAuth flow:
   - `GET /api/calendar/google/connect` → generate OAuth2 consent URL with `GoogleWebAuthorizationBroker`; scopes: `calendar.events`.
   - `GET /api/calendar/google/callback?code=` → exchange code for `{access_token, refresh_token}`; store refresh token AES-256 encrypted in `Patient.google_refresh_token`.
2. `GoogleCalendarService.CreateEventAsync(appointment)`:
   - Load + decrypt refresh token; use `Google.Apis.Auth` `UserCredential` with auto-refresh.
   - Call `CalendarService.Events.Insert(calendarEvent, "primary").ExecuteAsync()`.
   - Store `google_event_id` on `Appointment` entity.
3. `UpdateEventAsync` → `Events.Patch`; `DeleteEventAsync` → `Events.Delete`.
4. `CalendarSyncWorker`: subscribe to calendar-relevant events; route to appropriate method; exponential back-off on `GoogleApiException` (rate limit); max 5 retries.
5. FE: `AddToCalendarButton.tsx` — renders when `patient.googleConnected = false`; click → navigate to `/api/calendar/google/connect`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Services/GoogleCalendarService.cs` | Google Calendar CRUD |
| CREATE | `server/PropelIQ.Api/Workers/CalendarSyncWorker.cs` | Event-driven calendar sync |
| CREATE | `client/src/components/appointments/AddToCalendarButton.tsx` | Connect button for unlinked patients |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api ; npm run dev
```

## Implementation Validation Strategy
- Connected patient books → Google Calendar event created with correct title/time
- Slot swap → existing event updated; `google_event_id` unchanged
- Cancellation → event deleted from Google Calendar
- Token expired → silently refreshed; sync succeeds without user interaction
- Access revoked → 401 from Google caught; patient notified to re-connect

## Implementation Checklist
- [ ] Implement OAuth2 connect + callback endpoints with token storage (AES-256 encrypted)
- [ ] Implement `GoogleCalendarService` with create/update/delete via Google.Apis.Calendar
- [ ] Auto-refresh expired tokens via UserCredential
- [ ] Create `CalendarSyncWorker` with retry/back-off on rate limits
- [ ] Expose `AddToCalendarButton` FE component for unconnected patients
