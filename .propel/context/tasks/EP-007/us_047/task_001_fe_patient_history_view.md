# Task - TASK_001

## Requirement Reference
- **User Story**: US_047 — Staff Patient History View
- **Story Location**: `.propel/context/tasks/EP-007/us_047/us_047.md`
- **Acceptance Criteria**:
  - AC-1: Tabs: Appointments (last 10), Documents, Clinical Data (360-view summary), Codes (verified ICD-10/CPT).
  - AC-2: Appointments tab: most-recent-first; date, status, handling staff member.
  - AC-3: Documents tab: file name, upload date, extraction status badge, "View" link → read-only viewer.
  - AC-4: Clinical Data tab: renders 360-view summary from EP-004.
  - AC-5: Unauthorised role → 403; access attempt logged.
- **Edge Cases**:
  - No documents → "No data available" with upload prompt.
  - Data updated while viewing → "Data updated – refresh to see latest" banner; no auto-refresh.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-patient-history.[html\|png\|jpg]` |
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
Build `PatientHistoryPanel.tsx` — a slide-in panel (or routed page) opened when a staff member clicks a patient name in the queue. Uses tabbed navigation for Appointments, Documents, Clinical Data (reuses the EP-004 `PatientView360Page` summary), and Codes. SSE-driven "data updated" banner using the queue SSE channel.

## Dependent Tasks
- `EP-004/us_033/task_002_fe_360_view_ui.md` — Clinical Data tab reuses `PatientView360Page` components.
- `EP-007/us_045/task_002_be_queue_api.md` — Staff-only patient access; RBAC guard.

## Impacted Components
- `client/src/components/patient/PatientHistoryPanel.tsx` — new
- `client/src/hooks/usePatientHistory.ts` — new

## Implementation Plan
1. `usePatientHistory(patientId)`: parallel TanStack queries for appointments, documents, codes with `staleTime: 30_000`.
2. `PatientHistoryPanel.tsx`:
   - Tab bar: Appointments | Documents | Clinical Data | Codes.
   - **Appointments tab**: `GET /api/patients/{id}/appointments?limit=10&order=desc`; table: date, time, status, handled-by staff name.
   - **Documents tab**: `GET /api/documents?patientId={id}`; table: file name, upload date, extraction status badge, "View" link → opens `DocumentViewerPage`.
   - **Clinical Data tab**: lazy-load `<PatientViewSummary patientId={id} />` (subset of `PatientView360Page`).
   - **Codes tab**: `GET /api/codes?patientId={id}&staff_verified=true`; ICD-10 and CPT table.
3. Empty state: each tab shows appropriate `<EmptyState>` message.
4. "Data updated" banner: subscribe to SSE `patient_data_updated` event; show non-intrusive toast without auto-refreshing tab data.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `client/src/components/patient/PatientHistoryPanel.tsx` | Tabbed patient history panel |
| CREATE | `client/src/hooks/usePatientHistory.ts` | Parallel query hooks for all tabs |

## Build Commands
```bash
npm run dev
```

## Implementation Validation Strategy
- Click patient in queue → panel opens with 4 tabs
- Appointments tab shows last 10 most-recent-first with status and handled-by
- Documents tab shows extraction status badge; "View" opens read-only viewer
- Clinical Data tab renders 360-view summary
- Package update event via SSE → "Data updated" banner shown; no auto-refresh

## Implementation Checklist
- [ ] Create `usePatientHistory` with parallel queries for all 4 tabs
- [ ] Build `PatientHistoryPanel` with tabbed navigation
- [ ] Appointments tab: last 10, sorted desc, with handling staff name
- [ ] Documents tab: extraction status badge + "View" link
- [ ] Clinical Data tab: lazy-load EP-004 360-view summary component
- [ ] Show "Data updated" banner on SSE event without auto-refresh
