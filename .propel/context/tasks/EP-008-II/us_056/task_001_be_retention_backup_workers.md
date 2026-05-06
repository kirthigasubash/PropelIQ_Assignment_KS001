# Task - TASK_001

## Requirement Reference
- **User Story**: US_056 & US_057 — Data Retention Policy Enforcement & Automated Backup
- **Story Location**: `.propel/context/tasks/EP-008-II/us_056/us_056.md`, `.propel/context/tasks/EP-008-II/us_057/us_057.md`
- **Acceptance Criteria (us_056)**:
  - AC-1: Nightly 03:00 UTC → patient records >10 years → `soft-delete(deleted_at, deletion_reason='retention_policy')`.
  - AC-2: Audit logs >7 years → export to cold storage; remove from hot DB with `archived_at` manifest.
  - AC-5: Cold storage upload failure → do NOT remove from hot DB; retry scheduled.
- **Acceptance Criteria (us_057)**:
  - AC-1: 02:00 UTC daily → AES-256 encrypted `pg_dump` stored in geographically separate bucket.
  - AC-2: SHA-256 checksum verified post-write; mismatch → alert + re-backup.
  - AC-5: Backup job failure → alert within 5 min; one auto-retry in 30 min.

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
| Database | PostgreSQL | 15+ |
| Storage | S3-compatible (Supabase Storage / Backblaze B2) | latest SDK |
| Messaging | N/A | N/A |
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
Consolidates both backup and retention workers since they share storage infrastructure. Extends the `DatabaseBackupWorker` (EP-DATA/us_012) with checksum verification, cold-storage tiering at 30 days, and re-backup on mismatch. Extends the `DataRetentionWorker` with audit log cold archival (export → S3 Glacier → remove hot row only on confirmed upload).

## Dependent Tasks
- `EP-DATA/us_012/task_001_db_backup_retention_policy.md` — `DatabaseBackupWorker` and `DataRetentionWorker` stubs exist.

## Impacted Components
- `server/PropelIQ.Api/Workers/DatabaseBackupWorker.cs` — MODIFY (extend)
- `server/PropelIQ.Api/Workers/DataRetentionWorker.cs` — MODIFY (extend)
- `server/PropelIQ.Api/Services/ColdStorageService.cs` — new

## Implementation Plan
1. `ColdStorageService.UploadAsync(byte[] data, string key)`:
   - Upload to S3-compatible bucket using AWS SDK or Supabase Storage client.
   - Compute SHA-256 of uploaded data; verify against `ETag` or re-download hash; on mismatch → throw + alert.
2. Extend `DatabaseBackupWorker` (runs 02:00 UTC):
   - Run `pg_dump` via `Process.Start`; pipe output through `AesGcm` encryption.
   - Call `ColdStorageService.UploadAsync`; on failure → SendGrid alert; retry once after 30 min via `Task.Delay`.
   - Move to cold tier (S3 Glacier lifecycle rule or explicit transition API call) for backups >30 days.
3. Extend `DataRetentionWorker` (runs 03:00 UTC):
   - Soft-delete patient records: `UPDATE patients SET deleted_at=NOW(), deletion_reason='retention_policy' WHERE discharge_date < NOW() - INTERVAL '10 years' AND deleted_at IS NULL`.
   - Audit log archival: select rows `WHERE action_timestamp < NOW() - INTERVAL '7 years'`; batch-export to S3 as NDJSON; confirm upload checksum; only then `DELETE FROM audit_logs WHERE id IN (...)`.
   - On cold storage failure → skip row deletion; log error; schedule retry.
4. Summary AppInsights metric: `retention.soft_deleted`, `retention.archived`, `backup.success`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Services/ColdStorageService.cs` | S3-compatible cold storage upload with checksum |
| MODIFY | `server/PropelIQ.Api/Workers/DatabaseBackupWorker.cs` | Add checksum verification + cold tier transition |
| MODIFY | `server/PropelIQ.Api/Workers/DataRetentionWorker.cs` | Add audit log cold archival |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Backup job success → encrypted file in remote bucket; checksum matches
- Backup checksum mismatch → alert fires; re-backup triggered
- Patient record >10 years → soft-deleted; no hard delete
- Audit log >7 years → NDJSON exported to cold storage; hot row removed only after upload confirmed
- Cold storage upload failure → hot row NOT deleted; retry scheduled

## Implementation Checklist
- [ ] Create `ColdStorageService` with upload + SHA-256 checksum verification
- [ ] Extend `DatabaseBackupWorker` with checksum check + cold-tier transition at 30 days
- [ ] Add failure alert + 30-min auto-retry to backup worker
- [ ] Extend `DataRetentionWorker` with audit log archival (batch NDJSON export to S3)
- [ ] Guard audit log hot deletion behind confirmed cold storage upload
- [ ] Emit AppInsights summary metrics after each worker run
