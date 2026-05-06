# Task - TASK_002

## Requirement Reference
- **User Story**: US_033 — 360-Degree Patient View Generation
- **Story Location**: `.propel/context/tasks/EP-004/us_033/us_033.md`
- **Acceptance Criteria**:
  - AC-2: Staff page renders within 2 seconds; open conflicts shown at top with severity badges.
  - AC-4: Hover on extracted value → tooltip "Source: [Document name], Page [X]".
  - AC-5: No documents → "No clinical documents uploaded yet" empty state with upload prompt.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-360-view.[html\|png\|jpg]` |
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
Build `PatientView360Page.tsx` that fetches `GET /api/patients/{id}/360-view`, renders conflict panel at the top, then tabbed sections for Vitals, Medications, Conditions, and Allergies. Each extracted value uses a `CitationTooltip` wrapper showing source document name and page on hover. Empty state shown when `hasDocuments = false`.

## Dependent Tasks
- `EP-004/us_033/task_001_be_360_view_api.md` — GET /360-view endpoint.
- `EP-004/us_032/task_002_fe_conflict_view_ui.md` — `ConflictPanel` component.

## Impacted Components
- `client/src/pages/staff/PatientView360Page.tsx` — new
- `client/src/components/patient/CitationTooltip.tsx` — new

## Implementation Plan
1. Create `PatientView360Page.tsx`: route `/staff/patients/:id/360-view`.
2. TanStack Query hook `usePatientView360(id)` with `staleTime: 60_000`.
3. Page layout:
   - `<ConflictPanel conflicts={data.openConflicts} />` at top (from EP-004/us_032 task).
   - Tabs: Vitals | Medications | Conditions | Allergies.
   - Each tab renders a table/list; extracted values wrapped in `<CitationTooltip source={source}>`.
4. Create `CitationTooltip.tsx`: wraps children with `title` attribute: `"Source: {sourceDocumentName}, Page {pageNumber}"`.
5. Empty state: when `hasDocuments = false` → render "No clinical documents uploaded yet" card with `<Link to="/upload">Upload Documents</Link>`.
6. Loading skeleton: `<div class="animate-pulse">` rows for each section.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/pages/staff/PatientView360Page.tsx` | 360-degree patient view page |
| CREATE | `client/src/components/patient/CitationTooltip.tsx` | Hover source citation wrapper |

## External References
- [TanStack Query staleTime](https://tanstack.com/query/v5)

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- Page loads within 2 seconds (cached snapshot served)
- Conflicts panel at top with severity badges
- Hover on vital value → tooltip shows "Source: [doc name], Page [X]"
- No documents uploaded → empty state with upload link shown
- Loading state shows skeleton rows

## Implementation Checklist
- [ ] Create `PatientView360Page` with route `/staff/patients/:id/360-view`
- [ ] Implement `usePatientView360` TanStack Query hook with 60s staleTime
- [ ] Mount `ConflictPanel` at top; severity-sorted with badges
- [ ] Render Vitals/Medications/Conditions/Allergies tabs
- [ ] Create `CitationTooltip` wrapping each extracted value with source hover text
- [ ] Add `hasDocuments = false` empty state with upload prompt
