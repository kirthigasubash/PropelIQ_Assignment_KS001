# Design Modelling

## UML Models Overview

This document provides comprehensive UML diagrams that visualize the unified healthcare platform architecture, components, and behavioral flows. The diagrams complement both spec.md (functional requirements and use cases) and design.md (non-functional requirements, technology stack, and architectural decisions).

**Navigation Guide:**
- **Architectural Views**: System context, component breakdown, deployment targets, data flow, entity relationships, and AI pipeline architecture.
- **Sequence Diagrams**: One per use case (UC-001 through UC-004), detailing actor-system interactions, message flows, and data processing sequences.
- **AI Diagrams**: RAG pipeline visualization and AI-enabled sequence flows for document extraction and intake.

These models ensure alignment between requirements, design decisions, and implementation targets. All diagrams follow UML 2.0 standards with Mermaid (for components, data models, sequences) and PlantUML (for system context and data flow).

---

## Architectural Views

### System Context Diagram

```plantuml
@startuml Healthcare_System_Context
!define AWSPUML https://raw.githubusercontent.com/awslabs/aws-icons-for-plantuml/v14.0/dist
!include AWSPUML/AmazonWebservices.C4.puml

LAYOUT_WITH_LEGEND()

note as N1
**System: Unified Healthcare Platform**
- Patient appointment booking with dynamic slot swap
- Clinical data extraction from multi-format documents (PDF/JPG/PNG/DOCX)
- AI-assisted intake and medical code mapping (ICD-10/CPT)
- HIPAA-compliant multi-channel reminders
- Staff walk-in management and queue control
- Immutable audit logging for compliance
end note

' External Actors and Systems
actor Patient as P
actor Staff as S
actor Provider as PR
system "Google Calendar API" as GC
system "Outlook Calendar API" as OC
system "SendGrid (Email)" as SG
system "Twilio (SMS)" as TW
system "Azure OpenAI" as AOI

' System Boundary
package "Unified Healthcare Platform" {
    system "Frontend Portal\n(React + Vercel)" as FE
    system "Backend API\n(.NET + Railway)" as API
    system "PostgreSQL Database\n(Supabase)" as DB
    system "Redis Cache\n(Upstash)" as CACHE
    system "AI Orchestration\n(LangChain)" as AI_ORCH
}

' Relationships
P -->|Book appointments, Upload documents, Receive reminders| FE
S -->|Manage walk-ins, Mark arrivals, Verify codes| FE
PR -->|View notifications| FE

FE -->|REST API calls| API
API -->|Query/Update| DB
API -->|Cache read/write| CACHE
API -->|Async jobs| AI_ORCH

AI_ORCH -->|LLM calls| AOI
API -->|Send email| SG
API -->|Send SMS| TW
API -->|Sync appointments| GC
API -->|Sync appointments| OC
DB -->|Retrieve documents\nfor extraction| AI_ORCH

note as N2
**Data Flows:**
1. Patient login → Booking → Reminder SMS/Email
2. Document upload → RAG extraction → AI coding
3. Staff walk-in → Queue management → Audit log
4. Calendar sync (Google/Outlook)
end note

@enduml
```

### Component Architecture Diagram

```mermaid
graph TB
    subgraph "Client Layer"
        REACT["React Frontend<br/>- Appointment Booking UI<br/>- Patient Dashboard<br/>- Staff Dashboard<br/>- AI Intake Form<br/>- Document Upload<br/>- Conflict Resolution UI"]
        MOBILE["Responsive Web Design<br/>- Mobile-optimized<br/>- Offline support via localStorage"]
    end

    subgraph "API Layer - .NET 8 ASP.NET Core"
        AUTH["Auth Controller<br/>- OpenID Connect<br/>- JWT tokens<br/>- Role-based access"]
        APPT["Appointment Service<br/>- Booking logic<br/>- Preferred slot swap<br/>- Waitlist management"]
        DOCUMENT["Document Service<br/>- Upload handling<br/>- Multi-format validation<br/>- Virus scanning"]
        INTAKE["Intake Service<br/>- Conversational flow<br/>- Form submission<br/>- Validation & mapping"]
        REMINDER["Reminder Service<br/>- Email orchestration<br/>- SMS dispatch<br/>- Calendar sync"]
        AI_MGMT["AI Management<br/>- Prompt engineering<br/>- Response validation<br/>- Confidence scoring"]
        AUDIT["Audit Service<br/>- Log ingestion<br/>- Immutable storage<br/>- Query interface"]
    end

    subgraph "Processing Layer"
        LANGCHAIN["LangChain Orchestration<br/>- Document chunking<br/>- Embedding generation<br/>- Retrieval logic<br/>- Re-ranking"]
        CODE_MAP["Code Mapping Service<br/>- ICD-10 lookup<br/>- CPT suggestion<br/>- Confidence threshold"]
        CONFLICT["Conflict Detection<br/>- Drug-drug interaction<br/>- Allergy flagging<br/>- De-duplication"]
    end

    subgraph "Data Layer"
        POSTGRES["PostgreSQL 15+<br/>- Patient profiles<br/>- Appointments<br/>- Documents<br/>- Clinical data<br/>- Audit logs"]
        PGVECTOR["pgvector Extension<br/>- Embeddings storage<br/>- Vector search<br/>- Similarity queries"]
        REDIS["Redis Cache<br/>- Session cache<br/>- Slot cache<br/>- Embedding cache<br/>- Rate limiting"]
    end

    subgraph "External Services"
        AZURE["Azure OpenAI<br/>- GPT-4 Turbo<br/>- Embeddings<br/>- HIPAA-eligible"]
        EMAIL["SendGrid API<br/>- Transactional email<br/>- Template engine"]
        SMS["Twilio API<br/>- SMS dispatch<br/>- Retry logic"]
        CALENDAR["Google/Outlook APIs<br/>- Event sync<br/>- Bidirectional"]
    end

    REACT --> AUTH
    REACT --> APPT
    REACT --> DOCUMENT
    REACT --> INTAKE
    MOBILE --> AUTH

    AUTH --> AUDIT
    APPT --> POSTGRES
    APPT --> REDIS
    APPT --> REMINDER
    
    DOCUMENT --> LANGCHAIN
    LANGCHAIN --> PGVECTOR
    LANGCHAIN --> AI_MGMT
    
    INTAKE --> AI_MGMT
    AI_MGMT --> AZURE
    
    LANGCHAIN --> CODE_MAP
    CODE_MAP --> POSTGRES
    
    CODE_MAP --> CONFLICT
    CONFLICT --> POSTGRES
    
    REMINDER --> EMAIL
    REMINDER --> SMS
    REMINDER --> CALENDAR
    EMAIL --> EMAIL
    SMS --> SMS
    CALENDAR --> CALENDAR
    
    POSTGRES --> REDIS
    PGVECTOR --> POSTGRES
    
    AUDIT --> POSTGRES

    style REACT fill:#61dafb,stroke:#000,color:#000
    style AUTH fill:#512bd4,stroke:#000,color:#fff
    style AZURE fill:#0078d4,stroke:#000,color:#fff
    style POSTGRES fill:#336791,stroke:#000,color:#fff
```

