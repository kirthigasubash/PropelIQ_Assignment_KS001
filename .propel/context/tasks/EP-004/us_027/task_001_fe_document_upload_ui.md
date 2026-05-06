# Task - TASK_001

## Requirement Reference
- **User Story**: US_027 — Multi-Format Clinical Document Upload
- **Story Location**: `.propel/context/tasks/EP-004/us_027/us_027.md`
- **Acceptance Criteria**:
  - AC-1: Drag-and-drop; accept PDF/JPG/PNG/DOCX ≤10MB; unsupported format → inline error immediately.
  - AC-2: Real-time progress bar with status transitions: Uploading → Processing → Complete.
  - AC-4: File >10MB → inline error "File exceeds 10MB limit"; not uploaded.
  - AC-5: After upload, document shows "Extracting data..." spinner while `extraction_status = pending`.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-document-upload.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| State/Query | TanStack Query | v5 |
| Styling | Tailwind CSS | 3.4+ |
| Build | Vite | 5.0+ |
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
Build `DocumentUploadZone.tsx` — a drag-and-drop area that validates format and size client-side, uploads via `multipart/form-data` using `XMLHttpRequest` for progress tracking, and polls for `extraction_status` changes using TanStack Query. The document list renders each file with a status chip (Uploading / Processing / Complete / Failed).

## Dependent Tasks
- `EP-004/us_027/task_002_be_document_upload_api.md` — Upload and status endpoints.

## Impacted Components
- `client/src/components/documents/DocumentUploadZone.tsx` — new
- `client/src/components/documents/DocumentListItem.tsx` — new
- `client/src/hooks/useDocumentStatus.ts` — polling hook

## Implementation Plan
1. Create `DocumentUploadZone.tsx`: HTML5 `dragover`/`drop` events + `<input type="file" accept=".pdf,.jpg,.jpeg,.png,.docx">`. Validate MIME type and size ≤10MB before upload; show inline errors on rejection.
2. Use `XMLHttpRequest.upload.onprogress` for real-time byte progress; display `<progress>` bar.
3. On upload complete (HTTP 201), start `useDocumentStatus(docId)` polling hook: `refetchInterval: 3000` until `extraction_status` is `completed` or `failed`.
4. Create `DocumentListItem.tsx`: status chip — grey (Uploading) → yellow spinner (Processing) → green (Complete) → red (Failed).
5. Handle 409 (duplicate): show inline warning "Document already uploaded"; no re-upload.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/components/documents/DocumentUploadZone.tsx` | Drag-and-drop upload area |
| CREATE | `client/src/components/documents/DocumentListItem.tsx` | File status row |
| CREATE | `client/src/hooks/useDocumentStatus.ts` | Polling hook for extraction status |

## External References
- [XMLHttpRequest upload progress](https://developer.mozilla.org/en-US/docs/Web/API/XMLHttpRequest/upload)
- [TanStack Query refetchInterval](https://tanstack.com/query/v5)

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- Drop a valid PDF → progress bar appears; status transitions through Uploading → Processing → Complete
- Drop an unsupported format → inline error shown immediately; no upload fires
- Drop a >10MB file → inline error "File exceeds 10MB limit"; no upload fires
- Upload same file twice → 409 warning shown inline

## Implementation Checklist
- [ ] Create `DocumentUploadZone` with drag-and-drop and `<input>` fallback
- [ ] Client-side MIME + size validation before upload
- [ ] XMLHttpRequest with progress callback for real-time progress bar
- [ ] Create `useDocumentStatus` polling hook (3s interval, stops on terminal state)
- [ ] Create `DocumentListItem` with 4-state status chip
- [ ] Handle 409 duplicate response with inline warning
