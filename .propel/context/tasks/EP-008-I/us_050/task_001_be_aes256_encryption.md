# Task - TASK_001

## Requirement Reference
- **User Story**: US_050 — AES-256 Encryption for PII/PHI at Rest
- **Story Location**: `.propel/context/tasks/EP-008-I/us_050/us_050.md`
- **Acceptance Criteria**:
  - AC-1: Raw `email`, `phone`, `dob`, `demographics` columns → AES-256 ciphertext in PostgreSQL.
  - AC-2: Service layer decrypts transparently on read.
  - AC-3: Keys from Azure Key Vault / Doppler exclusively; no key in source code.
  - AC-4: Key rotation → re-encrypt all records in maintenance window; reads uninterrupted.
  - AC-5: Key vault unreachable → write fails with 503 "Encryption service unavailable".
- **Edge Cases**:
  - Index on encrypted email → use HMAC hash column for lookup; AES for storage.
  - Patient data export → decrypt on-the-fly; audit-logged.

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
| Encryption | AES-256-GCM (.NET `AesGcm`) | .NET 8 |
| Key Management | Azure Key Vault | SDK |
| Database | PostgreSQL | 15+ |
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
Implement `EncryptionService` using AES-256-GCM (authenticated encryption). Create a custom EF Core `ValueConverter<string, byte[]>` to transparently encrypt/decrypt PII fields. Add an HMAC-SHA256 hash shadow column for email index lookups. Load keys from Azure Key Vault via `Azure.Security.KeyVault.Secrets` SDK. Include a `KeyRotationWorker` for maintenance-window re-encryption.

## Dependent Tasks
- `EP-DATA/us_007/task_001_db_patient_staff_schema.md` — `Patient` entity with PII fields.

## Impacted Components
- `server/PropelIQ.Api/Services/EncryptionService.cs` — new
- `server/PropelIQ.Api/Infrastructure/PiiValueConverter.cs` — EF Core value converter
- `server/PropelIQ.Api/Workers/KeyRotationWorker.cs` — new

## Implementation Plan
1. `EncryptionService.Encrypt(plaintext)`:
   - Generate random 12-byte nonce; encrypt with `AesGcm`; prepend nonce to ciphertext bytes; Base64-encode.
   - On `CryptographicException` (key vault unreachable) → throw `EncryptionUnavailableException` → middleware returns 503.
2. `PiiValueConverter : ValueConverter<string, string>`:
   - `convertToProviderExpression` → `EncryptionService.Encrypt(v)`.
   - `convertFromProviderExpression` → `EncryptionService.Decrypt(v)`.
3. In `OnModelCreating`: apply `PiiValueConverter` to `Patient.Email`, `Patient.Phone`, `Patient.DateOfBirth`, `Patient.Demographics`.
4. Add `email_hash` shadow property: `HMAC-SHA256(email, hmacKey)` stored alongside; used for login lookup `WHERE email_hash = hmacOf(input)`.
5. Key management: `IKeyVaultKeyProvider` loads key from `AZURE_KEYVAULT_SECRET_NAME` at startup; cache in `IMemoryCache` with 5-min TTL; re-fetch on cache miss.
6. `KeyRotationWorker`: scheduled maintenance task; re-reads all `Patient` rows, decrypts with old key, re-encrypts with new; batch of 100 rows.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Services/EncryptionService.cs` | AES-256-GCM encrypt/decrypt |
| CREATE | `server/PropelIQ.Api/Infrastructure/PiiValueConverter.cs` | EF Core transparent encryption |
| CREATE | `server/PropelIQ.Api/Workers/KeyRotationWorker.cs` | Batch re-encryption for key rotation |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- Insert patient → `email` column in DB is ciphertext; decrypted on retrieval
- Login lookup uses `email_hash` column (not encrypted email)
- Key vault unreachable → write returns 503
- Key rotation → all rows re-encrypted; reads continue during rotation

## Implementation Checklist
- [ ] Implement `EncryptionService` with AES-256-GCM and 12-byte random nonce
- [ ] Create `PiiValueConverter` and apply to all PII columns in `OnModelCreating`
- [ ] Add `email_hash` shadow column for index-compatible lookups
- [ ] Load encryption key from Azure Key Vault; cache with 5-min TTL
- [ ] Fail fast with 503 when key vault is unreachable during writes
- [ ] Implement `KeyRotationWorker` with batch re-encryption