### Deployment Architecture Diagram

```plantuml
@startuml Healthcare_Deployment
!define AWSPUML https://raw.githubusercontent.com/awslabs/aws-icons-for-plantuml/v14.0/dist

package "Client Tier (Global CDN)" {
    component [Vercel CDN] as VERCEL_CDN
    component [React SPA] as REACT_SPA
    REACT_SPA --|> VERCEL_CDN
}

package "API Tier (Compute)" {
    component [Railway Container] as RAILWAY
    component [.NET 8 API] as DOTNET_API
    component [Load Balancer] as LB
    DOTNET_API --|> RAILWAY
    RAILWAY --|> LB
}

package "Cache Tier (Serverless)" {
    component [Upstash Redis] as REDIS
    REDIS : Serverless, auto-scaling
}

package "Data Tier (Managed Database)" {
    component [Supabase (PostgreSQL 15+)] as SUPABASE
    database [PostgreSQL\nwith pgvector] as POSTGRES_DB
    POSTGRES_DB --|> SUPABASE
}

package "AI Services" {
    component [Azure OpenAI] as AZURE_OPENAI
    AZURE_OPENAI : model: GPT-4 Turbo
    AZURE_OPENAI : region: East US
}

package "Integration Services" {
    component [SendGrid] as SENDGRID
    component [Twilio] as TWILIO
    component [Google Calendar] as GCAL
    component [Outlook Calendar] as OCAL
}

package "Monitoring & Observability" {
    component [Application Insights] as APP_INSIGHTS
    component [Serilog Logging] as SERILOG
    SERILOG --|> SUPABASE
}

VERCEL_CDN --|> LB : HTTPS
LB --|> REDIS : Connection Pool
LB --|> SUPABASE : Connection Pool
LB --|> AZURE_OPENAI : REST API
LB --|> SENDGRID : REST API
LB --|> TWILIO : REST API
LB --|> GCAL : OAuth2
LB --|> OCAL : OAuth2
LB --|> APP_INSIGHTS : Telemetry
LB --|> SERILOG : Structured Logs

note as N1
**Infrastructure Characteristics:**
- **Frontend**: Vercel (Global CDN, 99.99% uptime)
- **Backend**: Railway (Free tier with 10GB storage, auto-scaling containers)
- **Database**: Supabase (PostgreSQL managed, automated backups, HIPAA-ready)
- **Cache**: Upstash (Serverless Redis, pay-per-request)
- **AI**: Azure OpenAI (HIPAA-eligible, Regional deployment)
- **Monitoring**: Application Insights + Serilog (immutable audit logs)
- **Cost**: Free-tier friendly with volume discounting
end note

@enduml
```

### Data Flow Diagram

```plantuml
@startuml Healthcare_DataFlow

skinparam backgroundColor #FEFEFE

actor Patient as PAT
actor Staff as STF
process "Appointment Booking" as APPT_PROC
process "Document Extraction" as DOC_PROC
process "Clinical Coding" as CODE_PROC
process "Reminder Dispatch" as REM_PROC
database "Patient Profiles" as PATIENT_DB
database "Appointments" as APPT_DB
database "Documents\n(Raw Storage)" as DOC_STORE
database "Extracted Data" as EXTRACT_DB
database "Medical Codes" as CODE_DB
database "Audit Logs" as AUDIT_DB
external "Email/SMS Service" as EMAIL_SMS
external "Calendar Sync" as CAL_SYNC

' Appointment Flow
PAT -->|1. Provide details| APPT_PROC
APPT_PROC -->|2. Validate| PATIENT_DB
APPT_PROC -->|3. Check slots| APPT_DB
APPT_PROC -->|4. Book appointment| APPT_DB
APPT_PROC -->|5. Log action| AUDIT_DB
APPT_PROC -->|6. Notify| EMAIL_SMS
APPT_PROC -->|7. Sync| CAL_SYNC

' Document Upload Flow
PAT -->|1. Upload document| DOC_STORE
DOC_STORE -->|2. Trigger extraction job| DOC_PROC
DOC_PROC -->|3. Parse document| DOC_STORE
DOC_PROC -->|4. Extract structured data| EXTRACT_DB
DOC_PROC -->|5. Store confidence scores| EXTRACT_DB
EXTRACT_DB -->|6. Update patient profile| PATIENT_DB

' Clinical Coding Flow
EXTRACT_DB -->|1. Retrieved extracted data| CODE_PROC
CODE_PROC -->|2. Map to codes| CODE_DB
CODE_PROC -->|3. Flag conflicts| CODE_DB
CODE_PROC -->|4. Log operations| AUDIT_DB
CODE_DB -->|5. Present to staff| STF

' Staff Involvement
STF -->|1. Verify codes| CODE_DB
STF -->|2. Mark as arrived| APPT_DB
STF -->|3. Resolve conflicts| EXTRACT_DB

' Compliance & Audit
PATIENT_DB -->|Immutable copy| AUDIT_DB
APPT_DB -->|Immutable copy| AUDIT_DB
CODE_DB -->|Immutable copy| AUDIT_DB

' Reminders
APPT_DB -->|1. Retrieve appointment| REM_PROC
PATIENT_DB -->|2. Get contact info| REM_PROC
REM_PROC -->|3. Send SMS| EMAIL_SMS
REM_PROC -->|4. Send Email| EMAIL_SMS
REM_PROC -->|5. Log sent| AUDIT_DB

note as N1
**Data Transformations:**
- Document OCR: Image → Text
- Clinical NLP: Text → Structured data (vitals, meds, conditions)
- ICD-10/CPT Mapping: Extracted text → Medical codes
- De-duplication: Multiple documents → Unified patient view
- Conflict detection: Data comparison → Flag list
end note

@enduml
```

