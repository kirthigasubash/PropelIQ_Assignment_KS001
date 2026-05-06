# Task - TASK_001

## Requirement Reference
- **User Story**: US_055 — Audit Log Query & Export Interface
- **Story Location**: `.propel/context/tasks/EP-008-II/us_055/us_055.md`
- **Acceptance Criteria**:
  - AC-1: `GET /audit/logs?user_id=&start=&end=` → paginated (50/page), sorted by `action_timestamp DESC`.
  - AC-2: Filter by `action_type`, `outcome` → <2 seconds for 1M records (with composite index).
  - AC-3: `POST /audit/export?format=csv` → CSV with masked PII columns; streamed for large datasets.
  - AC-4: `GET /audit/logs/{id}` → includes `immutable_hash` + `hash_verified: true/false`.
  - AC-5: Admin-only access; staff/patient → 403.
- **Edge Cases**:
  - 10-year export → streamed NDJSON/CSV with job ID progress tracking.
  - No filters → 400 "Minimum filter required (date range or user_id)".

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-audit-query.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| ORM | Entity Framework Core | 8.x |
| Database | PostgreSQL | 15+ |
| Frontend | React | 18.2+ |
| State/Query | TanStack Query | v5 |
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
Two parts: (1) Backend `AuditController` with filtered/paginated query, streaming CSV export, hash verification, and mandatory filter guard. (2) Frontend `AuditQueryPage.tsx` with filter form, paginated table, and "Export CSV" button.

## Dependent Tasks
- `EP-008-II/us_054/task_001_be_immutable_audit_log.md` — `AuditLog` table populated.

## Impacted Components
- `server/PropelIQ.Api/Controllers/AuditController.cs` — new or extend
- `client/src/pages/admin/AuditQueryPage.tsx` — new

## Implementation Plan
1. `GET /audit/logs` (`[Authorize(Policy="AdminOnly")]`):
   - Require at least one of `user_id`, `start`, `end`; else 400.
   - EF Core query with `WHERE action_timestamp BETWEEN start AND end AND user_id = ...`; composite index `(action_timestamp, user_id)`.
   - Paginate with `Skip/Take`; return `X-Total-Count` header.
2. `GET /audit/logs/{id}`: include `hash_verified = (recomputed == stored)`.
3. `POST /audit/export?format=csv`:
   - If record count <10,000 → stream directly as CSV response.
   - If ≥10,000 → start background job; return `{ jobId }`; client polls `GET /audit/export/status/{jobId}`.
   - Mask `user_id` to first 3 chars + `***` per HIPAA export rule.
4. `AuditQueryPage.tsx`: filter form with `user_id`, `start`, `end`, `action_type`, `outcome` dropdowns; TanStack Query with `keepPreviousData` for pagination; "Export CSV" button triggers download.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/Controllers/AuditController.cs` | Add /audit/logs endpoints and export |
| CREATE | `client/src/pages/admin/AuditQueryPage.tsx` | Audit query UI |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api ; npm run dev
```

## Implementation Validation Strategy
- `GET /audit/logs` without filters → 400
- Filtered query → paginated results <2s for 1M records (index verified)
- `GET /audit/logs/{id}` → `hash_verified: true`
- `POST /audit/export` → CSV with masked user_id; Admin only; staff → 403

## Implementation Checklist
- [ ] Enforce mandatory filter requirement on GET /audit/logs
- [ ] Add composite index `(action_timestamp, user_id)` on `audit_logs` if not present
- [ ] Verify immutable hash and return `hash_verified` on single-record GET
- [ ] Implement streaming CSV export with PII masking
- [ ] Background job + polling for large exports (≥10,000 records)
- [ ] Build `AuditQueryPage` FE with filter form and paginated table
