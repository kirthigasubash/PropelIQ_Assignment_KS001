# Task - TASK_002

## Requirement Reference
- **User Story**: US_022 — Manual Intake Form Submission
- **Story Location**: `.propel/context/tasks/EP-002/us_022/us_022.md`
- **Acceptance Criteria**:
  - AC-3: Stores data in `extracted_data` with `extraction_confidence = 1.0`, `ai_model_version = 'manual'`.
  - AC-4: Re-edit creates new `extracted_data` row; history preserved.
- **Edge Cases**:
  - Missing required fields: HTTP 400 with field-level validation errors.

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
| ORM | Entity Framework Core | 8.x |
| Database | PostgreSQL | 15+ |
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
Implement `POST /api/intake/manual` endpoint that accepts structured intake data, validates required fields (Chief Complaint), persists a new `ExtractedData` row with `extraction_confidence = 1.0` and `ai_model_version = 'manual'`. Re-submissions always INSERT a new row (edit history preserved, no UPDATE). Returns the new row ID with 201.

## Dependent Tasks
- `EP-DATA/us_009/task_001_db_clinical_document_schema.md` — `ExtractedData` entity must exist.

## Impacted Components
- `server/PropelIQ.Api/Controllers/IntakeController.cs`
- `server/PropelIQ.Api/Services/ManualIntakeService.cs`
- `server/PropelIQ.Api/DTOs/ManualIntakeRequestDto.cs`

## Implementation Plan
1. Create `ManualIntakeRequestDto.cs`: `PatientId (Guid, required)`, `ChiefComplaint (string, required, max 2000)`, `SymptomDuration (string)`, `Medications (List<MedicationEntryDto>)`, `Allergies (List<string>)`, `MedicalHistory (string, max 2000)`.
2. Create `ManualIntakeService.SubmitAsync(dto)`: maps DTO to `ExtractedData` entity; sets `Vitals = null`, `Medications = JSON`, `Conditions = JSON`, `ExtractionConfidence = 1.0`, `AiModelVersion = "manual"`; always INSERTs (never updates); returns new entity ID.
3. Create `POST /api/intake/manual` in `IntakeController`: validates DTO; delegates to `ManualIntakeService`; returns 201 with `{extractedDataId}`.
4. Add Data Annotations validation: `[Required]`, `[MaxLength(2000)]` on DTO fields; ASP.NET Core model binding returns 400 with field-level errors automatically.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| MODIFY | `server/PropelIQ.Api/Controllers/IntakeController.cs` | Add POST /api/intake/manual |
| CREATE | `server/PropelIQ.Api/Services/ManualIntakeService.cs` | Manual intake persistence service |
| CREATE | `server/PropelIQ.Api/DTOs/ManualIntakeRequestDto.cs` | Request DTO with validation attributes |
| CREATE | `server/PropelIQ.Api/DTOs/MedicationEntryDto.cs` | Nested medication DTO |

## External References
- [ASP.NET Core Model Validation](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-8.0)
- [EF Core Add + SaveChanges (INSERT only)](https://learn.microsoft.com/en-us/ef/core/saving/basic)

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] POST valid intake → 201 with `extractedDataId`; DB row has `extraction_confidence = 1.0`, `ai_model_version = 'manual'`
- [ ] POST without `chiefComplaint` → 400 with field-level error message
- [ ] POST twice for same patient → two separate `extracted_data` rows created
- [ ] Medications serialized correctly as JSON in `extracted_data.medications`

## Implementation Checklist
- [ ] Create `ManualIntakeRequestDto` with required Chief Complaint + max-length annotations
- [ ] Create `ManualIntakeService.SubmitAsync` always inserting new `ExtractedData` row
- [ ] Add `POST /api/intake/manual` endpoint to `IntakeController`
- [ ] Verify ASP.NET Core returns 400 + field errors on validation failure
