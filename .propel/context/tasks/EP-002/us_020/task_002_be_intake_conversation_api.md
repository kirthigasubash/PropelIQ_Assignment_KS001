# Task - TASK_002

## Requirement Reference
- **User Story**: US_020 — Multi-turn AI Intake Conversation Flow
- **Story Location**: `.propel/context/tasks/EP-002/us_020/us_020.md`
- **Acceptance Criteria**:
  - AC-1–AC-5: Conversation turn processing, context carry-forward, PII redaction before LLM call, <10s p95 latency.
- **Edge Cases**:
  - Duplicate info: LLM instructed to skip duplicates.
  - Non-English: fallback reply to English/switch-form instruction.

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
| AI | Azure OpenAI | GPT-4 Turbo |
| Cache | Redis (Upstash) | 7.0+ |
| AI/ML | Azure OpenAI | GPT-4 Turbo |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-001, AIR-002, AIR-S01 |
| **AI Pattern** | Conversational Interface |
| **Prompt Template Path** | `server/PropelIQ.Api/Prompts/intake/conversation_turn.txt` |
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
Implement `POST /api/intake/sessions/{id}/messages` that accepts a patient message, loads conversation context from Redis, applies PII redaction via `PiiRedactionService`, constructs the LLM prompt from `conversation_turn.txt` template with conversation history, calls Azure OpenAI with ≤4000 token budget, extracts structured data from the response, computes confidence score, updates session state in Redis (TTL refresh), and returns the AI response with extracted fields and confidence score.

## Dependent Tasks
- `EP-002/us_019/task_002_be_intake_session_api.md` — Session must exist in Redis before messages accepted.
- `EP-008-I/us_051/task_001_be_pii_redaction_service.md` — PII redaction service required (AIR-S01).

## Impacted Components
- `server/PropelIQ.Api/Controllers/IntakeController.cs`
- `server/PropelIQ.Api/Services/ConversationService.cs`
- `server/PropelIQ.Api/Prompts/intake/conversation_turn.txt`

## Implementation Plan
1. Create `ConversationTurnRequestDto.cs`: `SessionId (Guid)`, `PatientMessage (string, max 2000)`.
2. Create `ConversationService.ProcessTurnAsync(sessionId, patientMessage)`: loads session from Redis; calls `PiiRedactionService.Redact(patientMessage)`; builds prompt from `conversation_turn.txt` template (system prompt + conversation history + current message); calls `AzureOpenAiClient.GetChatCompletionAsync` with `max_tokens = 4000`; parses response to extract `{answer, extractedFields, confidenceScore, turnComplete}`; updates session in Redis; if `turnCount >= 7` or `isComplete = true`, sets `session.status = 'pendingReview'`.
3. Create `POST /api/intake/sessions/{id}/messages` in `IntakeController`: validates session exists; delegates to `ConversationService`; returns `{aiMessage, extractedData, confidenceScore, turnComplete, isSessionComplete}`.
4. Create `conversation_turn.txt` prompt template: system role describing intake assistant function, required fields list, max 7 turns instruction, PII-free enforcement note, JSON output schema for extracted fields.
5. Implement circuit breaker: after 3 consecutive Azure OpenAI failures, return `{available: false}` and recommend manual form (AIR-O02).

## Current Project State
```
server/PropelIQ.Api/
├── Controllers/IntakeController.cs (GET ai-status, POST sessions)
├── Services/IntakeSessionService.cs, AiStatusService.cs
└── Prompts/intake/opening_message.txt
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/Controllers/IntakeController.cs` | Add POST /messages action |
| CREATE | `server/PropelIQ.Api/Services/ConversationService.cs` | Multi-turn conversation orchestrator |
| CREATE | `server/PropelIQ.Api/Prompts/intake/conversation_turn.txt` | Conversation turn prompt template |
| CREATE | `server/PropelIQ.Api/DTOs/ConversationTurnRequestDto.cs` | Request DTO |
| CREATE | `server/PropelIQ.Api/DTOs/ConversationTurnResponseDto.cs` | Response DTO with AI message + extracted data |

## External References
- [Azure OpenAI Chat Completions .NET SDK](https://learn.microsoft.com/en-us/azure/ai-services/openai/chatgpt-quickstart?tabs=csharp)
- [Azure OpenAI Token Budget Management](https://learn.microsoft.com/en-us/azure/ai-services/openai/concepts/tokens)
- [Circuit Breaker Pattern .NET (Polly)](https://www.pollydocs.org/strategies/circuit-breaker.html)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] POST patient message → AI response returned in <10 seconds
- [ ] PII patterns stripped from message before Azure OpenAI call (log shows redacted version)
- [ ] Session state in Redis updated with `turnCount++` and extracted fields after each turn
- [ ] After 7 turns, `isSessionComplete = true` returned
- [ ] Circuit breaker: 3 consecutive OpenAI failures → `{available: false}` response

## Implementation Checklist
- [ ] Create `ConversationTurnRequestDto` and `ConversationTurnResponseDto`
- [ ] Create `conversation_turn.txt` prompt with JSON output schema
- [ ] Create `ConversationService.ProcessTurnAsync` with PII redaction + OpenAI call
- [ ] Add 4000-token budget enforcement (AIR-O01)
- [ ] Implement circuit breaker after 3 consecutive failures (AIR-O02)
- [ ] Add `POST /api/intake/sessions/{id}/messages` to `IntakeController`
- [ ] Update Redis session state on each turn
- [ ] Verify no raw conversation stored in any log
