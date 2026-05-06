# Task - TASK_001

## Requirement Reference
- **User Story**: US_003 — GitHub Actions CI/CD Pipeline
- **Story Location**: `.propel/context/tasks/EP-TECH/us_003/us_003.md`
- **Acceptance Criteria**:
  - AC-1: PR workflow builds FE + BE, runs all unit tests, reports pass/fail within 5 minutes.
  - AC-2: Merge to `main` triggers frontend Vercel deployment; production URL returned.
  - AC-3: Merge to `main` triggers backend Railway deployment with zero downtime.
  - AC-4: Workflow failure notifies the responsible developer; deployment is blocked.
  - AC-5: All secrets read from GitHub Secrets; no values echoed to logs.
- **Edge Cases**:
  - Test failure on `main`: deployment step skipped; branch protection prevents broken code in production.
  - Environment-specific configs: separate `.env` injections via GitHub Environments (staging vs. production).

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | No |
| **Figma URL** | N/A |
| **Wireframe Status** | N/A |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | N/A |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| CI/CD | GitHub Actions | Latest |
| Frontend Deployment | Vercel | Latest |
| Backend Deployment | Railway | Latest |
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| Frontend Build | Vite / Node.js | 5.0+ / 18+ LTS |
| Container | Docker | Latest |
| AI/ML | N/A | N/A |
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
Create three GitHub Actions workflows: `ci.yml` (PR validation — build + test both stacks), `deploy-frontend.yml` (Vercel production deploy on main merge), and `deploy-backend.yml` (Railway zero-downtime Docker deploy on main merge). Establishes GitHub Environments for secrets scoping, branch protection documentation, and ensures all secrets are consumed from GitHub Secrets without log exposure.

## Dependent Tasks
- `EP-TECH/us_001/task_001_fe_frontend_scaffold.md` — Frontend project must exist before deploy workflow
- `EP-TECH/us_002/task_001_be_api_scaffold.md` — Backend project must exist before deploy workflow

## Impacted Components
- `.github/workflows/ci.yml` — PR validation workflow
- `.github/workflows/deploy-frontend.yml` — Vercel deployment workflow
- `.github/workflows/deploy-backend.yml` — Railway deployment workflow
- `server/PropelIQ.Api/Dockerfile` — Docker image for backend deployment

## Implementation Plan
1. Create `ci.yml`: triggers on `pull_request` to `main`/`develop`; jobs: `build-frontend` (Node 18, `npm ci && npm run build && npm test`) and `build-backend` (`dotnet build && dotnet test`); jobs run in parallel; fails PR if either job fails.
2. Create `deploy-frontend.yml`: triggers on `push` to `main`; uses Vercel Action (`amondnet/vercel-action`); reads `VERCEL_TOKEN`, `VERCEL_ORG_ID`, `VERCEL_PROJECT_ID` from GitHub Secrets; deploys to production; posts deployment URL to job summary.
3. Create `deploy-backend.yml`: triggers on `push` to `main`; builds Docker image from `server/PropelIQ.Api/Dockerfile`; pushes to Railway via `railway deploy` CLI or Railway GitHub App; uses `RAILWAY_TOKEN` from GitHub Secrets.
4. Create `server/PropelIQ.Api/Dockerfile`: multi-stage build — `sdk:8.0` build stage + `aspnet:8.0` runtime stage; exposes port 5000.
5. Configure GitHub Environments: document `staging` and `production` environments with required reviewers for production.
6. Document required GitHub Secrets in `README.md`: `VERCEL_TOKEN`, `VERCEL_ORG_ID`, `VERCEL_PROJECT_ID`, `RAILWAY_TOKEN`.

## Current Project State
```
/ (workspace root)
├── .propel/
├── app/           ← Created by us_001 task
├── server/        ← Created by us_002 task
├── tests/
└── README.md
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `.github/workflows/ci.yml` | PR-triggered build + test workflow (FE + BE) |
| CREATE | `.github/workflows/deploy-frontend.yml` | Main-triggered Vercel production deploy |
| CREATE | `.github/workflows/deploy-backend.yml` | Main-triggered Railway Docker deploy |
| CREATE | `server/PropelIQ.Api/Dockerfile` | Multi-stage .NET 8 Docker build |
| MODIFY | `README.md` | Add CI/CD setup instructions and required GitHub Secrets table |

## External References
- [GitHub Actions Docs](https://docs.github.com/en/actions)
- [GitHub Encrypted Secrets](https://docs.github.com/en/actions/security-guides/encrypted-secrets)
- [Vercel GitHub Action (amondnet/vercel-action)](https://github.com/amondnet/vercel-action)
- [Railway Deploy via CLI](https://docs.railway.app/deploy/deployments)
- [.NET 8 Docker Multi-Stage Build](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container?tabs=linux)
- [GitHub Branch Protection Rules](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches)

## Build Commands
```bash
# Validate ci.yml locally with act (optional)
act pull_request --job build-frontend
act pull_request --job build-backend

# Build Docker image locally
docker build -t propeliq-api:local -f server/PropelIQ.Api/Dockerfile server/

# Run Docker container locally
docker run -p 5000:5000 propeliq-api:local
```

## Implementation Validation Strategy
- [ ] Open a test PR; `ci.yml` workflow completes within 5 minutes with build + test results
- [ ] Merge to `main`; `deploy-frontend.yml` produces a Vercel production URL in job summary
- [ ] Merge to `main`; `deploy-backend.yml` deploys to Railway with zero downtime confirmed
- [ ] Introduce a failing test in PR; verify deployment step is blocked
- [ ] Inspect workflow logs; confirm no secret values are echoed (masked as `***`)
- [ ] `docker build` succeeds locally from `server/PropelIQ.Api/Dockerfile`

## Implementation Checklist
- [x] Create `.github/workflows/ci.yml` with parallel FE + BE build/test jobs
- [x] Create `.github/workflows/deploy-frontend.yml` using Vercel Action; secrets from GitHub Secrets
- [x] Create `server/PropelIQ.Api/Dockerfile` multi-stage .NET 8 build
- [x] Create `.github/workflows/deploy-backend.yml` building and pushing Docker image to Railway
- [x] Configure `--no-cache` in `::add-mask::` steps to prevent secret log exposure
- [x] Document GitHub Environments (staging/production) and branch protection setup in README
- [x] Verify `npm run test` (or placeholder) is wired in frontend build job
- [x] Verify `dotnet test` is wired in backend build job with XML test result upload
