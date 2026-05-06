# Task - TASK_002

## Requirement Reference
- **User Story**: US_019 — Launch AI Conversational Intake
- **Story Location**: `.propel/context/tasks/EP-002/us_019/us_019.md`
- **Acceptance Criteria**:
  - AC-2: AI service responds with opening message within 3 seconds of session start.
  - AC-5: Incomplete session state is restorable on page refresh.
- **Edge Cases**:
  - Azure OpenAI unavailable: `GET /api/intake/ai-status` returns `{available: false}`.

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
| AI | Azure OpenAI (health probe) | GPT-4 Turbo |
| Cache | Redis (Upstash) | 7.0+ |
| AI/ML | Azure OpenAI | GPT-4 Turbo |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-001 |
| **AI Pattern** | Conversational Interface |
| **Prompt Template Path** | `server/PropelIQ.Api/Prompts/intake/` |
| **Guardrails Config** | `server/PropelIQ.Api/Config/AiGuardrails.cs` |
| **Model Provider** | Azure OpenAI |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Implement two backend endpoints: (1) `GET /api/intake/ai-status` — lightweight probe of Azure OpenAI availability cached in Redis for 60 seconds. (2) `POST /api/intake/sessions` — creates a new intake session, stores partial session state in Redis (TTL: 15 minutes), returns `sessionId` and the AI opening message pre-generated from a fixed template. Session state persists for "Continue" restoration.

## Dependent Tasks
- `EP-DATA/us_011/task_001_db_pgvector_redis_config.md` — Redis configured.

## Impacted Components
- `server/PropelIQ.Api/Controllers/IntakeController.cs`
- `server/PropelIQ.Api/Services/IntakeSessionService.cs`
- `server/PropelIQ.Api/Services/AiStatusService.cs`

## Implementation Plan
1. Create `AiStatusService.CheckAvailabilityAsync()`: pings Azure OpenAI with a minimal test completion request (max 5 tokens); result cached in Redis `ai:status` for 60 seconds; returns `bool`.
2. Create `GET /api/intake/ai-status` in `IntakeController`: returns `{"available": bool}` from `AiStatusService`; catches all exceptions and returns `{"available": false}` to prevent FE breakage.
3. Create `IntakeSessionService.CreateSessionAsync(patientId)`: generates `sessionId (Guid)`; constructs initial session state `{turnCount:0, extractedData:{}, confidenceScore:1.0}`; stores in Redis key `intake:session:{sessionId}` with 15-minute TTL; returns `sessionId` + opening message string.
4. Create `POST /api/intake/sessions` in `IntakeController`: returns 201 with `{sessionId, openingMessage}`.
5. Add Redis key-refresh logic: each subsequent API call refreshes the 15-minute TTL to extend active sessions.

## Current Project State
```
server/PropelIQ.Api/
├── Controllers/AppointmentsController.cs, WaitlistController.cs
└── Services/BookingService.cs, CancellationService.cs
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Controllers/IntakeController.cs` | /api/intake/ai-status + /api/intake/sessions |
| CREATE | `server/PropelIQ.Api/Services/AiStatusService.cs` | Azure OpenAI availability probe + Redis cache |
| CREATE | `server/PropelIQ.Api/Services/IntakeSessionService.cs` | Session create/restore with Redis |
| CREATE | `server/PropelIQ.Api/Prompts/intake/opening_message.txt` | Static opening message template |

## External References
- [Azure OpenAI .NET SDK](https://learn.microsoft.com/en-us/dotnet/api/overview/azure/ai.openai-readme)
- [StackExchange.Redis SetStringAsync TTL](https://stackexchange.github.io/StackExchange.Redis/Basics)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
# Test: curl http://localhost:5000/api/intake/ai-status
```

## Implementation Validation Strategy
- [ ] `GET /api/intake/ai-status` returns `{"available":true}` when OpenAI is reachable
- [ ] Returns `{"available":false}` when OpenAI is unreachable (disable key temporarily)
- [ ] `POST /api/intake/sessions` returns 201 with `sessionId` and opening message
- [ ] Redis key `intake:session:{sessionId}` exists with 15-minute TTL after session creation
- [ ] Opening message delivered within 3 seconds of session creation

## Implementation Checklist
- [ ] Create `AiStatusService` with Azure OpenAI probe + 60s Redis cache
- [ ] Create `GET /api/intake/ai-status` endpoint with exception-safe fallback
- [ ] Create `IntakeSessionService.CreateSessionAsync` with Redis TTL
- [ ] Create `POST /api/intake/sessions` endpoint returning 201
- [ ] Store opening message template in `Prompts/intake/opening_message.txt`
