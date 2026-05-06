# Task - TASK_001

## Requirement Reference
- **User Story**: US_029 — Document Chunking, Embedding Generation & Vector Storage
- **Story Location**: `.propel/context/tasks/EP-004/us_029/us_029.md`
- **Acceptance Criteria**:
  - AC-1: LangChain splits text into ≤512-token chunks with ≈51-token (10%) overlap, preserving sentence boundaries.
  - AC-2: `text-embedding-3-small` produces 1536-dim vector per chunk; stored in pgvector with metadata.
  - AC-3: Full pipeline (OCR + chunk + embed + store) ≤30s p95 for a 5MB PDF (~200 chunks).
  - AC-4: Model version change → old embeddings marked stale; new embeddings used for retrieval.
  - AC-5: Failure mid-job → resume from last successful chunk index.
- **Edge Cases**:
  - Azure OpenAI rate-limit → exponential back-off with jitter; retry ≤5 times; then `extraction_status = failed`.
  - Whitespace-only chunk → skipped; skipped chunk counter logged.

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
| AI/ML | Azure OpenAI (text-embedding-3-small) | API |
| Database | PostgreSQL + pgvector | 15+ / 0.5+ |
| Messaging | RabbitMQ | latest |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-R01 (512-token chunks, 10% overlap), AIR-R04 (pgvector storage) |
| **AI Pattern** | RAG pre-processing pipeline |
| **Prompt Template Path** | N/A (embedding only; no prompts) |
| **Guardrails Config** | Rate-limit retry ≤5; skip trivial chunks |
| **Model Provider** | Azure OpenAI (`text-embedding-3-small`) |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Implement `ChunkingEmbeddingWorker` that consumes `TextExtractedEvent`, uses LangChain `RecursiveCharacterTextSplitter` (chunk_size=512, chunk_overlap=51 tokens), calls Azure OpenAI `text-embedding-3-small` for each non-trivial chunk, and batch-inserts 1536-dim vectors into the pgvector `embeddings` table. Supports incremental resume via `chunk_index` tracking. After all chunks are stored, publishes `EmbeddingsReadyEvent`.

## Dependent Tasks
- `EP-004/us_028/task_001_be_ocr_pipeline.md` — Consumes `TextExtractedEvent`.
- `EP-DATA/us_011/task_001_db_pgvector_redis_config.md` — pgvector extension + `DocumentEmbedding` entity.

## Impacted Components
- `ai_service/workers/chunking_embedding_worker.py` — new
- `ai_service/pipeline/embedding_pipeline.py` — new

## Implementation Plan
1. Create `ChunkingEmbeddingWorker`: subscribe to `document.chunking` queue.
2. `EmbeddingPipeline.chunk_and_embed(document_id, raw_text)`:
   - `RecursiveCharacterTextSplitter(chunk_size=512, chunk_overlap=51, length_function=tiktoken_len, separators=["\n\n","\n"," ",""])`.
   - Skip chunks where `chunk.strip() == ""`.
   - Load last persisted `chunk_index` from DB for resume support.
   - For each new chunk: call `openai.embeddings.create(model="text-embedding-3-small", input=chunk_text)`.
   - On 429 status: exponential back-off `(2^attempt + jitter)` seconds; max 5 retries.
   - Batch-insert `DocumentEmbedding` rows (batch size 50) with: `document_id`, `chunk_index`, `page_number`, `chunk_text`, `embedding Vector(1536)`, `model_version`, `is_stale=False`.
   - On model version change: `UPDATE SET is_stale=True WHERE document_id=X AND model_version != current`.
3. After all chunks stored: update `ClinicalDocument.extraction_status = embeddings_ready`; publish `EmbeddingsReadyEvent`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `ai_service/workers/chunking_embedding_worker.py` | RabbitMQ consumer |
| CREATE | `ai_service/pipeline/embedding_pipeline.py` | Chunk + embed + store logic |

## External References
- [LangChain RecursiveCharacterTextSplitter](https://python.langchain.com/docs/modules/data_connection/document_transformers/)
- [Azure OpenAI Embeddings](https://learn.microsoft.com/en-us/azure/ai-services/openai/how-to/embeddings)

## Build Commands
```bash
pip install langchain openai tiktoken pgvector pika
python ai_service/workers/chunking_embedding_worker.py
```

## Implementation Validation Strategy
- 200-chunk PDF: all embeddings stored; pipeline ≤30s p95
- Resume: kill mid-job; re-run → only new chunks re-embedded
- Rate-limit mock → 5 retries with back-off; eventually `extraction_status = failed`
- Whitespace-only chunks → skipped; counter logged

## Implementation Checklist
- [ ] Implement `RecursiveCharacterTextSplitter` with 512-token size and 51-token overlap
- [ ] Skip trivial (whitespace/punctuation) chunks; log skip count
- [ ] Call `text-embedding-3-small` for each chunk with retry/back-off logic
- [ ] Batch-insert embeddings (size 50) into pgvector table with metadata
- [ ] Track `chunk_index` for incremental resume support
- [ ] Mark old embeddings stale on model version change
- [ ] Publish `EmbeddingsReadyEvent` on completion
