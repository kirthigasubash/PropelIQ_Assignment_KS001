# Task - TASK_001

## Requirement Reference
- **User Story**: US_062 — Load Testing Suite & CI Gate
- **Story Location**: `.propel/context/tasks/EP-009/us_062/us_062.md`
- **Acceptance Criteria**:
  - AC-1: k6 (or Locust) baseline test: 1,000 virtual users over 5 min; `POST /appointments/book` p95 ≤2s; error rate <0.1%.
  - AC-2: 50 concurrent extraction jobs → all complete within 30s.
  - AC-3: CI gate: PR to `main` runs load test on staging; fail if booking p95 >3s.
  - AC-4: Spike test: ramp 100→1,000 VUs in 60s; error rate <1%; no memory leak detected.
  - AC-5: Isolated staging environment; only synthetic/anonymised data used.
- **Edge Cases**:
  - Load test must not target production; environment guard in CI.
  - Report must include p50/p95/p99 + RPS + error rate summary.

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
| Load Testing | k6 | latest |
| CI/CD | GitHub Actions | latest |
| Backend | .NET 8 / ASP.NET Core | 8 (LTS) |
| Environment | Staging (Railway) | N/A |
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
Create a k6 load-test suite and integrate it as a CI gate on the GitHub Actions `pr-main` workflow. The suite covers the booking endpoint (1,000 VU steady state) and a spike scenario. A separate extraction concurrency test validates AI worker throughput. Results are published as a workflow artefact; the job fails if thresholds are exceeded.

## Dependent Tasks
- `EP-TECH/us_003/task_001_infra_cicd_pipeline.md` — existing `pr.yml` GitHub Actions workflow to extend.
- `EP-001/us_015/task_002_be_booking_api.md` — `POST /appointments/book` endpoint under test.

## Impacted Components
- `load-tests/k6/booking_baseline.js` — new k6 test script
- `load-tests/k6/booking_spike.js` — new k6 spike test script
- `load-tests/k6/extraction_concurrency.js` — new extraction concurrency test
- `.github/workflows/load-test.yml` — new CI workflow triggered on PR to `main`

## Implementation Plan
1. **`load-tests/k6/booking_baseline.js`**:
   ```js
   export const options = {
     stages: [
       { duration: '1m', target: 1000 },
       { duration: '3m', target: 1000 },
       { duration: '1m', target: 0 }
     ],
     thresholds: {
       'http_req_duration{name:book}': ['p(95)<2000'],
       'http_req_failed': ['rate<0.001']
     }
   };
   // POST /appointments/book with synthetic payload; assert 200 or 409 (not 5xx)
   ```
2. **`load-tests/k6/booking_spike.js`**:
   ```js
   export const options = {
     stages: [
       { duration: '30s', target: 100 },
       { duration: '30s', target: 1000 },
       { duration: '60s', target: 0 }
     ],
     thresholds: { 'http_req_failed': ['rate<0.01'] }
   };
   ```
3. **`load-tests/k6/extraction_concurrency.js`**:
   - Fire 50 concurrent `POST /documents/{id}/extract` requests.
   - Assert all respond ≤30s via `http.batch`.
4. **`.github/workflows/load-test.yml`**:
   - Trigger: `pull_request` targeting `main`.
   - Environment guard: `if: env.DEPLOY_ENV == 'staging'` — abort with error if not staging.
   - Steps: `setup-k6` action → run baseline → run spike → upload `k6-results/` artefact.
   - Fail step if k6 exits non-zero (threshold breach).
5. **Synthetic data setup**: seed script `load-tests/seed/staging_seed.sql` — 500 synthetic patients, 2,000 open slots.
6. **Memory leak check**: monitor `process_resident_memory_bytes` via Prometheus scrape during spike; assert growth <20MB over 5-min window.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `load-tests/k6/booking_baseline.js` | 1,000 VU steady-state booking test |
| CREATE | `load-tests/k6/booking_spike.js` | 100→1,000 VU spike test |
| CREATE | `load-tests/k6/extraction_concurrency.js` | 50 concurrent extraction jobs |
| CREATE | `load-tests/seed/staging_seed.sql` | Synthetic data seed |
| CREATE | `.github/workflows/load-test.yml` | CI load-test gate on PR-to-main |

## Build Commands
```bash
# Run locally against staging
k6 run --env BASE_URL=https://staging.propeliq.app load-tests/k6/booking_baseline.js

# Run spike test
k6 run --env BASE_URL=https://staging.propeliq.app load-tests/k6/booking_spike.js
```

## Implementation Validation Strategy
- Run baseline locally against staging (must complete with p95 ≤2s).
- Open a draft PR targeting `main` → CI workflow runs; confirm it reports pass/fail correctly.
- Artificially degrade staging (e.g., set `Thread.Sleep(4000)` for one request) → CI gate fails.
- Spike test passes with <1% error rate.

## Implementation Checklist
- [ ] Create `booking_baseline.js` k6 script with 1,000 VU stages and p95/error thresholds
- [ ] Create `booking_spike.js` with 100→1,000 ramp stages and <1% error threshold
- [ ] Create `extraction_concurrency.js` for 50 concurrent extraction requests ≤30s
- [ ] Create `staging_seed.sql` with synthetic patients and open slots
- [ ] Add `load-test.yml` GitHub Actions workflow; environment guard against non-staging
- [ ] Upload k6 results as CI artefact; fail job on threshold breach
- [ ] Document load-test execution steps in `docs/load-testing.md`
