# Task - TASK_002

## Requirement Reference
- **User Story**: US_027 — Multi-Format Clinical Document Upload
- **Story Location**: `.propel/context/tasks/EP-004/us_027/us_027.md`
- **Acceptance Criteria**:
  - AC-3: SHA-256 hash computed on upload; duplicate hash for same patient → 409 "Document already uploaded".
  - AC-5: After upload, `extraction_status = pending`; document queryable for status polling.
- **Edge Cases**:
  - DOCX is password-protected → 422 "Document is password-protected".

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
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| ORM | Entity Framework Core | 8.x |
| Database | PostgreSQL | 15+ |
| Messaging | RabbitMQ | latest |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | No |
| **AIR Requirements** | N/A |
| **AI Pattern** | N/A |
| **Prompt Template Path** | N/A |
| **Guardrails Config** | N/A |
| **Model Provider** | N/A |

## Mobile References (Mobile Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **Mobile Impact** | No |
| **Platform Target** | N/A |
| **Min OS Version** | N/A |
| **Mobile Framework** | N/A |

## Task Overview
Implement `POST /api/documents/upload` (multipart/form-data) that validates format and size, computes SHA-256 hash, checks for duplicates against `ClinicalDocument` table, stores the file to object storage, creates the DB record with `extraction_status = pending`, and publishes a `DocumentUploadedEvent` to RabbitMQ for the OCR pipeline. Also implement `GET /api/documents/{id}/status` for client polling.

## Dependent Tasks
- `EP-DATA/us_009/task_001_db_clinical_document_schema.md` — `ClinicalDocument` entity with `file_hash` unique constraint.

## Impacted Components
- `server/PropelIQ.Api/Controllers/DocumentsController.cs` — new
- `server/PropelIQ.Api/Services/DocumentUploadService.cs` — new

## Implementation Plan
1. Create `DocumentsController` with `[Authorize]` and `[RequestSizeLimit(10_485_760)]`.
2. In `DocumentUploadService.UploadAsync`:
   - Validate `ContentType` against allowlist `{application/pdf, image/jpeg, image/png, application/vnd.openxmlformats-officedocument.wordprocessingml.document}`.
   - Validate size ≤10MB (also enforced at middleware layer).
   - Compute SHA-256 hash of stream bytes.
   - Query `WHERE patient_id = X AND file_hash = hash`; if exists → return 409.
   - For DOCX, attempt simple open to detect password protection; throw if encrypted → 422.
   - Save file bytes to object storage (write to configurable path / blob container).
   - Insert `ClinicalDocument` row: `extraction_status = pending`.
   - Publish `DocumentUploadedEvent` to RabbitMQ queue `document.processing`.
3. `GET /api/documents/{id}/status` → returns `{ id, fileName, extractionStatus, updatedAt }`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Controllers/DocumentsController.cs` | Upload + status endpoints |
| CREATE | `server/PropelIQ.Api/Services/DocumentUploadService.cs` | Hash, dedup, storage |

## External References
- [SHA256 in .NET](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.sha256)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- POST valid PDF → 201 with documentId; `extraction_status = pending` in DB
- POST same file again → 409 "Document already uploaded"
- POST password-protected DOCX → 422
- POST 11MB file → 400/413 rejected
- GET /status → returns current `extractionStatus`

## Implementation Checklist
- [ ] Create `DocumentsController` with size limit attribute
- [ ] Validate MIME type against allowlist (prevent arbitrary file upload)
- [ ] Compute SHA-256 hash and check for duplicate per patient
- [ ] Detect DOCX password protection; return 422 if encrypted
- [ ] Insert `ClinicalDocument` with `extraction_status = pending`
- [ ] Publish `DocumentUploadedEvent` to RabbitMQ
- [ ] Add `GET /documents/{id}/status` polling endpoint
