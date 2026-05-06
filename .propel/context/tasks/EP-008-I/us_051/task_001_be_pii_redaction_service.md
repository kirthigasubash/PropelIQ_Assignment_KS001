# Task - TASK_001

## Requirement Reference
- **User Story**: US_051 — PII Redaction for AI Prompts
- **Story Location**: `.propel/context/tasks/EP-008-I/us_051/us_051.md`
- **Acceptance Criteria**:
  - AC-1: Names, SSNs, MRNs, phones, addresses replaced with `[PATIENT_NAME]`, `[SSN_REDACTED]`, etc.
  - AC-2: Only `prompt_hash` and `response_hash` (SHA-256) stored; no raw prompts in logs.
  - AC-3: SSN pattern detection <50ms overhead per prompt.
  - AC-4: 100% of 5 PII types redacted on validation set; zero false negatives.
  - AC-5: False positive rate on clinical text <1%.
- **Edge Cases**:
  - PII embedded in medical jargon → NLP NER for names; medications preserved.
  - Redaction removes critical context → completeness check triggers fallback + alert.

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
| AI/ML | Python / spaCy NER | latest |
| AI/ML | LangChain | 0.1.0+ |
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-S01 (PII redaction before invocation), AIR-S02 (no raw prompts in logs) |
| **AI Pattern** | Pre-processing middleware |
| **Prompt Template Path** | N/A |
| **Guardrails Config** | Completeness threshold = 80% non-whitespace remaining after redaction |
| **Model Provider** | N/A |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Build `PiiRedactionService` (Python, used by all AI workers) with two layers: (1) regex patterns for SSN, MRN, phone, and address; (2) spaCy `en_core_web_sm` NER for PERSON entity names. After redaction, compute SHA-256 hash of prompt and response for audit logging only. Completeness check: if >20% of original text was redacted → fallback path + alert. Called by all workers before any Azure OpenAI invocation.

## Dependent Tasks
- `EP-002/us_020/task_002_be_intake_conversation_api.md` — `PiiRedactionService` already stubbed.
- `EP-004/us_028/task_001_be_ocr_pipeline.md` — All document prompts pass through redaction.

## Impacted Components
- `ai_service/security/pii_redaction_service.py` — new (or extend existing stub)
- `ai_service/security/redaction_patterns.py` — regex patterns

## Implementation Plan
1. `redaction_patterns.py`: compile regex patterns: SSN `r'\b\d{3}-\d{2}-\d{4}\b'`; phone `r'\b\d{3}[-.]\d{3}[-.]\d{4}\b'`; MRN `r'\bMRN[:\s]?\d{6,10}\b'`; email `r'\b[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}\b'` (case-insensitive).
2. `PiiRedactionService.redact(text)`:
   - Apply each regex with `re.sub(pattern, '[TOKEN]', text, flags=re.IGNORECASE)`.
   - Run spaCy NLP; replace `PERSON` entities with `[PATIENT_NAME]`.
   - Completeness check: `(len(redacted) / len(original)) > 0.80`; if not → raise `PromptCompletenessError` → fallback path.
   - Return `(redacted_text, {prompt_hash: sha256(original_text).hexdigest()})`.
3. Timing target: compile regexes once at module load; per-prompt time ≤50ms measured by `time.perf_counter`.
4. `AiAuditLogger.log(prompt_hash, response_hash, model, tokens)` — called after LLM response; no raw content stored.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `ai_service/security/pii_redaction_service.py` | PII redaction with regex + NER |
| CREATE | `ai_service/security/redaction_patterns.py` | Compiled regex patterns |

## Build Commands
```bash
pip install spacy ; python -m spacy download en_core_web_sm
```

## Implementation Validation Strategy
- Text with SSN → `[SSN_REDACTED]` replaces SSN
- Text with "Patient John Smith" → `[PATIENT_NAME]` replaces "John Smith"; "metformin" preserved
- >20% of text redacted → `PromptCompletenessError` raised; fallback triggered
- SHA-256 hashes returned; no raw prompt reaches audit log

## Implementation Checklist
- [ ] Compile regex patterns for SSN, phone, MRN, email at module load
- [ ] Apply regex redaction with correct replacement tokens
- [ ] Load spaCy NER model once; replace PERSON entities with `[PATIENT_NAME]`
- [ ] Implement completeness check (>20% redaction → fallback alert)
- [ ] Return prompt hash for audit logger; never log raw prompt
- [ ] Measure per-prompt latency; ensure ≤50ms on target hardware
