# Requirements Specification

## Feature Goal
Develop a unified, standalone healthcare platform that combines patient-centric appointment booking with a "Trust-First" clinical intelligence engine to reduce no-show rates and automate clinical data extraction from unstructured reports.

## Business Justification
- Business value: Reduces no-show rates by up to 15%, cuts clinical prep time from 20 minutes to 2 minutes, improves operational efficiency and patient satisfaction.
- Integration: Bridges disconnected booking and clinical data processes.
- Problems solved: High no-show rates due to complex booking, manual data extraction bottleneck for staff and providers.

## Feature Scope
User-visible behavior: Patients book appointments with dynamic slot swap, choose AI or manual intake, upload clinical documents. Staff manage walk-ins, mark arrivals. Admins manage users. Technical: Data aggregation, ICD-10/CPT mapping, reminders, calendar sync.

### Success Criteria
- [ ] Reduce baseline no-show rate demonstrably.
- [ ] Decrease staff administrative time per appointment.
- [ ] High volume of patient dashboards created and appointments booked.
- [ ] AI-Human Agreement Rate >98% for clinical data and codes.
- [ ] Quantifiable "Critical Conflicts Identified" to prevent safety risks.

## Functional Requirements
- FR-001: [DETERMINISTIC] System MUST allow patients to book appointments and select a preferred unavailable slot for automatic swap if it becomes available.
- FR-002: [HYBRID] System MUST provide flexible patient intake allowing choice between AI-assisted conversational input or manual form, with easy edits.
- FR-003: [DETERMINISTIC] System MUST perform soft validation of insurance name and ID against predefined dummy records.
- FR-004: [AI-CANDIDATE] System MUST ingest uploaded historical documents and post-visit notes to generate a unified, verified 360-degree patient view.
- FR-005: [AI-CANDIDATE] System MUST extract ICD-10 and CPT codes from aggregated patient data.
- FR-006: [DETERMINISTIC] System MUST send automated multi-channel reminders (SMS/Email) and sync with Google/Outlook calendars.
- FR-007: [DETERMINISTIC] System MUST generate and email appointment details as PDF after booking.
- FR-008: [DETERMINISTIC] System MUST restrict walk-in bookings and arrival marking to staff only.
- FR-009: [HYBRID] System MUST aggregate multiple documents, de-duplicate data, and highlight critical conflicts for staff verification.
- FR-010: [DETERMINISTIC] System MUST enforce role-based access control with immutable audit logging.

## Use Case Analysis

### Actors & System Boundary
- Primary Actor: Patient - Books appointments, uploads data, receives reminders.
- Secondary Actor: Staff - Manages walk-ins, marks arrivals, handles queues.
- System Actor: Admin - Manages users.

### Use Case Specifications

#### UC-001: Patient Appointment Booking
- **Actor(s)**: Patient
- **Goal**: Book an appointment with preferred slot option.
- **Preconditions**: Patient has account or creates one.
- **Success Scenario**:
  1. Patient selects available slot and preferred slot.
  2. System books available slot and monitors preferred.
  3. If preferred opens, system swaps and notifies.
- **Extensions/Alternatives**:
  - 2a. Preferred slot not available, remains on waitlist.
- **Postconditions**: Appointment booked, PDF emailed.

##### Use Case Diagram
```plantuml
@startuml
actor Patient
Patient -> System: Request booking
System -> Patient: Show slots
Patient -> System: Select slots
System -> Patient: Confirm booking
@enduml
```

#### UC-002: Clinical Data Upload and Aggregation
- **Actor(s)**: Patient
- **Goal**: Upload documents for data extraction.
- **Preconditions**: Patient logged in.
- **Success Scenario**:
  1. Patient uploads documents.
  2. System aggregates and extracts data.
  3. System generates 360-view with codes.
- **Extensions/Alternatives**:
  - 2a. Conflicts detected, highlight for verification.
- **Postconditions**: Unified patient view available.

##### Use Case Diagram
```plantuml
@startuml
actor Patient
Patient -> System: Upload documents
System -> System: Aggregate data
System -> Patient: Display 360-view
@enduml
```

#### UC-003: Staff Walk-in Management
- **Actor(s)**: Staff
- **Goal**: Handle walk-in bookings and arrivals.
- **Preconditions**: Staff logged in.
- **Success Scenario**:
  1. Staff creates walk-in booking.
  2. Staff marks patient as arrived.
- **Extensions/Alternatives**:
  - 1a. Create account if needed.
- **Postconditions**: Walk-in processed.

##### Use Case Diagram
```plantuml
@startuml
actor Staff
Staff -> System: Create walk-in
System -> Staff: Confirm
Staff -> System: Mark arrived
@enduml
```

#### UC-004: Automated Clinical Extraction
- **Actor(s)**: System (triggered by upload)
- **Goal**: Extract and code clinical data.
- **Preconditions**: Documents uploaded.
- **Success Scenario**:
  1. System processes documents.
  2. Extracts vitals, history, meds.
  3. Maps ICD-10/CPT.
- **Extensions/Alternatives**:
  - 2a. Low confidence, flag for review.
- **Postconditions**: Coded data available.

##### Use Case Diagram
```plantuml
@startuml
actor System
System -> System: Process uploads
System -> System: Extract and code
System -> Staff: Notify completion
@enduml
```

## Risks & Mitigations
- HIPAA compliance breaches: Implement strict encryption, RBAC, audit logs.
- AI inaccuracy in coding: Human verification, >98% agreement target.
- High no-show if reminders fail: Multi-channel reminders, calendar sync.
- Data conflicts undetected: Highlight conflicts explicitly.
- Scalability on free hosting: Optimize for low-cost infra.

## Constraints & Assumptions
- Hosting on free platforms only (Netlify, Vercel, etc.), no paid cloud.
- Use open-source stacks: React/Angular, .NET/Java, PostgreSQL.
- No payment integration, EHR bi-directional sync.
- Patients cannot self-check-in.
- Assume predefined dummy insurance records for validation.