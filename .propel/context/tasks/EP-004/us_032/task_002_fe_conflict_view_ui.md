# Task - TASK_002

## Requirement Reference
- **User Story**: US_032 — Document De-duplication & Critical Conflict Detection
- **Story Location**: `.propel/context/tasks/EP-004/us_032/us_032.md`
- **Acceptance Criteria**:
  - AC-4: Conflicting fields highlighted in red with "Conflict" badge; "Resolve conflict" link shows both source values side-by-side.
  - AC-5: Staff resolves → row removed from conflict panel; audit log entry confirmed.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-conflict-view.[html\|png\|jpg]` |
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
Build `ConflictPanel.tsx` — a collapsible section near the top of the 360-degree patient view that lists open `DataConflict` records. Each row shows a severity badge (Critical=red, High=orange, Medium=yellow), the conflicting field name, and a "Resolve" button that opens `ConflictResolutionModal.tsx` with side-by-side values. After resolution, TanStack Query cache is invalidated.

## Dependent Tasks
- `EP-004/us_032/task_001_be_conflict_detection_service.md` — PATCH /conflicts/{id}/resolve endpoint.

## Impacted Components
- `client/src/components/patient/ConflictPanel.tsx` — new
- `client/src/components/patient/ConflictResolutionModal.tsx` — new

## Implementation Plan
1. Create `usePatientConflicts(patientId)` TanStack Query hook: `GET /api/patients/{id}/conflicts?status=open`.
2. Create `ConflictPanel.tsx`:
   - Sorted by severity: Critical first.
   - Each row: severity badge + field name + "Resolve" button.
   - Red border on Critical; orange on High; yellow on Medium.
3. Create `ConflictResolutionModal.tsx`:
   - Two columns: "Document A" value vs "Document B" value with source doc name and page.
   - "Accept A" / "Accept B" buttons; call `PATCH /api/conflicts/{id}/resolve` with chosen `canonical_source`.
   - On success: close modal; `queryClient.invalidateQueries(['patient-conflicts', patientId])`.
4. Mount inside `PatientView360.tsx` at top of page.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/components/patient/ConflictPanel.tsx` | Open conflicts list |
| CREATE | `client/src/components/patient/ConflictResolutionModal.tsx` | Side-by-side resolution modal |

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- Open conflict → appears in panel with correct severity badge colour
- Critical conflict shown at top of sorted list
- Resolve modal shows both source values side-by-side
- After resolution → panel row removed (cache invalidated)

## Implementation Checklist
- [ ] Create `usePatientConflicts` hook fetching open conflicts
- [ ] Create `ConflictPanel` with severity-sorted rows and colour-coded badges
- [ ] Create `ConflictResolutionModal` with side-by-side source comparison
- [ ] PATCH /resolve on accept button; invalidate query cache on success
- [ ] Mount `ConflictPanel` at top of `PatientView360` page
