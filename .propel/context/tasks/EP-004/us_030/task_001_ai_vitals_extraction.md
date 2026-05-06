# Task - TASK_001

## Requirement Reference
- **User Story**: US_030 — AI Vital Signs Extraction from Clinical Documents
- **Story Location**: `.propel/context/tasks/EP-004/us_030/us_030.md`
- **Acceptance Criteria**:
  - AC-1: RAG retrieves top-5 relevant chunks (similarity ≥0.75); LLM extracts structured vitals.
  - AC-2: Output validated against Pydantic schema; non-conforming → schema-validation retry.
  - AC-3: Field-level extraction accuracy ≥95% (AIR-005 target).
  - AC-4: Conflicting vitals across docs → both stored with source refs + `DataConflict` record (severity = high).
  - AC-5: No vitals found → all fields null with `extraction_confidence = 0.0`; no fabrication.
- **Edge Cases**:
  - Unit normalisation: °C → °F; store both original and normalised.
  - LLM confidence <50% for a field → `low_confidence = true`; excluded from default view.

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
| AI/ML | Azure OpenAI text-embedding-3-small | API |
| Database | PostgreSQL + pgvector | 15+ / 0.5+ |
| Messaging | RabbitMQ | latest |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-005 (vital signs extraction ≥95%), AIR-R02 (top-5, similarity ≥0.75), AIR-R03 (MMR re-ranking) |
| **AI Pattern** | RAG extraction pipeline |
| **Prompt Template Path** | `ai_service/prompts/vitals_extraction_v1.txt` |
| **Guardrails Config** | `VitalsOutputSchema` Pydantic model; max 2 retries on schema fail; no hallucination (null > fabrication) |
| **Model Provider** | Azure OpenAI (GPT-4 Turbo) |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Build `VitalsExtractionWorker` that subscribes to `EmbeddingsReadyEvent`. Uses LangChain FAISS or pgvector similarity search to retrieve top-5 chunks (cosine similarity ≥0.75), optionally re-rankes with MMR, builds a prompt from `vitals_extraction_v1.txt`, calls GPT-4 Turbo, validates output against `VitalsOutputSchema` (Pydantic), stores results in `extracted_data.vitals`, runs unit normalisation, and creates `DataConflict` records for cross-document discrepancies.

## Dependent Tasks
- `EP-004/us_029/task_001_ai_chunking_embedding_pipeline.md` — Embeddings must exist.
- `EP-DATA/us_009/task_001_db_clinical_document_schema.md` — `ExtractedData` entity.
- `EP-DATA/us_010/task_001_db_medcode_audit_conflict_schema.md` — `DataConflict` entity.

## Impacted Components
- `ai_service/workers/vitals_extraction_worker.py` — new
- `ai_service/prompts/vitals_extraction_v1.txt` — new prompt template
- `ai_service/schemas/vitals_output_schema.py` — Pydantic schema

## Implementation Plan
1. Subscribe to `document.extraction` queue; filter `extraction_type = vitals`.
2. Vectorise query `"blood pressure heart rate temperature oxygen saturation glucose"` using `text-embedding-3-small`.
3. pgvector similarity search: `ORDER BY embedding <=> query_vec LIMIT 10 WHERE 1 - (embedding <=> query_vec) >= 0.75`; MMR re-rank to top-5.
4. Build prompt from `vitals_extraction_v1.txt` template with `{{chunks}}` substituted.
5. Call GPT-4 Turbo with `temperature=0`; validate JSON output against `VitalsOutputSchema`.
6. No conformance → retry once with "output JSON only" reinforcement; on second failure → store all fields null.
7. Unit normalisation: `°C × 9/5 + 32 = °F`; store both `temp_original` and `temp_fahrenheit`.
8. If patient has >1 document with vitals: compare values; BP diff >20mmHg → create `DataConflict(severity_level=high)`.
9. Field confidence <50% → set `low_confidence=True` on that field.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `ai_service/workers/vitals_extraction_worker.py` | RAG vitals extraction worker |
| CREATE | `ai_service/prompts/vitals_extraction_v1.txt` | Vitals prompt template |
| CREATE | `ai_service/schemas/vitals_output_schema.py` | Pydantic validation schema |

## External References
- [LangChain RAG Chain](https://python.langchain.com/docs/use_cases/question_answering/)
- [pgvector cosine similarity](https://github.com/pgvector/pgvector)

## Build Commands
```bash
python ai_service/workers/vitals_extraction_worker.py
```

## Implementation Validation Strategy
- Document with BP values → extracted with correct format; source doc reference stored
- Conflicting BP across two docs → `DataConflict(severity_level=high)` created
- No vitals in doc → all fields null; `extraction_confidence = 0.0`
- °C temp in doc → `temp_fahrenheit` stored alongside `temp_original`
- LLM confidence <50% for O2sat → `low_confidence = true` on that field

## Implementation Checklist
- [ ] Subscribe to extraction queue and filter for vitals type
- [ ] pgvector similarity search with cosine distance ≥0.75 threshold
- [ ] Build prompt and call GPT-4 Turbo with temperature=0
- [ ] Validate against `VitalsOutputSchema`; retry once on failure
- [ ] Apply unit normalisation for temperature (°C → °F)
- [ ] Create `DataConflict(severity=high)` on BP discrepancy >20mmHg
- [ ] Store low-confidence fields with `low_confidence = true` flag
