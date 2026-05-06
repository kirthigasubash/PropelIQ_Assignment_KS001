# Task - TASK_003

## Requirement Reference
- **User Story**: US_020 — Multi-turn AI Intake Conversation Flow
- **Story Location**: `.propel/context/tasks/EP-002/us_020/us_020.md`
- **Acceptance Criteria**:
  - AC-1: AI dynamically asks follow-ups from the required field set.
  - AC-2: Max 7 turns; extracts chief complaint, duration, meds, allergies, history.
  - AC-3: Ambiguous input → one clarifying question.
  - AC-5: PII redacted from prompt; raw responses not logged.
- **Edge Cases**:
  - Duplicate fields: LLM skips; session state deduplicated.
  - Non-English: boundary instruction in system prompt.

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
| AI/ML | Azure OpenAI | GPT-4 Turbo |
| AI Framework | LangChain (optional, via Python sidecar) | 0.1.0+ |
| Schema Validator | Pydantic | Latest |
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-001, AIR-002, AIR-S01, AIR-S02, AIR-O01 |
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
Design and implement the AI conversation prompt engineering layer for the medical intake assistant. Creates versioned prompt templates for system role definition, conversation turn logic, field extraction output schema, and language boundary guardrail. Implements Pydantic output schema validation (via Python sidecar or .NET JSON schema validation). Logs only sanitized prompt hashes (AIR-S02). Enforces 4000-token budget (AIR-O01).

## Dependent Tasks
- `EP-002/us_020/task_002_be_intake_conversation_api.md` — Conversation API must exist to consume these prompts.
- `EP-008-I/us_051/task_001_be_pii_redaction_service.md` — PII guardrail must be implemented.

## Impacted Components
- `server/PropelIQ.Api/Prompts/intake/system_role.txt`
- `server/PropelIQ.Api/Prompts/intake/conversation_turn.txt`
- `server/PropelIQ.Api/Config/AiGuardrails.cs`
- `server/PropelIQ.Api/Services/AiAuditLogger.cs`

## Implementation Plan
1. Create `system_role.txt` prompt: defines assistant as "medical intake helper"; lists 5 required fields to collect; enforces max 7 turns; instructs ambiguity handling (one clarifying question); instructs English-only boundary; instructs PII avoidance instruction for model.
2. Create `conversation_turn.txt` prompt: embeds `{{conversation_history}}`, `{{collected_fields}}`, `{{patient_message}}`; instructs model to output JSON: `{answer: string, extractedField: {name, value}, confidence: float, isFinalTurn: bool}`.
3. Create `output_schema.json`: JSON Schema for extracted field validation; required properties: `answer (string)`, `confidence (0.0–1.0)`, `extractedField ({name: enum, value: string})`; used for schema validation post-response.
4. Create `AiGuardrails.cs`: token budget enforcement (`MaxTokens = 4000`); log sanitization (hash prompt with SHA-256, log hash only per AIR-S02); output schema validation against `output_schema.json`.
5. Create `AiAuditLogger.cs`: logs `{model, promptHash, responseHash, userId, timestamp}` per AIR-S04; uses `ILogger` structured logging to Application Insights.
6. Implement prompt versioning: prompts stored with version suffix (`system_role_v1.txt`); `AiGuardrails.cs` reads version from config for easy rollback.

## Current Project State
```
server/PropelIQ.Api/
├── Prompts/intake/opening_message.txt, conversation_turn.txt (stub)
└── Services/ConversationService.cs
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Prompts/intake/system_role_v1.txt` | System role prompt with field requirements |
| MODIFY | `server/PropelIQ.Api/Prompts/intake/conversation_turn.txt` | Full turn template with JSON output schema instruction |
| CREATE | `server/PropelIQ.Api/Prompts/intake/output_schema.json` | JSON Schema for AI extraction output validation |
| CREATE | `server/PropelIQ.Api/Config/AiGuardrails.cs` | Token budget + output validation + prompt versioning |
| CREATE | `server/PropelIQ.Api/Services/AiAuditLogger.cs` | SHA-256 hash-based prompt/response audit logging |

## External References
- [Azure OpenAI Chat Completion Request Parameters](https://learn.microsoft.com/en-us/azure/ai-services/openai/reference#chat-completions)
- [JSON Schema Validation (.NET Newtonsoft Schema)](https://www.newtonsoft.com/jsonschema)
- [Prompt Engineering for Medical Intake](https://openai.com/research/gpt-4)
- [AIR-O01: Token Budget (4000 tokens)](../../../docs/design.md#ai-operational-requirements)
- [AIR-S02: No raw PII in logs](../../../docs/design.md#ai-safety-requirements)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] System role prompt correctly defines all 5 required fields and 7-turn limit
- [ ] AI responses conform to `output_schema.json`; non-conforming responses rejected with fallback
- [ ] Ambiguous patient input triggers single clarifying question in response
- [ ] English-only boundary: non-English input → AI politely declines + switch-to-form offer
- [ ] Prompt logs contain only `promptHash` (SHA-256); no PII in audit logs
- [ ] 4000-token budget enforced (verify with Azure OpenAI usage tracking)

## Implementation Checklist
- [ ] Write `system_role_v1.txt` with all required intake fields + max-turn instruction
- [ ] Write complete `conversation_turn.txt` with `{{conversation_history}}` + JSON output instruction
- [ ] Create `output_schema.json` for structural validation
- [ ] Implement `AiGuardrails.cs`: validate output schema, enforce 4000-token max, prompt-version config
- [ ] Implement `AiAuditLogger.cs` with SHA-256 prompt/response hashing
- [ ] **[AI Tasks - MANDATORY]** Validate guardrails for input sanitization and output validation
- [ ] **[AI Tasks - MANDATORY]** Verify no PII in audit logs
- [ ] **[AI Tasks - MANDATORY]** Verify token budget enforcement
