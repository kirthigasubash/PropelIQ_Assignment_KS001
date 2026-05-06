# Task - TASK_001

## Requirement Reference
- **User Story**: US_031 — AI Medication & Medical History Extraction
- **Story Location**: `.propel/context/tasks/EP-004/us_031/us_031.md`
- **Acceptance Criteria**:
  - AC-1: Returns `[{name, dosage, frequency, route}]` list with ≥95% field accuracy (AIR-006).
  - AC-2: Each drug normalised to generic name via lookup table; "Tylenol" → "Acetaminophen".
  - AC-3: Conditions stored as `[{condition, date_mentioned, source_page}]`.
  - AC-4: Conflicting dosages across docs → `DataConflict(severity=critical)`.
  - AC-5: Each medication entry includes `source_document_id` and `page_number` (AIR-009 citations).
- **Edge Cases**:
  - Brand drug not in lookup → stored as-is with `normalised = false`.
  - Condition with no date context → `date_mentioned = null`; flagged for staff review.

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
| Database | PostgreSQL + pgvector | 15+ / 0.5+ |
| Messaging | RabbitMQ | latest |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-006 (medication extraction ≥95%), AIR-009 (source citations) |
| **AI Pattern** | RAG extraction pipeline |
| **Prompt Template Path** | `ai_service/prompts/medication_extraction_v1.txt` |
| **Guardrails Config** | `MedicationOutputSchema` Pydantic; max 2 retries; no fabrication policy |
| **Model Provider** | Azure OpenAI (GPT-4 Turbo) |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Build `MedicationExtractionWorker` that subscribes to the extraction queue (type=medications). Retrieves top-5 relevant chunks via pgvector for medication and condition queries, calls GPT-4 Turbo with `medication_extraction_v1.txt`, validates against `MedicationOutputSchema`, normalises drug names against a JSON lookup table, stores results in `extracted_data.medications` and `extracted_data.conditions`, and creates `DataConflict(severity=critical)` for dosage discrepancies across documents.

## Dependent Tasks
- `EP-004/us_029/task_001_ai_chunking_embedding_pipeline.md` — Embeddings must exist.
- `EP-DATA/us_009/task_001_db_clinical_document_schema.md` — `ExtractedData` entity.
- `EP-DATA/us_010/task_001_db_medcode_audit_conflict_schema.md` — `DataConflict` entity.

## Impacted Components
- `ai_service/workers/medication_extraction_worker.py` — new
- `ai_service/prompts/medication_extraction_v1.txt` — new prompt template
- `ai_service/schemas/medication_output_schema.py` — Pydantic schema
- `ai_service/data/drug_normalisation_lookup.json` — brand→generic lookup

## Implementation Plan
1. Subscribe to extraction queue; filter `extraction_type = medications`.
2. RAG retrieval: vectorise `"medication dosage frequency route prescription"` + `"diagnosis condition procedure hospitalisation"` queries; retrieve top-5 chunks each (similarity ≥0.75).
3. Call GPT-4 Turbo with combined chunks and `medication_extraction_v1.txt`; `temperature=0`.
4. Validate `MedicationOutputSchema`; retry once on failure.
5. Normalise: for each `med.name`, lookup in `drug_normalisation_lookup.json`; if found → set `name = genericName, normalised = true`; else → `normalised = false`.
6. Store medications and conditions in `extracted_data` with `source_document_id` and `page_number`.
7. Cross-document dosage conflict: if same drug (post-normalisation) appears in two docs with different dosage → `DataConflict(severity=critical)`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `ai_service/workers/medication_extraction_worker.py` | RAG medication extraction worker |
| CREATE | `ai_service/prompts/medication_extraction_v1.txt` | Medication prompt with citation requirement |
| CREATE | `ai_service/schemas/medication_output_schema.py` | Pydantic validation schema |
| CREATE | `ai_service/data/drug_normalisation_lookup.json` | Brand-to-generic drug name table |

## External References
- [RxNorm Drug Normalisation](https://www.nlm.nih.gov/research/umls/rxnorm/)

## Build Commands
```bash
python ai_service/workers/medication_extraction_worker.py
```

## Implementation Validation Strategy
- Brand drug "Tylenol" in doc → stored as "Acetaminophen" with `normalised=true`
- Unknown brand → `normalised=false`; name stored as-is
- Conflicting dosage across 2 docs → `DataConflict(severity=critical)` created
- Each medication has `source_document_id` and `page_number` populated
- Condition without date → `date_mentioned=null`; flagged for staff review

## Implementation Checklist
- [ ] Subscribe to extraction queue and filter for medications type
- [ ] Dual RAG retrieval for medication and condition queries
- [ ] Validate output against `MedicationOutputSchema`; retry once on failure
- [ ] Normalise drug names using lookup table; flag un-normalised entries
- [ ] Store medications and conditions with source document citations
- [ ] Create `DataConflict(severity=critical)` on cross-document dosage conflict
