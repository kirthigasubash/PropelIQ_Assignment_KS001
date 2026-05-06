# Task - TASK_001

## Requirement Reference
- **User Story**: US_035 — CPT Code Recommendation Engine
- **Story Location**: `.propel/context/tasks/EP-005/us_035/us_035.md`
- **Acceptance Criteria**:
  - AC-1: CPT codes returned alongside ICD-10 in `POST /codes/recommend` with `ai_confidence_score ≥ 0.85`.
  - AC-2: Pydantic schema `{cpt_code, description, ai_confidence_score, source_document_id, page_number}`.
  - AC-3: Confidence 0.80–0.85 → "Verify Required" (amber); <0.80 → rejected and not displayed.
  - AC-5: ICD-10 and CPT grouped by condition in verification dashboard.
- **Edge Cases**:
  - Procedure with no CPT equivalent → stored as `unmatched_procedure` with "Requires manual coding".
  - Same procedure in multiple docs → de-duplicate before recommendation.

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
| **AIR Requirements** | AIR-008 (CPT ≥85% confidence), AIR-Q01 (AI-Human agreement ≥98%) |
| **AI Pattern** | LangChain tool-calling chain (extends ICD-10 pipeline) |
| **Prompt Template Path** | `ai_service/prompts/cpt_recommendation_v1.txt` |
| **Guardrails Config** | `CptOutputSchema` Pydantic; reject <0.80; lookup validation |
| **Model Provider** | Azure OpenAI (GPT-4 Turbo) |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Extend the `CodeRecommendationService` from us_034 to also run a `CptRecommendationChain` in the same `POST /codes/recommend` call. The CPT chain uses a `cpt_lookup` tool querying `medical_codes WHERE code_type='CPT'`. Output validated against `CptOutputSchema`. Codes with confidence <0.80 are excluded before storage. Unmatched procedures stored in `extracted_data.unmatched_procedures`. Both ICD-10 and CPT are grouped by `condition_id` in the final `CodesReadyEvent` payload.

## Dependent Tasks
- `EP-005/us_034/task_001_ai_icd10_recommendation_engine.md` — Shared pipeline; CPT runs in same call.
- `EP-DATA/us_010/task_001_db_medcode_audit_conflict_schema.md` — `MedicalCode` entity.

## Impacted Components
- `ai_service/chains/cpt_recommendation_chain.py` — new
- `ai_service/prompts/cpt_recommendation_v1.txt` — new
- `ai_service/schemas/cpt_output_schema.py` — Pydantic schema

## Implementation Plan
1. Create `CptRecommendationChain` following the same pattern as `Icd10RecommendationChain`.
2. Add `cpt_lookup` tool: queries `medical_codes WHERE code_type='CPT' AND description ILIKE {procedure}%`.
3. Prompt: `cpt_recommendation_v1.txt` — requires tool use; instructs model to associate each procedure with one or more CPT codes.
4. Validate with `CptOutputSchema`; drop items with `ai_confidence_score < 0.80`.
5. Confidence 0.80–0.85 → `tier=verify_required`; ≥0.85 → `tier=approved`.
6. Unmatched procedures → insert into `extracted_data.unmatched_procedures` JSONB column.
7. Extend `CodesReadyEvent` to include both ICD-10 and CPT arrays grouped by `condition_id`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `ai_service/chains/cpt_recommendation_chain.py` | LangChain CPT tool-calling chain |
| CREATE | `ai_service/prompts/cpt_recommendation_v1.txt` | CPT recommendation prompt |
| CREATE | `ai_service/schemas/cpt_output_schema.py` | Pydantic response schema |

## Build Commands
```bash
python ai_service/chains/cpt_recommendation_chain.py
```

## Implementation Validation Strategy
- Procedure "appendectomy" → CPT code 44950 returned with confidence ≥0.85
- Confidence 0.82 → `tier=verify_required` (amber in UI)
- Confidence 0.79 → excluded from storage
- Procedure with no CPT match → stored in `unmatched_procedures` with flag

## Implementation Checklist
- [ ] Create `CptRecommendationChain` with `cpt_lookup` tool
- [ ] Validate `CptOutputSchema`; retry once on failure
- [ ] Reject codes below 0.80 confidence threshold
- [ ] Set `tier=verify_required` for 0.80–0.85 range
- [ ] Store unmatched procedures in `extracted_data.unmatched_procedures`
- [ ] Group ICD-10 and CPT by `condition_id` in event payload