### Logical Data Model (ERD)

```mermaid
erDiagram
    PATIENT ||--o{ APPOINTMENT : schedules
    PATIENT ||--o{ CLINICAL_DOCUMENT : uploads
    PATIENT ||--o{ EXTRACTED_DATA : has
    PATIENT ||--o{ MEDICAL_CODE : assigned
    PATIENT ||--o{ AUDIT_LOG : acts_in
    
    APPOINTMENT ||--o{ AUDIT_LOG : logged_in
    CLINICAL_DOCUMENT ||--o{ EXTRACTED_DATA : produces
    CLINICAL_DOCUMENT ||--o{ AUDIT_LOG : logged_in
    EXTRACTED_DATA ||--o{ MEDICAL_CODE : generates
    EXTRACTED_DATA ||--o{ AUDIT_LOG : logged_in
    EXTRACTED_DATA ||--o{ DATA_CONFLICT : has
    
    MEDICAL_CODE ||--o{ AUDIT_LOG : logged_in
    MEDICAL_CODE }o--|| STAFF : verified_by
    
    STAFF ||--o{ APPOINTMENT : manages
    STAFF ||--o{ AUDIT_LOG : performs
    
    SESSION ||--|| STAFF : associated_with
    
    DATA_CONFLICT ||--o{ AUDIT_LOG : logged_in

    PATIENT {
        string id PK
        string email UK
        string phone
        date dob
        string insurance_id
        json demographics
        string account_status
        timestamp created_at
        timestamp updated_at
    }

    APPOINTMENT {
        string id PK
        string patient_id FK
        string staff_id FK
        timestamp slot_time
        string status
        timestamp preferred_slot_time
        timestamp swap_timestamp
        timestamp created_at
    }

    CLINICAL_DOCUMENT {
        string id PK
        string patient_id FK
        timestamp upload_time
        string file_path
        string document_type
        string extraction_status
        string file_hash
        timestamp created_at
    }

    EXTRACTED_DATA {
        string id PK
        string patient_id FK
        string document_id FK
        json vitals
        json medications
        json conditions
        decimal extraction_confidence
        string ai_model_version
        timestamp created_at
    }

    MEDICAL_CODE {
        string id PK
        string patient_id FK
        string icd10_code
        string cpt_code
        string source_document_id FK
        decimal ai_confidence_score
        boolean staff_verified
        string verified_by_id FK
        timestamp verification_timestamp
    }

    STAFF {
        string id PK
        string email UK
        string role
        timestamp last_login
        json permissions
        string status
    }

    SESSION {
        string id PK
        string staff_id FK
        string session_token
        timestamp login_timestamp
        timestamp last_activity
        integer timeout_minutes
    }

    AUDIT_LOG {
        string id PK
        string user_id FK
        string action_type
        string resource_id
        string resource_type
        timestamp action_timestamp
        string ip_address
        string outcome
        string immutable_hash
    }

    DATA_CONFLICT {
        string id PK
        string patient_id FK
        string conflicting_fields
        string severity_level
        string resolution_status
        timestamp created_at
        timestamp resolved_at
    }
```

### AI Architecture Diagram - RAG Pipeline

