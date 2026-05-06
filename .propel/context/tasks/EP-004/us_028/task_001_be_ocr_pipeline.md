# Task - TASK_001

## Requirement Reference
- **User Story**: US_028 — OCR & Text Extraction from Scanned Documents
- **Story Location**: `.propel/context/tasks/EP-004/us_028/us_028.md`
- **Acceptance Criteria**:
  - AC-1: JPG/PNG → Tesseract 5+ OCR; extractable text within 15s/page; ≥90% char accuracy.
  - AC-2: Scanned PDF (no text layer) → each page rendered to image; OCR applied page-by-page.
  - AC-3: Native text-layer PDF → bypass OCR; extract via PDFPlumber; ≤5s for 5MB file.
  - AC-4: Tesseract confidence <60% → `extraction_status = low_confidence`; flagged for staff.
  - AC-5: Pre-processing: whitespace normalisation, header/footer removal before chunking.
- **Edge Cases**:
  - Blank doc / logos-only → flag "no clinical content found"; skip AI extraction.
  - Rotated 90° page → Tesseract `--psm 3` auto-rotation; unfixable pages flagged.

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
| AI/ML | Tesseract | 5+ (via pytesseract) |
| AI/ML | PDFPlumber | latest |
| Messaging | RabbitMQ | latest |
| Database | PostgreSQL | 15+ |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-004 (multi-format OCR ingestion) |
| **AI Pattern** | Document pre-processing pipeline |
| **Prompt Template Path** | N/A (no LLM prompt in this task) |
| **Guardrails Config** | `low_confidence` threshold = 60% |
| **Model Provider** | Tesseract (local) |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Implement `OcrWorker` (Python/LangChain service or .NET-invoked subprocess) that consumes `document.processing` RabbitMQ events. For images → `pytesseract.image_to_data()` with `--psm 3`; for scanned PDFs → render pages via `pdf2image`; for native PDFs → `pdfplumber`. Apply whitespace normalisation and header/footer stripping. Persist raw text to `ClinicalDocument.raw_text`; set `extraction_status` to `text_extracted` or `low_confidence` or `failed`. Publish `TextExtractedEvent` for chunking worker.

## Dependent Tasks
- `EP-004/us_027/task_002_be_document_upload_api.md` — Consumes `DocumentUploadedEvent`.
- `EP-DATA/us_009/task_001_db_clinical_document_schema.md` — `ClinicalDocument` entity with `raw_text` column.

## Impacted Components
- `ai_service/workers/ocr_worker.py` — new RabbitMQ consumer
- `ai_service/pipeline/ocr_pipeline.py` — new OCR logic

## Implementation Plan
1. Create `OcrWorker`: consumes `document.processing` queue; routes by file type.
2. For JPG/PNG: `pytesseract.image_to_data(image, config='--psm 3')` → extract `text` column; compute mean confidence; if <60% → set `low_confidence`.
3. For PDF: probe for text layer with `pdfplumber.open(file).pages[0].extract_text()`; if None → scanned path; use `pdf2image.convert_from_bytes()` per page, apply OCR.
4. Text cleanup: strip headers/footers (regex: remove lines matching page number patterns), normalise multiple spaces/newlines to single space.
5. Update `ClinicalDocument.raw_text` and `ClinicalDocument.extraction_status` via DB upsert.
6. Publish `TextExtractedEvent` with `document_id` to `document.chunking` queue.
7. On entirely blank output → set status `no_content`; log warning; skip next stage.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `ai_service/workers/ocr_worker.py` | RabbitMQ consumer + dispatch |
| CREATE | `ai_service/pipeline/ocr_pipeline.py` | Tesseract + PDFPlumber pipeline |

## External References
- [pytesseract Docs](https://pypi.org/project/pytesseract/)
- [pdfplumber Docs](https://github.com/jsvine/pdfplumber)

## Build Commands
```bash
pip install pytesseract pdfplumber pdf2image pika
python ai_service/workers/ocr_worker.py
```

## Implementation Validation Strategy
- JPG upload → raw_text populated within 15s; confidence field computed
- Scanned PDF → all pages OCR'd, text concatenated with page order
- Native PDF → text extracted via pdfplumber (no Tesseract); ≤5s
- Confidence <60% → status = `low_confidence`
- Blank image → status = `no_content`; no TextExtractedEvent published

## Implementation Checklist
- [ ] Create `OcrWorker` subscribed to `document.processing` RabbitMQ queue
- [ ] Implement image OCR path with pytesseract `--psm 3` and confidence check
- [ ] Implement scanned-PDF path using pdf2image + page-by-page OCR
- [ ] Implement native-PDF path using pdfplumber text extraction
- [ ] Apply post-processing: whitespace normalisation, header/footer removal
- [ ] Publish `TextExtractedEvent` on success; skip on no-content result
- [ ] Set correct `extraction_status` values on `ClinicalDocument`
