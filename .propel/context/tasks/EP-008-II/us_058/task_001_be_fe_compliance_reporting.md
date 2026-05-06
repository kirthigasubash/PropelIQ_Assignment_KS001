# Task - TASK_001

## Requirement Reference
- **User Story**: US_058 — Compliance Reporting & Audit Export
- **Story Location**: `.propel/context/tasks/EP-008-II/us_058/us_058.md`
- **Acceptance Criteria**:
  - AC-1: "Generate Report" button → background job aggregates; downloadable within 60 seconds.
  - AC-2: "Data Access Report" CSV: `user_id`, `action_type`, `resource_type`, `action_timestamp`, `outcome`; patient names → `[MASKED_PATIENT]`.
  - AC-3: "AI Interaction Audit Report" CSV: `ai_model_version`, `prompt_hash`, `response_hash`, `confidence_score`, `user_id`, `timestamp`.
  - AC-4: Report download event → `AuditLog(action_type='compliance_report_exported')`.
  - AC-5: Scheduled weekly digest email with summary stats.
- **Edge Cases**:
  - Millions of records → async generation + email attachment.
  - No data for range → report with headers + "No records found" row.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-compliance-report.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| Email | SendGrid | API v3 |
| Database | PostgreSQL | 15+ |
| Frontend | React | 18.2+ |
| State/Query | TanStack Query | v5 |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | No |
| **AIR Requirements** | AIR-S04 (AI invocation audit logging) |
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
Implement `ComplianceReportController` with `POST /compliance/reports/generate` triggering a background report job. `ComplianceReportWorker` queries audit logs, AI interaction logs, generates CSV, and either returns directly or emails for large datasets. Weekly `ComplianceDigestWorker` emails configured team. FE `ComplianceReportPage.tsx` with report type selector, date range, generate button, and job status poll.

## Dependent Tasks
- `EP-008-II/us_055/task_001_be_fe_audit_query_export.md` — Reuses audit query service for filtering.

## Impacted Components
- `server/PropelIQ.Api/Controllers/ComplianceController.cs` — new
- `server/PropelIQ.Api/Workers/ComplianceReportWorker.cs` — new
- `server/PropelIQ.Api/Workers/ComplianceDigestWorker.cs` — new weekly digest
- `client/src/pages/admin/ComplianceReportPage.tsx` — new

## Implementation Plan
1. `POST /compliance/reports/generate` (`[Authorize(Policy="AdminOnly")]`):
   - Validate `report_type` ∈ `{data_access, ai_interaction}`; date range required.
   - If projected record count <50,000 → run synchronously; return CSV stream.
   - Else → start `ComplianceReportWorker` background job; return `{ jobId }`.
2. `ComplianceReportWorker`:
   - Data Access Report: query `audit_logs` with date range; CSV columns as per AC-2; mask `user_id` → first 3 chars + `***`; patient names in metadata → `[MASKED_PATIENT]`.
   - AI Interaction Report: query `ai_audit_logs` table; CSV columns as per AC-3.
   - If no records → emit CSV with headers + "No records found" row.
   - On completion: upload to temp S3 URL (24h TTL); notify via email if emailed; or return download URL.
   - Write `AuditLog(action_type='compliance_report_exported', metadata={report_type, start, end})`.
3. `ComplianceDigestWorker` (weekly, Monday 08:00 UTC):
   - Count by type for prior 7 days: total actions, failed logins, AI invocations, high-severity conflicts.
   - Send SendGrid email to `COMPLIANCE_TEAM_EMAILS` env variable (comma-separated).
4. `ComplianceReportPage.tsx`: select `report_type` dropdown; date pickers; "Generate" → POST; poll `GET /compliance/reports/status/{jobId}`; show progress; "Download" when ready.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Controllers/ComplianceController.cs` | Report generation endpoint |
| CREATE | `server/PropelIQ.Api/Workers/ComplianceReportWorker.cs` | Async CSV report generator |
| CREATE | `server/PropelIQ.Api/Workers/ComplianceDigestWorker.cs` | Weekly digest email |
| CREATE | `client/src/pages/admin/ComplianceReportPage.tsx` | Compliance report UI |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api ; npm run dev
```

## Implementation Validation Strategy
- Generate "Data Access Report" → CSV with masked PII returned within 60s
- Generate "AI Interaction Report" → `prompt_hash`, `response_hash` columns (no raw prompts)
- Download event → `AuditLog(compliance_report_exported)` created
- >50,000 records → async job + download URL returned
- No data in range → CSV with headers + "No records found"

## Implementation Checklist
- [ ] Create `ComplianceController` with report type validation and date range requirement
- [ ] Implement `ComplianceReportWorker` for both Data Access and AI Interaction reports
- [ ] Apply PII masking rules to all CSV exports
- [ ] Write `AuditLog` entry on every report download
- [ ] Create `ComplianceDigestWorker` with weekly SendGrid summary email
- [ ] Build `ComplianceReportPage` FE with report type, date range, generate, and poll-to-download