```plantuml
@startuml Healthcare_RAG_Pipeline

title "RAG Pipeline Architecture for Clinical Document Extraction"

package "Document Ingestion Phase" {
    component [Patient Upload] as UPLOAD
    component [Format Detection] as FORMAT
    component [OCR Processing\n(Tesseract/Azure CV)] as OCR
    component [Text Extraction] as TEXT_EXTRACT
}

package "Embedding & Indexing Phase" {
    component [Document Chunking\n(512 tokens, 10% overlap)] as CHUNKING
    component [text-embedding-3-small] as EMBEDDING_MODEL
    component [pgvector Storage] as PGVECTOR
    component [Metadata Indexing\n(doc_id, page, chunk_idx)] as METADATA
}

package "Retrieval & Re-ranking Phase (Runtime)" {
    component [Query Encoding] as QUERY_ENC
    component [Vector Similarity Search] as SIMILARITY
    component [Top-K Retrieval\n(K=5, similarity ≥0.75)] as TOP_K
    component [MMR Re-ranking] as MMR
    component [Context Assembly] as CONTEXT_ASM
}

package "Generation & Guardrails Phase" {
    component [Prompt Redaction\n(Remove PII)] as REDACT
    component [Token Budget Check\n(4,000 token limit)] as TOKEN_CHECK
    component [Azure OpenAI GPT-4] as LLM
    component [Output Validation\n(Schema, confidence)] as VALIDATE
    component [Citation Generation\n(Page numbers)] as CITATION
}

package "Post-Processing Phase" {
    component [Fallback Trigger\n(Confidence check)] as FALLBACK_CHECK
    component [Confidence Scoring] as CONFIDENCE
    component [Conflict Detection] as CONFLICT_DET
    component [Staff Verification Queue] as VERIFY_QUEUE
}

' Ingestion Flow
UPLOAD --|> FORMAT
FORMAT --|> OCR
OCR --|> TEXT_EXTRACT

' Indexing Flow
TEXT_EXTRACT --|> CHUNKING
CHUNKING --|> EMBEDDING_MODEL
EMBEDDING_MODEL --|> PGVECTOR
CHUNKING --|> METADATA

' Retrieval Flow (User Query)
QUERY_ENC --|> SIMILARITY
SIMILARITY --|> PGVECTOR
PGVECTOR --|> TOP_K
TOP_K --|> MMR
MMR --|> CONTEXT_ASM

' Generation Flow
CONTEXT_ASM --|> REDACT
REDACT --|> TOKEN_CHECK
TOKEN_CHECK --|> LLM
LLM --|> VALIDATE
LLM --|> CITATION

' Post-processing
VALIDATE --|> FALLBACK_CHECK
FALLBACK_CHECK --|> CONFIDENCE
CONFIDENCE --|> CONFLICT_DET
CONFLICT_DET --|> VERIFY_QUEUE

note as N1
**RAG Configuration:**
- Chunk size: 512 tokens (prevents context loss)
- Overlap: 10% (maintains context continuity)
- Similarity threshold: 0.75 (high confidence)
- Top-K: 5 chunks (balanced coverage)
- Fallback trigger: confidence < 70% → manual form
- Token budget: 4,000 tokens/request (GPT-4 Turbo efficiency)
end note

note as N2
**PII Redaction Rules:**
- Remove patient names → PATIENT_FIRST_NAME, PATIENT_LAST_NAME
- Remove SSN → SSN_REDACTED
- Remove MRN → MRN_REDACTED
- Remove phone numbers → PHONE_REDACTED
- Preserve medical content (vitals, conditions, meds)
end note

@enduml
```

### AI Architecture Diagram - Conversational Intake Flow

```plantuml
@startuml Healthcare_Conversational_Intake

title "Conversational Patient Intake with AI"

actor Patient as PT

component [Patient Intake Frontend\n(React Component)] as INTAKE_UI

component [Intake Service\n(.NET)] as INTAKE_SVC

component [Conversational Engine\n(LangChain)] as CONV_ENGINE

component [State Management\n(Session Storage)] as STATE_MGR

component [PII Redaction Middleware] as REDACT_MW

component [Azure OpenAI\n(GPT-4 Turbo)] as CONV_LLM

database [Extracted Intake Data] as INTAKE_DB

component [Validation & Mapping] as VALIDATION

component [Manual Form Fallback] as FALLBACK_FORM

component [Clinical Review Queue] as REVIEW_QUEUE

' User Interaction
PT -->|1. Start intake| INTAKE_UI
INTAKE_UI -->|2. Send first message| INTAKE_SVC

' First Turn
INTAKE_SVC -->|3. Create session| STATE_MGR
INTAKE_SVC -->|4. Stage system prompt| CONV_ENGINE
CONV_ENGINE -->|5. Generate greeting question| CONV_LLM
CONV_LLM -->|6. Return AI response| CONV_ENGINE
CONV_ENGINE -->|7. Display question| INTAKE_UI

' Multi-turn Conversation
PT -->|8. Answer question| INTAKE_UI
INTAKE_UI -->|9. Send response + context| INTAKE_SVC
INTAKE_SVC -->|10. Redact PII| REDACT_MW
REDACT_MW -->|11. Pass to conversation engine| CONV_ENGINE
CONV_ENGINE -->|12. Maintain conversation history| STATE_MGR
CONV_ENGINE -->|13. Call model for next question| CONV_LLM
CONV_LLM -->|14. Return next question| CONV_ENGINE
CONV_ENGINE -->|15. Score confidence| CONV_ENGINE

' Confidence Check
alt Confidence ≥ 70%
    CONV_ENGINE -->|16a. Continue dialogue| CONV_ENGINE
    CONV_ENGINE --|> INTAKE_UI
else Confidence < 70%
    CONV_ENGINE -->|16b. Trigger fallback| FALLBACK_FORM
    FALLBACK_FORM -->|16c. Display manual form| INTAKE_UI
    PT -->|16d. Fill form manually| INTAKE_UI
end

' Intake Completion
CONV_ENGINE -->|17. Extract structured data| VALIDATION
VALIDATION -->|18. Map to fields| VALIDATION
VALIDATION -->|19. Store results| INTAKE_DB
INTAKE_DB -->|20. Queue for review| REVIEW_QUEUE
REVIEW_QUEUE -->|21. Notify staff| INTAKE_UI

note as N1
**Conversational Features:**
- Dynamic question generation (5-7 questions typical)
- Extracts: chief complaint, symptom duration, current meds, allergies, medical history
- Confidence tracking per question
- Fallback to structured form if confidence < 70%
- All inputs redacted before LLM (names, SSN, MRN)
- Results flagged for staff review (HYBRID human-in-loop)
end note

note as N2
**PII Handling:**
1. Capture raw input from patient
2. Redact before LLM: strip names, SSN, MRN, phone
3. Model receives: "Patient reports [X] symptom for [Y] days"
4. Store unredacted data locally only (encrypted database)
5. Audit log sanitized prompts only
end note

@enduml
```

