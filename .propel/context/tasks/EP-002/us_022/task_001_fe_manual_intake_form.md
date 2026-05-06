# Task - TASK_001

## Requirement Reference
- **User Story**: US_022 — Manual Intake Form Submission
- **Story Location**: `.propel/context/tasks/EP-002/us_022/us_022.md`
- **Acceptance Criteria**:
  - AC-1: Form has labelled fields: Chief Complaint (textarea), Symptom Duration (text + unit), Medications (repeating rows), Allergies (tag input), History (textarea).
  - AC-2: Missing Chief Complaint → inline "Chief complaint is required" without resetting other fields.
  - AC-3: Submit stores data in `extracted_data` with `extraction_confidence = 1.0`, `ai_model_version = 'manual'`.
  - AC-4: Editing saved form creates new `extracted_data` row (history preserved); UI updates within 1 second.
  - AC-5: "Switch to AI chat" retains current form data in session.
- **Edge Cases**:
  - 20+ medications: rows virtualized.
  - Fields >2000 chars: blocked with counter.

## Design References (Frontend Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **UI Impact** | Yes |
| **Figma URL** | N/A |
| **Wireframe Status** | PENDING |
| **Wireframe Type** | N/A |
| **Wireframe Path/URL** | TODO: Upload to `.propel/context/wireframes/Hi-Fi/wireframe-SCR-intake-form.[html\|png\|jpg]` or provide external URL |
| **Screen Spec** | N/A |
| **UXR Requirements** | N/A |
| **Design Tokens** | N/A |

## Applicable Technology Stack
| Layer | Technology | Version |
|-------|------------|---------|
| Frontend | React | 18.2+ |
| Frontend Styling | Tailwind CSS | 3.4+ |
| Form Library | React Hook Form | 7.x |
| Virtualization | @tanstack/react-virtual | 3.x |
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
Build the `ManualIntakeForm` React component with all five intake sections. Uses React Hook Form for validation and submission handling. Medication rows use `useFieldArray` with `@tanstack/react-virtual` for 20+ row virtualization. Character counters on textarea fields (max 2000). On valid submit, calls `POST /api/intake/manual` with extracted data. Pre-fills fields from `state.extractedData` passed from AI chat when switching modes.

## Dependent Tasks
- `EP-TECH/us_001/task_001_fe_frontend_scaffold.md` — React project must exist.
- `EP-002/us_022/task_002_be_manual_intake_api.md` — API endpoint must exist.

## Impacted Components
- `app/src/pages/IntakeFormPage.tsx`
- `app/src/components/ManualIntakeForm/ManualIntakeForm.tsx`
- `app/src/components/ManualIntakeForm/MedicationRow.tsx`
- `app/src/components/ManualIntakeForm/AllergyTagInput.tsx`
- `app/src/services/intakeService.ts` — new `submitManualIntake()`

## Implementation Plan
1. Install `@tanstack/react-virtual`: `npm install @tanstack/react-virtual`.
2. Create `AllergyTagInput.tsx`: controlled tag input; Enter key adds tag; × removes; renders tags as Tailwind chips.
3. Create `MedicationRow.tsx`: name (text), dose (text), frequency (select: daily/twice daily/as needed/other); used in `useFieldArray`.
4. Create `ManualIntakeForm.tsx`: React Hook Form with `useFieldArray` for `medications`; character counters on Chief Complaint and History textareas (`watch` + `length`); inline validation message for required Chief Complaint; virtualizes medication rows when count > 10; submit button calls `submitManualIntake()`; "Switch to AI chat" button navigates with form values in state.
5. Create `IntakeFormPage.tsx`: reads `location.state.extractedData` from navigation; passes as `defaultValues` to `ManualIntakeForm`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `app/src/pages/IntakeFormPage.tsx` | Intake form page with pre-fill from navigation state |
| CREATE | `app/src/components/ManualIntakeForm/ManualIntakeForm.tsx` | Full manual intake form |
| CREATE | `app/src/components/ManualIntakeForm/MedicationRow.tsx` | Medication entry row |
| CREATE | `app/src/components/ManualIntakeForm/AllergyTagInput.tsx` | Allergy tag input component |
| MODIFY | `app/src/services/intakeService.ts` | Add submitManualIntake() |
| MODIFY | `app/src/App.tsx` | Add `/intake/form` route |

## External References
- [React Hook Form useFieldArray](https://react-hook-form.com/docs/usefieldarray)
- [@tanstack/react-virtual Docs](https://tanstack.com/virtual/v3/docs/introduction)
- [React Hook Form Validation](https://react-hook-form.com/docs/useform/register#options)

## Build Commands
```bash
npm install @tanstack/react-virtual
npm run dev
```

## Implementation Validation Strategy
- [ ] All five intake sections render with correct labels
- [ ] Submit without Chief Complaint → inline error; other fields preserved
- [ ] Submit with all valid fields → API called; success state shown
- [ ] Add 20 medications → list virtualized; all rows submitted correctly
- [ ] Field >2000 chars → character counter turns red; submit blocked
- [ ] Pre-fill from AI extraction: fields populated from `location.state.extractedData`

## Implementation Checklist
- [ ] Install `@tanstack/react-virtual`
- [ ] Create `AllergyTagInput.tsx` with Enter-to-add and × to remove
- [ ] Create `MedicationRow.tsx` with name/dose/frequency fields
- [ ] Create `ManualIntakeForm.tsx` with `useFieldArray` + character counters + validation
- [ ] Virtualize medication rows above 10 with `@tanstack/react-virtual`
- [ ] Create `IntakeFormPage.tsx` with `location.state.extractedData` pre-fill
- [ ] Add `/intake/form` route and lazy-load
- [ ] **[UI Tasks - MANDATORY]** Validate UI matches wireframe before marking task complete (update when wireframe provided)
