# Task - TASK_001

## Requirement Reference
- **User Story**: US_061 — AI Token Budget Enforcement & Circuit Breaker
- **Story Location**: `.propel/context/tasks/EP-009/us_061/us_061.md`
- **Acceptance Criteria**:
  - AC-1: Combined input+output capped at 4,000 tokens; large docs → chunked inference + merged results.
  - AC-2: Circuit breaker opens after 3 consecutive failures within 60s; HTTP 503 returned immediately.
  - AC-3: Fallback job queued when breaker is open; processing resumes automatically on close.
  - AC-4: Half-open probe fires after 5 min; success → closed; failure → open restarted.
  - AC-5: AppInsights event `AI_CircuitBreaker_StateChange` emitted on every state transition.
  - AC-6: tiktoken local counting (<10ms) — no API call.
- **Edge Cases**:
  - Token count overhead must not add >10ms to request.
  - If entire document exceeds budget after chunking — skip and log with alert.
  - State stored in Redis to survive app restarts.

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
| AI Service | Python (FastAPI/worker) | 3.11+ |
| Token Counting | tiktoken | latest |
| Circuit Breaker | Polly (BE .NET) + custom Python | Polly 8+ |
| Cache | Redis 7.0+ (Upstash) | StackExchange.Redis 2.7+ |
| Observability | Azure Application Insights | latest |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-T01 (token limit 4,000), AIR-F01 (circuit breaker fallback), AIR-O01 (AppInsights telemetry) |
| **AI Pattern** | Circuit Breaker + Token Budget Guard |
| **Prompt Template Path** | `ai_service/prompts/` (all prompt templates) |
| **Guardrails Config** | Fail-fast at 4,000 tokens; no partial prompt execution |
| **Model Provider** | Azure OpenAI GPT-4 Turbo |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Implement two cross-cutting AI reliability mechanisms:
1. **Token budget guard** using `tiktoken` that caps combined input+output at 4,000 tokens, splitting large payloads into chunks and merging results.
2. **Circuit breaker** that tracks GPT-4 consecutive failures, opens on 3 within 60s, queues fallback jobs, probes after 5 min, and emits AppInsights state-change events.

## Dependent Tasks
- `EP-002/us_021/task_001_be_ai_confidence_fallback.md` — FallbackWorker pattern to be reused for queued fallback jobs.
- `EP-DATA/us_011/task_001_db_pgvector_redis_config.md` — Redis used for circuit breaker state storage.

## Impacted Components
- `ai_service/utils/token_budget.py` — new token counter and chunk splitter
- `ai_service/utils/circuit_breaker.py` — new circuit breaker state machine
- `server/PropelIQ.Api/Services/AiGatewayService.cs` — MODIFY to call circuit breaker before forwarding to AI service

## Implementation Plan
1. **`ai_service/utils/token_budget.py`**:
   - `count_tokens(text: str, model: str = "gpt-4") -> int` using `tiktoken.encoding_for_model`.
   - `enforce_budget(messages: list[dict], max_tokens: int = 4000) -> list[dict]`: returns truncated or chunked messages; raises `TokenBudgetExceeded` if single chunk still exceeds limit.
   - `chunk_document(text: str, max_chunk_tokens: int = 3500) -> list[str]`: splits by token boundary with 50-token overlap.
2. **`ai_service/utils/circuit_breaker.py`**:
   - `CircuitBreakerState`: `CLOSED` / `OPEN` / `HALF_OPEN` stored in Redis key `"ai:circuit_breaker:state"`.
   - `AiCircuitBreaker.call(func)`: checks state before invocation; raises `CircuitOpenError` (→ HTTP 503) if OPEN.
   - Failure counter `"ai:circuit_breaker:failures"` with 60s TTL; increments on exception; open on ≥3.
   - Half-open timer `"ai:circuit_breaker:half_open_at"` set to `now + 300s` on open.
   - State transition emits `track_event("AI_CircuitBreaker_StateChange", {"from_state": ..., "to_state": ..., "reason": ...})` via AppInsights.
3. **`server/PropelIQ.Api/Services/AiGatewayService.cs`**:
   - Add Polly `CircuitBreakerPolicy` wrapping HTTP calls to AI service (3 exceptions / 60s → open; 5-min break duration).
   - On `BrokenCircuitException` → enqueue `AiFallbackJob` to `fallback_processing` queue + return 503.
4. **Token overhead validation**: unit test asserts `count_tokens(large_text)` completes in <10ms.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `ai_service/utils/token_budget.py` | Token counting + chunk splitter |
| CREATE | `ai_service/utils/circuit_breaker.py` | Circuit breaker state machine (Redis-backed) |
| MODIFY | `server/PropelIQ.Api/Services/AiGatewayService.cs` | Add Polly circuit breaker + 503 + fallback job enqueue |

## Build Commands
```bash
# Python AI service
pip install tiktoken
python -m pytest ai_service/tests/test_token_budget.py -v

# .NET
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Send >4,000-token document → response uses merged chunked result; no token limit error to caller.
- Simulate 3 OpenAI exceptions within 60s → next call returns 503 within 100ms; fallback job enqueued.
- Wait 5 min → probe fires; success → subsequent calls succeed normally.
- AppInsights receives `AI_CircuitBreaker_StateChange` event on each CLOSED→OPEN and OPEN→CLOSED transition.

## Implementation Checklist
- [ ] Implement `count_tokens` with tiktoken; assert <10ms in test
- [ ] Implement `chunk_document` with 3,500-token max and 50-token overlap
- [ ] Implement Redis-backed `AiCircuitBreaker` with CLOSED/OPEN/HALF_OPEN states
- [ ] Emit `AI_CircuitBreaker_StateChange` AppInsights event on every transition
- [ ] Add Polly `CircuitBreakerPolicy` to `AiGatewayService` (.NET)
- [ ] Enqueue `AiFallbackJob` on open circuit; return HTTP 503
- [ ] Verify 5-min half-open probe logic with Redis TTL