### AI Architecture Diagram - Clinical Code Mapping (Tool Calling)

```plantuml
@startuml Healthcare_Code_Mapping

title "AI-Assisted Medical Code Mapping with Tool Calling"

component [Extracted Clinical Data\n(from RAG pipeline)] as EXTRACTED

component [Code Mapping Service] as MAPPING_SVC

component [Prompt Engineering\n(Clinical Context)] as PROMPT_ENG

component [Azure OpenAI\n(GPT-4 + tool_choice)] as TOOL_LLM

component [ICD-10 Code Tool\n(Deterministic Lookup)] as ICD10_TOOL

component [CPT Code Tool\n(Procedure Mapping)] as CPT_TOOL

component [Confidence Calculator] as CONFIDENCE_CALC

database [ICD-10 Master Data] as ICD10_DB

database [CPT Master Data] as CPT_DB

database [Suggested Codes\n(for staff review)] as SUGGESTED_CODES

component [Conflict Detection\n(Drug interactions, duplicates)] as CONFLICT_DET

component [Staff Verification UI] as STAFF_UI

' Primary Flow
EXTRACTED -->|1. Send vitals, meds, conditions| MAPPING_SVC
MAPPING_SVC -->|2. Build clinical context prompt| PROMPT_ENG
PROMPT_ENG -->|3. Define tools (ICD-10, CPT)| PROMPT_ENG
PROMPT_ENG -->|4. Call LLM with tools| TOOL_LLM

' Tool Calling
TOOL_LLM -->|5. Invoke ICD-10 tool| ICD10_TOOL
ICD10_TOOL -->|6. Query master data| ICD10_DB
ICD10_DB -->|7. Return code options| ICD10_TOOL
ICD10_TOOL -->|8. Score confidence| CONFIDENCE_CALC

TOOL_LLM -->|9. Invoke CPT tool| CPT_TOOL
CPT_TOOL -->|10. Query master data| CPT_DB
CPT_DB -->|11. Return code options| CPT_TOOL
CPT_TOOL -->|12. Score confidence| CONFIDENCE_CALC

' Filtering
alt ICD-10 Confidence >= 90%
    CONFIDENCE_CALC -->|13a. Suggest code| SUGGESTED_CODES
else
    CONFIDENCE_CALC -->|13b. Flag for review| SUGGESTED_CODES
end

alt CPT Confidence >= 85%
    CONFIDENCE_CALC -->|14a. Suggest code| SUGGESTED_CODES
else
    CONFIDENCE_CALC -->|14b. Flag for review| SUGGESTED_CODES
end

' Post-Processing
SUGGESTED_CODES -->|15. Run conflict detection| CONFLICT_DET
CONFLICT_DET -->|16. Flag drug interactions| CONFLICT_DET
CONFLICT_DET -->|17. Flag duplicates| CONFLICT_DET
CONFLICT_DET -->|18. Present to staff| STAFF_UI

note as N1
**Tool Calling Configuration:**
- Tool 1: ICD-10-CM code lookup (diagnosis codes)
- Tool 2: CPT code lookup (procedure codes)
- ICD-10 confidence minimum: 90% (stricter for diagnoses)
- CPT confidence minimum: 85% (more flexible for procedures)
- Both tools deterministic: return exact code matches with confidence scores
- LLM reasoning: "Given vitals BP=150/90, patient_condition='hypertension', recommend ICD10_TOOL"
end note

note as N2
**Confidence Scoring:**
- Direct match: 100% confidence
- Fuzzy match (levenshtein distance < 2): 95% confidence
- Category match: 85% confidence
- Multiple candidates: Return top 3 with scores; flag for staff
end note

@enduml
```

---

## Use Case Sequence Diagrams

