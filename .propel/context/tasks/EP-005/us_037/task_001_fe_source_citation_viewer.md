# Task - TASK_001

## Requirement Reference
- **User Story**: US_037 — Source Citations for Code Recommendations
- **Story Location**: `.propel/context/tasks/EP-005/us_037/us_037.md`
- **Acceptance Criteria**:
  - AC-1: Hover/tap "Source" icon → tooltip: "Document: [filename], Page [number], Paragraph excerpt: [first 100 chars]".
  - AC-2: Click citation → document viewer opens with cited page pre-opened and relevant text highlighted.
  - AC-3: Multiple chunk references → all contributing pages listed.
  - AC-4: Source document deleted → "Source document no longer available" shown; archived excerpt displayed.
  - AC-5: API response: each code includes `source_citations: [{document_id, page_number, chunk_excerpt}]`.
- **Edge Cases**:
  - No citations (ungrounded) → code blocked from display, flagged "Ungrounded – cannot verify".
  - Two chunks from same page → merged into one citation entry.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-source-citation.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| State/Query | TanStack Query | v5 |
| Styling | Tailwind CSS | 3.4+ |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | No |
| **AIR Requirements** | AIR-009 (source citations for all extracted data) |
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
Build `SourceCitationTooltip.tsx` that wraps a code row and renders a popover on hover/tap listing all `source_citations`. Each citation shows filename, page, and 100-char excerpt. Clicking a citation navigates to `DocumentViewerPage` with `?page=X&highlight={chunk_excerpt}` query params. Codes with zero citations are blocked and display an "Ungrounded" badge instead. Deleted document citations show "Source document no longer available" with archived excerpt.

## Dependent Tasks
- `EP-005/us_036/task_001_fe_code_verification_dashboard.md` — `CodeRow` renders citation icon.

## Impacted Components
- `client/src/components/codes/SourceCitationTooltip.tsx` — new
- `client/src/pages/documents/DocumentViewerPage.tsx` — new (or extend if exists)

## Implementation Plan
1. Create `SourceCitationTooltip.tsx`:
   - Receives `citations: SourceCitation[]` prop.
   - Renders a `<button>` with file icon; on hover/focus → Popover with citation list.
   - Each citation item: `<p>{doc.fileName} – Page {page}</p><p class="text-gray-500 text-xs">{excerpt.slice(0,100)}</p>`.
   - Page-level deduplication: merge chunks with same `page_number` before rendering.
   - Deleted document: `{fileName: null}` check → render "Source document no longer available" with `chunk_excerpt` fallback.
2. Zero citations guard: if `citations.length === 0` → render `<span class="bg-red-100 text-red-700 text-xs px-1 rounded">Ungrounded – cannot verify</span>`; suppress code display via parent.
3. Create `DocumentViewerPage.tsx`: renders PDF/image via `<iframe>` or `<img>`; reads `?page` and `?highlight` params; scrolls to page and applies `mark.js` highlight on the excerpt text.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/components/codes/SourceCitationTooltip.tsx` | Citation popover component |
| CREATE | `client/src/pages/documents/DocumentViewerPage.tsx` | Document viewer with page/highlight params |

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- Code with citations → hover shows citation popover with filename + excerpt
- Click citation → navigates to document viewer with correct page
- Multiple chunks same page → single citation entry shown
- Zero citations → code shows "Ungrounded" badge; not displayed in normal list
- Deleted source → "no longer available" shown with archived excerpt

## Implementation Checklist
- [ ] Create `SourceCitationTooltip` with popover on hover/focus
- [ ] Merge citations from same page before rendering
- [ ] Handle deleted document case with archived excerpt fallback
- [ ] Block zero-citation codes with "Ungrounded" badge
- [ ] Create `DocumentViewerPage` with page scroll and highlight on `?highlight` param
