# Task - TASK_001

## Requirement Reference
- **User Story**: US_038 — Code Accuracy Monitoring & Alerting
- **Story Location**: `.propel/context/tasks/EP-005/us_038/us_038.md`
- **Acceptance Criteria**:
  - AC-1: Staff verification action → log "agreed" or "disagreed" to metrics table.
  - AC-2: 7-day rate ≥98% → green status; no alert.
  - AC-3: <95% → alert email to clinical quality team + warning banner on dashboard.
  - AC-4: <90% → Critical AppInsights alert + AI code recommendation feature auto-disabled.
  - AC-5: Metrics dashboard: total verifications, agreement rate %, disagreement by type, trend chart.
- **Edge Cases**:
  - No verifications in 7 days → "Insufficient data"; no false alert.
  - Alert de-duplication: same severity not repeated within 4 hours.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | `.propel/context/wireframes/Hi-Fi/wireframe-SCR-accuracy-metrics.[html\|png\|jpg]` |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | Tailwind CSS 3.4+ utility classes |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| Monitoring | Application Insights | latest SDK |
| Email | SendGrid | API v3 |
| Database | PostgreSQL | 15+ |
| Frontend | React | 18.2+ |
| Charting | recharts | latest |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | No |
| **AIR Requirements** | AIR-Q01 (AI-Human agreement ≥98%), AIR-Q05 (continuous monitoring) |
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
Two parts: (1) Backend `AccuracyMonitoringService` — computes rolling 7-day agreement rate from the `code_accuracy_metrics` table, fires SendGrid alert at <95% and AppInsights critical metric at <90%, respects 4-hour de-duplication via Redis flag. (2) Frontend `AccuracyMetricsDashboard.tsx` — renders total verifications, agreement rate with status badge, disagreement breakdown table, and a 7-day trend chart using recharts.

## Dependent Tasks
- `EP-005/us_036/task_002_be_code_verification_api.md` — Writes `code_accuracy_metrics` on each verification action.

## Impacted Components
- `server/PropelIQ.Api/Services/AccuracyMonitoringService.cs` — new
- `server/PropelIQ.Api/Workers/AccuracyMonitoringWorker.cs` — runs every 30 min
- `client/src/pages/staff/AccuracyMetricsDashboard.tsx` — new

## Implementation Plan
1. On each code verification in `CodeVerificationService`: compare AI code vs staff code; insert row into `code_accuracy_metrics(code_id, agreed, code_type, created_at)`.
2. `AccuracyMonitoringWorker` (every 30 minutes):
   - Compute `agreement_rate = count(agreed=true) / total` for last 7 days.
   - If total < 10 → skip (insufficient data).
   - ≥0.98 → no action.
   - 0.90–0.95 → check Redis key `alert:accuracy:warning:{date}`; if absent → send SendGrid email to `CLINICAL_QUALITY_EMAIL`; set Redis key TTL 4h.
   - <0.90 → track `critical` AppInsights metric `code.agreement.critical`; toggle `FeatureFlag.CodeRecommendationEnabled = false` in Redis.
3. `GET /api/codes/accuracy-metrics` → returns `{ agreementRate, total7d, byType, dailyTrend[] }`.
4. `AccuracyMetricsDashboard.tsx`: status badge (green/amber/red); recharts `<LineChart>` for 7-day trend; breakdown table ICD-10 vs CPT.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Services/AccuracyMonitoringService.cs` | Rate computation + alert logic |
| CREATE | `server/PropelIQ.Api/Workers/AccuracyMonitoringWorker.cs` | 30-min scheduled worker |
| CREATE | `client/src/pages/staff/AccuracyMetricsDashboard.tsx` | Metrics page with trend chart |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api ; npm run dev
```

## Implementation Validation Strategy
- Verification action writes `code_accuracy_metrics` row with correct `agreed` value
- Rate <95% → SendGrid email sent; Redis de-dup prevents repeat within 4h
- Rate <90% → AppInsights critical metric; feature flag disabled in Redis
- No verifications → "Insufficient data" shown; no alert fired

## Implementation Checklist
- [ ] Write `code_accuracy_metrics` row on each approve/update action
- [ ] Implement 7-day rolling agreement rate calculation
- [ ] Add 4-hour de-duplication via Redis for alert suppression
- [ ] Send SendGrid alert at <95% threshold
- [ ] Set AppInsights critical metric + disable feature flag at <90%
- [ ] Build `AccuracyMetricsDashboard` with recharts trend line and status badge