### UC-001: Patient Appointment Booking
**Source**: [spec.md](../spec.md#UC-001)

```mermaid
sequenceDiagram
    participant Patient as Patient
    participant Frontend as Frontend\n(React)
    participant Backend as API Server\n(.NET)
    participant Cache as Redis Cache
    participant Database as PostgreSQL
    participant Email as SendGrid
    participant Calendar as Google Calendar

    Note over Patient,Calendar: UC-001: Patient Appointment Booking

    Patient->>Frontend: 1. Login / Navigate to booking
    Frontend->>Backend: 2. Fetch available slots
    
    Backend->>Cache: 3. Check cache for slots
    alt Cache HIT
        Cache-->>Backend: Return cached slots
    else Cache MISS
        Backend->>Database: Query appointment table
        Database-->>Backend: Return available slots
        Backend->>Cache: Store in cache (TTL: 1h)
    end
    
    Backend-->>Frontend: 4. Return slot_list {slot_time, availability}
    Frontend-->>Patient: 5. Display calendar with available and unavailable slots
    
    Patient->>Frontend: 6. Select available_slot + preferred_slot
    Frontend->>Backend: 7. POST /appointments {patient_id, available_slot, preferred_slot}
    
    Backend->>Database: 8. BEGIN TRANSACTION
    Backend->>Database: 9. INSERT appointment (status='booked', slot_time=available_slot)
    Backend->>Database: 10. INSERT preferred_slot_tracking (preferred_slot, patient_id)
    
    Backend->>Database: 11. INSERT audit_log {action='BOOK_APPOINTMENT', patient_id, result='SUCCESS'}
    Database-->>Backend: 12. TRANSACTION COMMIT
    
    Backend->>Cache: 13. Invalidate slots cache
    Backend->>Cache: 14. Store customer reference (TTL: 24h)
    
    opt Generate PDF
        Backend->>Backend: 15. Generate appointment PDF (slot_time, instructions, provider_info)
    end
    
    Backend->>Email: 16. Send email_data {to: patient.email, subject: 'Appointment Confirmed', pdf_attachment}
    Email-->>Backend: 17. Email queued (status: pending)
    
    Backend->>Calendar: 18. OAuth2 token → Create calendar event (available_slot)
    Calendar-->>Backend: 19. Event created (event_id)
    
    Backend->>Database: 20. INSERT calendar_sync {patient_id, event_id, status='synced'}
    
    Backend-->>Frontend: 21. Return {appointment_id, status: 'BOOKED', slot_time, appointment_details}
    Frontend-->>Patient: 22. Display confirmation: "Appointment on [date] at [time]"
    
    Patient->>Frontend: 23. Close confirmation dialog
    
    par Background Processing
        Backend->>Backend: Monitor preferred_slot
        loop Every 15 minutes
            Backend->>Database: Check if preferred_slot now available
            alt Preferred slot opens
                Backend->>Backend: 24. Trigger SWAP logic
                Backend->>Database: 25. Swap appointments (old_appt→cancelled, new_appt→booked with preferred_slot)
                Backend->>Email: 26. Send swap notification
                Backend->>Calendar: 27. Sync calendar with new slot
            end
        end
    end

    Note over Backend: Appointment persists in database<br/>with immutable audit trail
```

### UC-002: Clinical Data Upload and Aggregation
**Source**: [spec.md](../spec.md#UC-002)

```mermaid
sequenceDiagram
    participant Patient as Patient
    participant Frontend as Frontend\n(React)
    participant Backend as API Server\n(.NET)
    participant DocumentStore as Document Storage
    participant JobQueue as Message Queue<br/>(RabbitMQ)
    participant LangChain as LangChain\n(Python)
    participant Database as PostgreSQL
    participant pgvector as pgvector\n(Embeddings)
    participant Azure as Azure OpenAI

    Note over Patient,Azure: UC-002: Clinical Data Upload and Aggregation

    Patient->>Frontend: 1. Navigate to Documents section
    Frontend-->>Patient: 2. Display upload interface

    Patient->>Frontend: 3. Select file (PDF, JPG, PNG, DOCX up to 10MB)
    Frontend->>Frontend: 4. Client-side validation (type, size)
    Frontend->>Frontend: 5. Hash file for integrity check
    
    Frontend->>Backend: 6. POST /documents/upload {patient_id, file_binary, file_hash}
    
    Backend->>DocumentStore: 7. Store file (encrypted at rest, AES-256)
    Backend->>Database: 8. INSERT clinical_document {patient_id, file_path, extraction_status='PENDING', file_hash}
    Backend->>Database: 9. INSERT audit_log {action='UPLOAD_DOCUMENT', patient_id, document_id}
    
    Backend-->>Frontend: 10. Return {document_id, status: 'PROCESSING'}
    Frontend-->>Patient: 11. Display "Document processing... please wait"

    Backend->>JobQueue: 12. QUEUE extraction_job {document_id, file_path, patient_id}
    
    LangChain->>JobQueue: 13. DEQUEUE job
    LangChain->>DocumentStore: 14. Retrieve document (decrypted temporarily in memory)
    
    alt Document Type Detection
        LangChain->>DocumentStore: 15a. PDF → Use PDFPlumber/pdfminer
        LangChain->>DocumentStore: 15b. Image (JPG/PNG) → Tesseract OCR
        LangChain->>DocumentStore: 15c. DOCX → python-docx parser
    end
    
    LangChain->>LangChain: 16. Extract raw text + metadata (page number, coordinates)
    
    LangChain->>LangChain: 17. Chunk text (512 tokens, 10% overlap)
    LangChain->>Azure: 18. Generate embeddings (text-embedding-3-small)
    Azure-->>LangChain: 19. Return embedding_vectors {chunk_id: [0.123, -0.456, ...], confidence: 0.98}
    
    LangChain->>pgvector: 20. INSERT embeddings {document_id, chunk_index, chunk_text, embedding_vector, page_num, confidence}
    
    LangChain->>Azure: 21. LLM prompt: "Extract vitals, medications, conditions from text"
    Azure-->>LangChain: 22. Return structured_data JSON {vitals: {...}, medications: [...], conditions: [...], confidence_score: 0.96}
    
    LangChain->>Database: 23. INSERT extracted_data {patient_id, document_id, vitals, medications, conditions, ai_model_version}
    
    LangChain->>Database: 24. UPDATE clinical_document {extraction_status='COMPLETED', extraction_timestamp}
    
    LangChain->>Database: 25. INSERT audit_log {action='EXTRACTION_COMPLETED', document_id, extraction_confidence: 0.96}
    
    Backend->>Database: 26. Query extracted_data WHERE patient_id (all documents)
    Backend->>Backend: 27. Aggregate into unified 360-view
    Backend->>Backend: 28. De-duplicate fields (if patient has multiple docs with same vitals)
    Backend->>Database: 29. UPDATE patient_profile {unified_health_view: {...}, last_updated_timestamp}

    Frontend->>Backend: 30. POLL /documents/{document_id}/status
    Backend-->>Frontend: 31. Return {status: 'COMPLETED', extracted_data}
    
    Frontend-->>Patient: 32. Display "Document processed successfully"
    Frontend-->>Patient: 33. Show extracted data preview {vitals, medications, conditions}
    
    Patient->>Frontend: 34. Review extracted data

    opt Data Conflicts Detected
        Backend->>Backend: 35. Run conflict detection (duplicate medications, inconsistent vitals)
        Backend->>Database: 36. INSERT data_conflict {patient_id, conflicting_fields, severity: 'HIGH'}
        Frontend-->>Patient: 37. Highlight conflicts: "⚠️ Conflicting blood pressure readings: 140/90 vs 135/85"
    end

    Note over LangChain,pgvector: Embeddings enable<br/>semantic search for<br/>future queries
```

### UC-003: Staff Walk-in Management
**Source**: [spec.md](../spec.md#UC-003)

```mermaid
sequenceDiagram
    participant Staff as Staff\n(Front Desk)
    participant Frontend as Frontend\n(React)
    participant Backend as API Server\n(.NET)
    participant Database as PostgreSQL
    participant Cache as Redis
    participant Email as SendGrid
    participant AuditLog as Audit Log

    Note over Staff,AuditLog: UC-003: Staff Walk-in Management

    Staff->>Frontend: 1. Authenticate (OpenID Connect + MFA)
    Frontend->>Backend: 2. POST /auth/login {email, password}
    Backend->>Database: 3. Query staff table + verify credentials
    
    alt Authentication Success
        Backend->>Backend: 4. Generate JWT token (expiry: 15 min)
        Backend->>Database: 5. INSERT session {staff_id, login_timestamp, last_activity}
        Backend->>Cache: 6. Cache JWT + permissions (TTL: 15 min)
        Backend-->>Frontend: 7. Return {token, permissions: ['walk_in_create', 'mark_arrived']}
    else Authentication Failure
        Backend->>Database: 8. INSERT audit_log {action='LOGIN_FAILED', outcome='FAILED'}
        Backend-->>Frontend: 9. Return 401 Unauthorized
    end

    Frontend-->>Staff: 10. Display staff dashboard (walk-in queue, appointments)

    Staff->>Frontend: 11. Click "Register Walk-in"
    Frontend-->>Staff: 12. Display walk-in form (patient name, purpose, insurance)

    Staff->>Frontend: 13. Enter patient details + click submit
    Frontend->>Backend: 14. POST /appointments/walk-in {staff_id, patient_name, phone, insurance_id, purpose}

    Backend->>Backend: 15. Validate: Insurance name + ID (soft check against dummy records)
    
    alt Insurance Soft Validation Success
        Backend->>Database: 16a. Check if patient exists {email OR phone}
        alt Patient Exists
            Backend->>Database: 17a. Retrieve patient_id
        else Patient New
            Backend->>Database: 17b. INSERT new patient record (account_status: 'walk_in')
            Backend->>Backend: 18. Generate patient_id
        end
    else Insurance Validation Fails
        Backend-->>Frontend: 19. Return validation error
        Frontend-->>Staff: 20. Show error: "Insurance not found in system"
        Staff->>Frontend: 21. Correct details OR proceed without validation
    end

    Backend->>Database: 22. INSERT appointment {patient_id, staff_id, slot_time: NOW(), status: 'WALK_IN_PENDING', priority: 'HIGH'}
    
    Backend->>Database: 23. INSERT audit_log {action='WALK_IN_CREATED', staff_id, patient_id, outcome: 'SUCCESS'}
    Backend->>Cache: 24. Update walk-in queue (TTL: 1h)

    Backend-->>Frontend: 25. Return {appointment_id, status: 'WALK_IN_CREATED', patient_name}
    Frontend-->>Staff: 26. Display confirmation: "Walk-in registered for [Patient Name]"

    Staff->>Frontend: 27. Patient arrives, click "Mark Arrived"
    Frontend->>Backend: 28. PATCH /appointments/{appointment_id}/arrived {staff_id, check_in_timestamp}

    Backend->>Backend: 29. Validate staff permission (HasRole: 'mark_arrived')
    Backend->>Database: 30. UPDATE appointment {status: 'ARRIVED', arrived_timestamp}
    Backend->>Database: 31. INSERT audit_log {action='MARK_ARRIVED', staff_id, appointment_id, ip_address: staff_ip}

    alt Send Notification to Provider
        Backend->>Email: 32. Send notification {provider_email: "Patient [Name] is ready"}
        Email-->>Backend: 33. Email queued
    end

    Backend->>Cache: 34. Update queue (remove from pending, add to current)
    Backend-->>Frontend: 35. Return {status: 'ARRIVED', queue_position}
    Frontend-->>Staff: 36. Display: "[Patient Name] checked in at [timestamp]"

    alt Staff Resolves Walk-in
        Staff->>Frontend: 37. After visit, click "Resolve Walk-in"
        Frontend->>Backend: 38. PATCH /appointments/{appointment_id}/resolved {staff_id}
        Backend->>Database: 39. UPDATE appointment {status: 'RESOLVED', resolved_timestamp}
        Backend->>Database: 40. INSERT audit_log {action='WALK_IN_RESOLVED', staff_id}
    end

    Note over Database,AuditLog: All walk-in events<br/>logged immutably<br/>for compliance
```

### UC-004: Automated Clinical Extraction
**Source**: [spec.md](../spec.md#UC-004)

```mermaid
sequenceDiagram
    participant Backend as Backend\n(.NET Job)
    participant LangChain as LangChain\n(Python Orchestration)
    participant DocumentStore as Document Store
    participant Azure as Azure OpenAI
    participant pgvector as pgvector
    participant Database as PostgreSQL
    participant Staff as Staff\n(Reviewer)

    Note over Backend,Staff: UC-004: Automated Clinical Extraction

    Backend->>Backend: 1. Monitor extraction job queue (scheduled every 5 min)
    Backend->>Database: 2. Query clinical_documents WHERE extraction_status='PENDING' ORDER BY upload_time
    
    loop For Each Pending Document
        Backend->>LangChain: 3. Trigger extraction async job {document_id, file_path, patient_id}
        LangChain->>DocumentStore: 4. Retrieve document (read mode, encrypted)
        
        LangChain->>Backend: 5. Start timer (timeout: 30s)
        LangChain->>LangChain: 6. Detect document format + encoding
        
        alt Format-Specific Processing
            LangChain->>LangChain: 7a. PDF → PDFPlumber parse (preserve layout)
            LangChain->>LangChain: 7b. JPG/PNG → Tesseract OCR (confidence > 80%)
            LangChain->>LangChain: 7c. DOCX → python-docx extract (preserve structure)
        end
        
        LangChain->>LangChain: 8. Raw text → Clean (remove headers, footers, page breaks)
        LangChain->>LangChain: 9. Chunk (512 tokens, 10% overlap)
        
        LangChain->>Azure: 10. For each chunk: Generate embedding (text-embedding-3-small)
        Azure-->>LangChain: 11. Return embedding_vector (1536-dim)
        
        LangChain->>pgvector: 12. INSERT chunk_embedding {document_id, chunk_idx, text, vector, metadata: {page, confidence}}
        
        LangChain->>Azure: 13. Call LLM in RAG mode (MAY use vector search for context if available)
        Note over LangChain,Azure: Prompt: "Extract from clinical document:<br/>- Vital signs (BP, HR, temp, O2, glucose)<br/>- Medications (name, dosage, frequency)<br/>- Allergies<br/>- Medical conditions<br/>- Procedures<br/>Return JSON with confidence per field"
        
        Azure-->>LangChain: 14. Return structured_extraction JSON
        
        LangChain->>LangChain: 15. Validate schema {vitals: {...}, medications: [...], conditions: [...], confidence_scores: {...}}
        
        alt Schema Valid AND Confidence >= 70%
            LangChain->>Database: 16a. INSERT extracted_data {patient_id, document_id, vitals, medications, conditions, extraction_confidence: 0.92, extraction_model_version: 'gpt-4-turbo-v1'}
            LangChain->>Database: 17a. UPDATE clinical_document {extraction_status: 'EXTRACTED', extraction_timestamp, extraction_confidence: 0.92}
            LangChain->>Database: 18a. INSERT audit_log {action: 'EXTRACTION_SUCCESS', document_id, confidence: 0.92, ai_model_version}
        else Schema Invalid OR Confidence < 70%
            LangChain->>Database: 16b. INSERT extracted_data {patient_id, document_id, status: 'NEEDS_REVIEW', raw_extraction, confidence: extraction_confidence}
            LangChain->>Database: 17b. UPDATE clinical_document {extraction_status: 'NEEDS_REVIEW', extraction_timestamp, extraction_confidence}
            LangChain->>Database: 18b. INSERT audit_log {action: 'EXTRACTION_FLAGGED', document_id, reason: 'LOW_CONFIDENCE', confidence}
        end
        
        Backend->>LangChain: 19. Check timeout (< 30s → OK, > 30s → ABORT)
        
        opt Auto-trigger code mapping if high confidence
            Backend->>Backend: 20. Query extracted_data WHERE extraction_confidence > 0.85
            Backend->>Backend: 21. Trigger medical code mapping job
            Backend->>Azure: 22. Call code mapping LLM (via Tool Calling)
            Azure-->>Backend: 23. Return suggested ICD-10 codes + CPT codes
            Backend->>Database: 24. INSERT suggested_codes {patient_id, icd10: [...], cpt: [...], confidence_scores, ai_generated: true}
            Backend->>Database: 25. INSERT audit_log {action: 'CODE_MAPPING_GENERATED', ai_confidence: 0.92}
        end
    end

    Backend->>Database: 26. Query extracted_data WHERE status='NEEDS_REVIEW' (aggregated)
    Backend->>Database: 27. INSERT notification {queue_type: 'EXTRACTION_REVIEW', pending_count: N, priority: 'HIGH'}

    Staff->>Backend: 28. POLL /notifications/extraction-review
    Backend-->>Staff: 29. Return {pending_documents: [doc1, doc2, ...], suggested_codes: [...]}
    Staff->>Backend: 30. Review extracted data + suggested codes (manual verification UI)

    Staff->>Backend: 31. Accept OR reject + comment on extracted_data
    Backend->>Database: 32. UPDATE extracted_data {verified_by_staff_id, verification_status: 'APPROVED/REJECTED', staff_comment}
    Backend->>Database: 33. UPDATE audit_log {action: 'STAFF_VERIFICATION_COMPLETED', verified_by_staff_id, decision}
    
    opt Confidence Persistence
        Backend->>Database: 34. Track AI confidence score for future model tuning
        Backend->>Database: 35. Compare AI extraction vs staff corrections (compute agreement rate)
        Backend->>Database: 36. If agreement_rate >= 98%, flag extraction as high-confidence for future reference
    end

    Note over Backend,Staff: Extraction complete,<br/>data ready for clinical use<br/>with staff verification trail
```

---

## Summary

This design modelling document provides comprehensive UML visualizations of the unified healthcare platform's architecture, data structures, and behavioral flows. The models complement the requirements specification (spec.md) and architectural design (design.md) by providing:

- **System Context**: External actor interactions and system boundaries.
- **Component Architecture**: Modular breakdown of frontend, API, services, and data layers.
- **Deployment**: Cloud landing zone architecture (Vercel, Railway, Supabase, Upstash, Azure OpenAI).
- **Data Flow**: End-to-end patient journeys for booking, document extraction, reminders, and compliance.
- **ERD**: 8 core entities with relationships and attributes supporting HIPAA compliance.
- **AI Architectures**: RAG pipeline, conversational intake, clinical code mapping, and safety guardrails.
- **Sequence Diagrams**: Detailed interaction flows for all 4 use cases (UC-001-UC-004) capturing actor roles, system components, data transformations, and error handling.

All diagrams align with design.md architectural decisions (React+.NET+PostgreSQL+Azure OpenAI) and support NFR compliance (99.9% uptime, HIPAA security, immutable audit logging). The models are ready for downstream epics and implementation workflows.
