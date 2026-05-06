# Task - TASK_002

## Requirement Reference
- **User Story**: US_024 — Insurance Carrier Autocomplete Lookup
- **Story Location**: `.propel/context/tasks/EP-003/us_024/us_024.md`
- **Acceptance Criteria**:
  - AC-1: Matching carriers returned in <500ms; up to 10 results alphabetically.
  - AC-4: `?q=Blue` returns all carriers containing "Blue", ranked alphabetically.
  - AC-3: No results → empty list (FE shows "not found" notice; BE returns `[]`).
- **Edge Cases**:
  - Empty `insurance_records` table → field degrades to free-text; FE handles it; BE returns `[]`.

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
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| ORM | Entity Framework Core | 8.x |
| Database | PostgreSQL | 15+ |
| Cache | Redis | 7.0+ |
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
Implement `GET /api/insurance/search?q=` using the GIN index on `insurance_records.insurance_name` (seeded from EP-DATA/us_008). Cache results in Redis (`insurance:search:{q}` TTL 5 minutes) to satisfy the <500ms SLA. Return up to 10 alphabetically sorted carriers. Validate `q` length ≥ 2 and ≤ 100 chars at the controller level.

## Dependent Tasks
- `EP-DATA/us_008/task_001_db_appointment_insurance_schema.md` — `InsuranceRecord` entity + GIN index.

## Impacted Components
- `server/PropelIQ.Api/Controllers/InsuranceController.cs` — new
- `server/PropelIQ.Api/Services/InsuranceLookupService.cs` — new

## Implementation Plan
1. Create `InsuranceController.cs` with `[Authorize]` attribute and `GET /api/insurance/search`.
2. Validate: `q.Length < 2` → `400 Bad Request "Minimum 2 characters required."`.
3. In `InsuranceLookupService.SearchAsync(q)`:
   - Check Redis key `insurance:search:{q.ToLowerInvariant()}`.
   - On miss: query EF Core with `WHERE insurance_name ILIKE '%{q}%' ORDER BY insurance_name LIMIT 10` using parameterized query to prevent SQL injection.
   - Set Redis cache TTL 5 minutes.
4. Return `IEnumerable<InsuranceCarrierDto>` (`{ Id, Name }`).
5. Log cache hit/miss rate via Serilog structured log.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Controllers/InsuranceController.cs` | GET /api/insurance/search |
| CREATE | `server/PropelIQ.Api/Services/InsuranceLookupService.cs` | DB + Redis lookup |
| CREATE | `server/PropelIQ.Api/DTOs/InsuranceCarrierDto.cs` | Response DTO |

## External References
- [EF Core ILIKE Pattern (Npgsql)](https://www.npgsql.org/efcore/mapping/full-text-search.html)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- `GET /api/insurance/search?q=Bl` → 200 with ≤10 alphabetically sorted carriers
- Second request within 5 min → Redis cache hit (verified via Serilog log)
- `?q=a` → 400 Bad Request
- Empty table → 200 with `[]`

## Implementation Checklist
- [ ] Create `InsuranceController` with input length validation
- [ ] Implement `InsuranceLookupService.SearchAsync` with parameterized ILIKE query
- [ ] Add Redis cache with 5-minute TTL (`insurance:search:{q}`)
- [ ] Create `InsuranceCarrierDto` response model
- [ ] Register service in DI container
- [ ] Add Serilog cache hit/miss structured log
