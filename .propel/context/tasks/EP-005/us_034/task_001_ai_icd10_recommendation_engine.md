# Task - TASK_001

## Requirement Reference
- **User Story**: US_034 — ICD-10 Code Recommendation Engine
- **Story Location**: `.propel/context/tasks/EP-005/us_034/us_034.md`
- **Acceptance Criteria**:
  - AC-1: `POST /codes/recommend` → up to 5 ranked ICD-10 codes per condition with `ai_confidence_score ≥ 0.90`.
  - AC-2: Pydantic schema `{icd10_code, description, ai_confidence_score, source_document_id, page_number}`; retry once on non-conformance.
  - AC-3: Confidence 0.85–0.90 → flagged "Review Suggested".
  - AC-4: Confidence <0.85 → labelled "Low confidence – do not use without review".
- **Edge Cases**:
  - No conditions extracted → skip; return `"no_conditions_found"`.
  - LLM recommends code not in ICD-10 table → reject; prompt manual search.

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
| AI/ML | LangChain | 0.1.0+ |
| AI/ML | Azure OpenAI GPT-4 Turbo | API |
| Database | PostgreSQL | 15+ |
| Messaging | RabbitMQ | latest |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-007 (ICD-10 ≥90% confidence), AIR-Q04 (output schema validity ≥99%) |
| **AI Pattern** | LangChain tool-calling chain |
| **Prompt Template Path** | `ai_service/prompts/icd10_recommendation_v1.txt` |
| **Guardrails Config** | `Icd10OutputSchema` Pydantic; lookup table validation; max 1 retry |
| **Model Provider** | Azure OpenAI (GPT-4 Turbo) |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Build `Icd10RecommendationChain` using LangChain tool-calling. For each extracted condition, call GPT-4 Turbo with `icd10_recommendation_v1.txt` prompt that requires the model to use an `icd10_lookup` tool. The tool validates the returned code against a seeded `medical_codes` table. Validate final output against `Icd10OutputSchema`. Store recommendations in `medical_codes` with `staff_verified = false` and the appropriate confidence tier flag. Publish `CodesReadyEvent`.

## Dependent Tasks
- `EP-004/us_031/task_001_ai_medication_extraction.md` — Conditions in `extracted_data`.
- `EP-DATA/us_010/task_001_db_medcode_audit_conflict_schema.md` — `MedicalCode` entity.

## Impacted Components
- `ai_service/chains/icd10_recommendation_chain.py` — new
- `ai_service/prompts/icd10_recommendation_v1.txt` — new
- `ai_service/schemas/icd10_output_schema.py` — Pydantic schema

## Implementation Plan
1. Create `Icd10RecommendationChain` with LangChain `create_openai_tools_agent`.
2. Define `icd10_lookup` tool: queries `medical_codes WHERE code_type='ICD10' AND code LIKE {prefix}%`; returns `{code, description}` list.
3. Prompt: `icd10_recommendation_v1.txt` — instructs model to use `icd10_lookup` before emitting any code; forbids fabrication.
4. Validate output with `Icd10OutputSchema`; retry once with reminder "output JSON only".
5. Post-validation: reject codes not found in lookup table; flag `"no_icd10_match"` for manual.
6. Set confidence tier: ≥0.90 → `tier=approved`; 0.85–0.90 → `tier=review_suggested`; <0.85 → `tier=low_confidence`.
7. Insert `MedicalCode` rows with `staff_verified=False`, `ai_confidence_score`, `source_citations`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `ai_service/chains/icd10_recommendation_chain.py` | LangChain ICD-10 tool-calling chain |
| CREATE | `ai_service/prompts/icd10_recommendation_v1.txt` | ICD-10 recommendation prompt |
| CREATE | `ai_service/schemas/icd10_output_schema.py` | Pydantic response schema |

## Build Commands
```bash
python ai_service/chains/icd10_recommendation_chain.py
```

## Implementation Validation Strategy
- Condition "hypertension" → ICD-10 code I10 returned with confidence ≥0.90
- Confidence 0.87 → `tier=review_suggested`
- Fabricated code (not in lookup) → rejected; `no_icd10_match` flag set
- No conditions extracted → `no_conditions_found` returned; no MedicalCode inserted

## Implementation Checklist
- [ ] Create `Icd10RecommendationChain` with `icd10_lookup` tool
- [ ] Build prompt requiring tool use before emitting codes
- [ ] Validate `Icd10OutputSchema`; retry once on failure
- [ ] Reject codes absent from lookup table
- [ ] Set confidence tier (approved / review_suggested / low_confidence)
- [ ] Insert `MedicalCode` rows with source citations and `staff_verified=False`
