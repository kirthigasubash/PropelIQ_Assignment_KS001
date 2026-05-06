# Task - TASK_001

## Requirement Reference
- **User Story**: US_043 — Outlook Calendar Appointment Sync
- **Story Location**: `.propel/context/tasks/EP-006/us_043/us_043.md`
- **Acceptance Criteria**:
  - AC-1: Booking → Outlook event created within 60s via Microsoft Graph API.
  - AC-2: Slot swap → `PATCH /me/events/{eventId}` with new time; no duplicate.
  - AC-3: Cancellation → `DELETE /me/events/{eventId}` within 60s.
  - AC-4: Not connected → "Add to Outlook" button → MSAL consent flow.
  - AC-5: Access token expired → silent refresh via stored refresh token.
- **Edge Cases**:
  - Graph API unavailable → queue + retry; patient sees "Calendar sync pending".
  - Both Google and Outlook connected → both synced independently; `google_event_id` + `outlook_event_id` on `Appointment`.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | N/A |
| **Wireframe Path/URL** | N/A |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| External API | Microsoft Graph API | v1.0 |
| Auth | MSAL.NET | latest |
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
Implement `OutlookCalendarService` using Microsoft Graph SDK. MSAL.NET handles OAuth2 authorization code flow; refresh token stored AES-256 encrypted. Extends the same `CalendarSyncWorker` from us_042 to route Outlook sync alongside Google. FE renders "Add to Outlook" button. Calendar sync pending state stored in Redis with a UI poll until confirmed.

## Dependent Tasks
- `EP-006/us_042/task_001_be_google_calendar_sync.md` — `CalendarSyncWorker` extended to handle both providers.

## Impacted Components
- `server/PropelIQ.Api/Services/OutlookCalendarService.cs` — new
- `server/PropelIQ.Api/Workers/CalendarSyncWorker.cs` — MODIFY to add Outlook routing
- `client/src/components/appointments/AddToCalendarButton.tsx` — MODIFY to add Outlook option

## Implementation Plan
1. OAuth flow:
   - `GET /api/calendar/microsoft/connect` → MSAL `AuthorizationCodeProvider`; scopes `Calendars.ReadWrite`.
   - `GET /api/calendar/microsoft/callback?code=` → exchange for tokens; store refresh token AES-256 encrypted in `Patient.microsoft_refresh_token`.
2. `OutlookCalendarService.CreateEventAsync(appointment)`:
   - Instantiate `GraphServiceClient` with `DelegateAuthenticationProvider` using stored token + silent refresh.
   - Call `graphClient.Me.Events.Request().AddAsync(calendarEvent)`.
   - Store returned `event.Id` as `Appointment.outlook_event_id`.
3. `PatchEventAsync` → `graphClient.Me.Events[eventId].Request().UpdateAsync(updatedEvent)`.
4. `DeleteEventAsync` → `graphClient.Me.Events[eventId].Request().DeleteAsync()`.
5. Extend `CalendarSyncWorker`: for each event, run Google path (if `google_event_id` or token exists) AND Outlook path (if `outlook_event_id` or token exists) in parallel.
6. Graph API unavailable: catch `ServiceException`; set `Appointment.OutlookSyncPending=true`; retry via worker queue; FE polls `GET /api/appointments/{id}/calendar-status`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Services/OutlookCalendarService.cs` | Microsoft Graph Calendar CRUD |
| MODIFY | `server/PropelIQ.Api/Workers/CalendarSyncWorker.cs` | Add Outlook routing alongside Google |
| MODIFY | `client/src/components/appointments/AddToCalendarButton.tsx` | Add "Add to Outlook" option |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Connected Microsoft patient books → Outlook event created; `outlook_event_id` stored
- Slot swap → Outlook event patched; `outlook_event_id` unchanged
- Graph API unavailable → `OutlookSyncPending=true`; FE shows "sync pending"
- Both Google+Outlook connected → both events created independently

## Implementation Checklist
- [ ] Implement MSAL OAuth2 connect + callback with AES-256 refresh token storage
- [ ] Implement `OutlookCalendarService` with create/patch/delete via Graph SDK
- [ ] Silent token refresh via MSAL `DelegateAuthenticationProvider`
- [ ] Extend `CalendarSyncWorker` to route both Google and Outlook concurrently
- [ ] Add "Add to Outlook" option to `AddToCalendarButton` component
- [ ] Add `OutlookSyncPending` flag and FE polling endpoint
