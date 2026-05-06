# Task - TASK_001

## Requirement Reference
- **User Story**: US_012 — Automated Database Backup & Data Retention Policies
- **Story Location**: `.propel/context/tasks/EP-DATA/us_012/us_012.md`
- **Acceptance Criteria**:
  - AC-1: Daily backup job at 02:00 UTC produces AES-256-encrypted compressed dump stored in a geographically distributed S3-compatible bucket with timestamp in filename.
  - AC-2: Restore procedure recovers database to within last 24 hours with all tables intact in <15 minutes.
  - AC-3: Patient records with `discharge_date > 10 years ago` soft-deleted nightly (`deleted_at = NOW()`); no hard deletes.
  - AC-4: `audit_logs` entries older than 7 years archived to cold storage; removed from hot DB; queryable via archive API.
  - AC-5: Backup job failure fires an ops team email alert and Application Insights `Critical` log entry.
- **Edge Cases**:
  - Cold storage unavailable: retry with exponential back-off (3 attempts); record stays in hot storage; alert fires.
  - Backup integrity: checksum computed at creation, verified post-transfer; mismatch triggers alert and re-upload.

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
| Backend | .NET / ASP.NET Core | 8 (LTS) |
| Database | PostgreSQL | 15+ |
| Object Storage | Supabase Storage / S3-compatible | Latest |
| Scheduler | .NET BackgroundService | 8 (LTS) |
| Encryption | AES-256 (System.Security.Cryptography) | .NET 8 |
| Monitoring | Application Insights | Latest |
| Email Alert | SendGrid API | v3 |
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
Implement two .NET `BackgroundService` workers: (1) `DatabaseBackupWorker` — runs at 02:00 UTC daily, executes `pg_dump`, AES-256-encrypts the output, computes SHA-256 checksum, uploads to S3-compatible bucket with timestamp filename, verifies checksum post-upload, alerts on failure. (2) `DataRetentionWorker` — runs nightly: soft-deletes patients discharged >10 years ago; archives `audit_logs` entries >7 years to cold storage bucket. Integrates with Application Insights and SendGrid for alerting.

## Dependent Tasks
- `EP-DATA/us_007/task_001_db_patient_staff_schema.md` — Core entities must exist.
- `EP-DATA/us_010/task_001_db_medcode_audit_conflict_schema.md` — AuditLog entity must exist for retention policy.
- `EP-TECH/us_006/task_001_be_monitoring_serilog.md` — Application Insights + alert plumbing must exist.

## Impacted Components
- `server/PropelIQ.Api/Workers/DatabaseBackupWorker.cs`
- `server/PropelIQ.Api/Workers/DataRetentionWorker.cs`
- `server/PropelIQ.Api/Services/StorageService.cs` — S3-compatible upload abstraction
- `server/PropelIQ.Api/Program.cs` — background service registration

## Implementation Plan
1. Create `StorageService.cs`: uploads a `Stream` to S3-compatible bucket; uses `AWSSDK.S3` (compatible with Supabase Storage S3 API); returns signed URL; computes SHA-256 pre/post upload and compares hashes.
2. Create `DatabaseBackupWorker.cs`: hosted service firing at 02:00 UTC via `PeriodicTimer`; runs `pg_dump` as external process; pipes output through `Aes.Create()` GCM encryption; calls `StorageService.UploadAsync`; verifies checksum; on failure sends SendGrid alert and logs `Critical` to Application Insights; schedules next run.
3. Create `DataRetentionWorker.cs`: hosted service running nightly at 03:00 UTC; queries patients with `discharge_date < NOW() - 10 years`, sets `deleted_at = NOW()`; queries `audit_logs` with `action_timestamp < NOW() - 7 years`, streams rows to cold storage JSON export, marks rows in a `archived_at` column; logs retention run summary.
4. Register both workers in `Program.cs` via `builder.Services.AddHostedService<DatabaseBackupWorker>()`.
5. Configure secrets: `Backup:S3BucketName`, `Backup:S3Region`, `Backup:EncryptionKey` via `IConfiguration`.

## Current Project State
```
server/PropelIQ.Api/
├── Workers/             ← Directory to create
├── Services/            ← Directory to create
├── Data/AppDbContext.cs
└── Program.cs
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Workers/DatabaseBackupWorker.cs` | Scheduled daily backup + AES-256 encrypt + S3 upload |
| CREATE | `server/PropelIQ.Api/Workers/DataRetentionWorker.cs` | Nightly patient soft-delete + audit log archival |
| CREATE | `server/PropelIQ.Api/Services/StorageService.cs` | S3-compatible upload with SHA-256 checksum verification |
| MODIFY | `server/PropelIQ.Api/Program.cs` | Register both BackgroundService workers |
| MODIFY | `server/PropelIQ.Api/PropelIQ.Api.csproj` | Add AWSSDK.S3 NuGet package |

## External References
- [.NET BackgroundService](https://learn.microsoft.com/en-us/dotnet/core/extensions/hosted-services)
- [pg_dump Reference](https://www.postgresql.org/docs/15/app-pgdump.html)
- [AES-GCM Encryption in .NET 8](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.aesgcm)
- [AWSSDK.S3 (compatible with Supabase Storage)](https://docs.supabase.com/docs/guides/storage/s3/authentication)
- [SendGrid .NET SDK](https://docs.sendgrid.com/for-developers/sending-email/v3-csharp-code-example)

## Build Commands
```bash
dotnet add server/PropelIQ.Api package AWSSDK.S3
dotnet add server/PropelIQ.Api package SendGrid
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] Trigger backup worker manually; verify encrypted dump file appears in S3 bucket with timestamp
- [ ] Verify SHA-256 checksum in S3 object metadata matches pre-upload hash
- [ ] Simulate restore from backup; confirm all tables intact in <15 minutes
- [ ] Seed a patient with `discharge_date` >10 years ago; run retention worker; confirm `deleted_at` set
- [ ] Seed audit log entry >7 years old; run retention worker; confirm archived and removed from hot DB
- [ ] Kill S3 endpoint; verify backup worker sends alert email and logs `Critical` to Application Insights

## Implementation Checklist
- [ ] Create `StorageService` with S3 upload + SHA-256 checksum verification
- [ ] Create `DatabaseBackupWorker` firing at 02:00 UTC via `PeriodicTimer`
- [ ] Implement `pg_dump` subprocess call + AES-256-GCM pipe encryption
- [ ] Implement checksum mismatch → re-upload + alert flow
- [ ] Create `DataRetentionWorker` firing at 03:00 UTC
- [ ] Implement patient soft-delete for records with `discharge_date > 10 years`
- [ ] Implement `audit_logs` archival for entries older than 7 years
- [ ] Register both workers in `Program.cs`
- [ ] Configure backup S3 secrets via `IConfiguration`; document in `.env.example`
