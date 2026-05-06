# Task - TASK_001

## Requirement Reference
- **User Story**: US_004 — Terraform IaC Infrastructure Setup
- **Story Location**: `.propel/context/tasks/EP-TECH/us_004/us_004.md`
- **Acceptance Criteria**:
  - AC-1: `terraform plan` against a fresh environment shows resources for Vercel, Railway, Supabase, and Upstash with no errors.
  - AC-2: `terraform apply` provisions all four services with correct environment variables from Terraform variables.
  - AC-3: `terraform destroy` in staging destroys only staging resources without impacting production state.
  - AC-4: Secret rotation via `terraform.tfvars` update propagates new values without downtime.
  - AC-5: Terraform state stored remotely (Terraform Cloud or S3-compatible); not in repository.
- **Edge Cases**:
  - Provider API unavailable during `apply`: surfaces error; existing resources unaffected; operator retries.
  - API keys for providers stored as `TF_VAR_*` environment variables; never hardcoded in `.tf` files.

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
| IaC | Terraform | 1.6+ |
| Frontend Host | Vercel | Latest |
| Backend Host | Railway | Latest |
| Database Host | Supabase (PostgreSQL) | Latest |
| Cache Host | Upstash (Redis) | Latest |
| State Backend | Terraform Cloud | Latest |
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
Declare all cloud infrastructure as Terraform HCL code under `infra/`. Covers four providers: Vercel (frontend), Railway (backend container), Supabase (PostgreSQL managed), and Upstash (Redis serverless). Implements remote state backend via Terraform Cloud. Separates environments via Terraform workspaces (staging / production). Ensures no credentials or secrets exist inside `.tf` files — all secrets consumed via `TF_VAR_*` environment variables.

## Dependent Tasks
- None — infrastructure can be defined independently of application code.

## Impacted Components
- `infra/` — new top-level infrastructure directory
- `infra/main.tf` — provider + resource definitions
- `infra/variables.tf` — input variable declarations
- `infra/outputs.tf` — exported values (URLs, connection strings)
- `infra/terraform.tfvars.example` — documented variable examples
- `infra/backend.tf` — remote state backend configuration

## Implementation Plan
1. Create `infra/` directory structure with `main.tf`, `variables.tf`, `outputs.tf`, `backend.tf`, `terraform.tfvars.example`.
2. Configure remote backend in `backend.tf` using Terraform Cloud workspace; add `backend.hcl` (credentials) to `.gitignore`.
3. Declare Vercel provider + project resource: set `framework = "vite"`, environment variables injected from `var.vercel_env_vars`.
4. Declare Railway provider + service resource: container image reference, environment variables from `var.railway_env_vars`.
5. Declare Supabase provider + database resource: project name, region, DB password from `var.supabase_db_password`.
6. Declare Upstash Redis provider + database resource: name, region, TLS enabled.
7. Define all sensitive variables in `variables.tf` as `sensitive = true`; document in `terraform.tfvars.example` with placeholder values.
8. Add `outputs.tf` exporting: `vercel_project_url`, `railway_service_url`, `supabase_connection_string`, `upstash_redis_url`.

## Current Project State
```
/ (workspace root)
├── .propel/
├── app/           ← Created by us_001 task
├── server/        ← Created by us_002 task
├── tests/
└── README.md
```
*(No `infra/` directory exists yet — to be created by this task.)*

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `infra/main.tf` | Provider configs + resource declarations (Vercel, Railway, Supabase, Upstash) |
| CREATE | `infra/variables.tf` | Input variable declarations (sensitive = true for secrets) |
| CREATE | `infra/outputs.tf` | Output values: project URLs, connection strings |
| CREATE | `infra/backend.tf` | Terraform Cloud remote state backend configuration |
| CREATE | `infra/terraform.tfvars.example` | Documented placeholder variable values |
| CREATE | `infra/.gitignore` | Excludes `*.tfvars`, `.terraform/`, `*.tfstate*`, `backend.hcl` |
| MODIFY | `README.md` | Add Terraform setup instructions (`terraform init`, `plan`, `apply`) |

## External References
- [Terraform 1.6 Documentation](https://developer.hashicorp.com/terraform/docs)
- [Terraform Workspaces](https://developer.hashicorp.com/terraform/language/state/workspaces)
- [Vercel Terraform Provider](https://registry.terraform.io/providers/vercel/vercel/latest/docs)
- [Railway Terraform Provider](https://registry.terraform.io/providers/terraform-community-providers/railway/latest/docs)
- [Upstash Terraform Provider](https://registry.terraform.io/providers/upstash/upstash/latest/docs)
- [Terraform Cloud Remote Backend](https://developer.hashicorp.com/terraform/language/settings/backends/remote)
- [Terraform Sensitive Variables](https://developer.hashicorp.com/terraform/language/values/variables#suppressing-values-in-cli-output)

## Build Commands
```bash
# Initialize Terraform (from infra/ directory)
cd infra && terraform init

# Plan (staging workspace)
terraform workspace select staging
terraform plan -var-file="staging.tfvars"

# Apply
terraform apply -var-file="staging.tfvars"

# Destroy staging only
terraform workspace select staging
terraform destroy -var-file="staging.tfvars"
```

## Implementation Validation Strategy
- [ ] `terraform init` completes; remote backend connection confirmed
- [ ] `terraform plan` shows 4 resources to create (Vercel, Railway, Supabase, Upstash) with no errors
- [ ] `terraform apply` provisions all four services; outputs display correct URLs
- [ ] `terraform workspace select staging && terraform destroy` destroys only staging resources
- [ ] Production workspace is unaffected after staging destroy
- [ ] No secrets or API keys visible in `.tf` files; only `var.*` references used
- [ ] `terraform.tfvars` files are absent from `git status` (covered by `.gitignore`)

## Implementation Checklist
- [ ] Create `infra/` directory with all `.tf` files
- [ ] Configure Terraform Cloud remote backend in `backend.tf`
- [ ] Declare Vercel provider + project resource with Vite framework setting
- [ ] Declare Railway provider + service resource
- [ ] Declare Supabase provider + PostgreSQL database resource
- [ ] Declare Upstash provider + Redis database resource (TLS enabled)
- [ ] Mark all secret variables as `sensitive = true` in `variables.tf`
- [ ] Create `terraform.tfvars.example` with documented placeholder values
- [x] Add `*.tfvars`, `.terraform/`, `*.tfstate*` to `infra/.gitignore`
- [x] Document Terraform setup and workspace commands in README
