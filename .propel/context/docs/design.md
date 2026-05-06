# Architecture Design

## Project Overview
Unified healthcare platform combining patient-centric appointment booking with "Trust-First" clinical intelligence. The system reduces no-show rates (target: 15% reduction), cuts clinical prep time from 20 minutes to 2 minutes through AI-assisted data extraction, and ensures HIPAA compliance through encryption, role-based access, and immutable audit logging. Serves patients, administrative staff, and system admins in a seamless end-to-end workflow from booking to clinical data consolidation.

## Architecture Goals
- **Goal 1**: Enable intuitive appointment booking with dynamic preferred slot swap to reduce no-show rates and improve patient experience.
- **Goal 2**: Automate clinical data extraction and medical coding from multi-format documents, reducing manual workload and improving data accuracy.
- **Goal 3**: Ensure HIPAA compliance and data security through encryption, role-based access control, and immutable audit trails across all operations.
- **Goal 4**: Provide scalable infrastructure supporting 1K+ concurrent users and 10K+ patient records on cost-free hosting platforms.
- **Goal 5**: Deliver AI-assisted workflows with >98% human agreement rate while maintaining fallback to deterministic processes for safety.

## Non-Functional Requirements
- NFR-001: System MUST respond to appointment booking requests within 2 seconds (p95 latency).
- NFR-002: System MUST complete clinical document extraction within 30 seconds for files up to 5MB (p95 latency).
- NFR-003: System MUST maintain 99.9% uptime SLA with recovery time objective of 15 minutes.
- NFR-004: System MUST encrypt all personally identifiable information using 256-bit AES encryption at rest.
- NFR-005: System MUST enforce TLS 1.2+ for all data in transit across networks.
- NFR-006: System MUST maintain 100% HIPAA compliance with executed Business Associate Agreements.
- NFR-007: System MUST maintain immutable audit logs for all patient and staff actions with 7-year retention for compliance.
- NFR-008: System MUST enforce role-based access control (RBAC) with principle of least privilege for all users.
- NFR-009: System MUST support minimum 1,000 concurrent users during peak hours.
- NFR-010: System MUST horizontally scale to support 10,000+ patient records with 100GB+ clinical document archives.
- NFR-011: System MUST maintain code quality standards with automated testing and zero critical security vulnerabilities.

## Data Requirements
- DR-001: System MUST store patient entities with attributes: unique ID, email, phone, date of birth, insurance ID, demographics, and account status.
- DR-002: System MUST store appointment records with attributes: unique ID, patient ID, staff ID, appointment slot time, status, and preferred slot tracking.
- DR-003: System MUST store clinical documents with attributes: unique ID, patient ID, upload timestamp, file path, document type (PDF/JPG/PNG/DOCX), and extraction status.
- DR-004: System MUST store extracted clinical data with attributes: unique ID, patient ID, document ID, vitals (BP, HR, temperature, O2 sat, glucose), medications, and medical history.
- DR-005: System MUST store medical codes with attributes: patient ID, ICD-10 code, CPT code, AI confidence score, and staff verification flag.
- DR-006: System MUST maintain immutable audit logs with attributes: user ID, action, resource, timestamp, IP address, and outcome.
- DR-007: System MUST store user sessions with attributes: user ID, session token, login timestamp, last activity, and timeout (15-minute idle).
- DR-008: System MUST maintain predefined insurance records with attributes: insurance name, ID pattern, and validation rules.
- DR-009: System MUST track data conflicts with attributes: patient ID, conflicting fields, severity level (critical/high/medium), and resolution status.
- DR-010: System MUST enforce data retention policies: patient records retained for 10 years post-discharge, audit logs for 7 years, deleted records soft-deleted with timestamp.
- DR-011: System MUST implement automated daily backups to geographically distributed backup location with point-in-time recovery capability.
- DR-012: System MUST support zero-downtime schema migrations with version control for database schema changes.

### Domain Entities
- **Patient**: Represents a patient account holder. Attributes: ID (PK), email (unique), phone, DOB, insurance_id, demographics (address, emergency_contact). Relationships: 1:N with Appointments, 1:N with Documents, 1:1 with HealthProfile.
- **Appointment**: Represents a scheduled or potential appointment. Attributes: ID (PK), patient_id (FK), staff_id (FK), slot_time, status (booked/waitlist/checked-in/cancelled), preferred_slot_time, swap_timestamp. Relationships: N:1 with Patient, N:1 with Staff.
- **ClinicalDocument**: Represents uploaded patient documentation. Attributes: ID (PK), patient_id (FK), upload_time, file_path, document_type (enum), extraction_status (pending/completed/failed), file_hash (integrity). Relationships: N:1 with Patient, 1:N with ExtractedData.
- **ExtractedData**: Represents AI-extracted clinical information from documents. Attributes: ID (PK), patient_id (FK), document_id (FK), vitals (JSON), medications (JSON), conditions (JSON), extraction_confidence, ai_model_version. Relationships: N:1 with Patient, N:1 with ClinicalDocument, 1:N with MedicalCodes.
- **MedicalCode**: Represents standardized clinical codes. Attributes: ID (PK), patient_id (FK), icd10_code, cpt_code, source_document_id (FK), ai_confidence_score, staff_verified (boolean), verified_by_id (FK), verification_timestamp. Relationships: N:1 with Patient, N:1 with ClinicalDocument.
- **Staff**: Represents healthcare staff user. Attributes: ID (PK), email (unique), role (enum: front_desk/call_center/admin), last_login, permissions (RBAC). Relationships: 1:N with Appointments (staff_id), 1:N with AuditLogs.
- **AuditLog**: Represents immutable action record. Attributes: ID (PK), user_id (FK), action_type, resource_id, resource_type, timestamp (immutable), ip_address, outcome (success/failure). Relationships: N:1 with Staff/Patient(actor).
- **InsuranceRecord**: Represents predefined insurance validation data. Attributes: ID (PK), insurance_name, id_pattern (regex), validation_rules (JSON). Relationships: 0:N with Patient (validation reference).

## AI Consideration

**Status:** Applicable

**Rationale:** Project contains `[AI-CANDIDATE]` tags (FR-004, FR-005) and `[HYBRID]` tags (FR-002, FR-009) in spec.md. GenAI fit assessment reveals HIGH-FIT scores (4-5) for all AI features: conversational intake, document extraction, medical code mapping, and conflict detection. Proceeding with comprehensive AI Requirements.

## AI Requirements

### AI Functional Requirements
- AIR-001: System MUST support conversational patient intake using natural language dialogue, asking 5-7 clarifying questions dynamically based on patient responses.
- AIR-002: System MUST extract from conversational intake: chief complaint, symptom duration, current medications, allergies, and relevant medical history.
- AIR-003: System MUST provide fallback to manual intake form when conversational confidence score falls below 70% threshold.
- AIR-004: System MUST ingest multi-format clinical documents (PDF, JPG, PNG, DOCX) and extract structured patient data using RAG pattern.
- AIR-005: System MUST identify and extract vital signs (blood pressure, heart rate, temperature, oxygen saturation, glucose level) with 95%+ accuracy.
- AIR-006: System MUST identify and extract medication information (drug name, dosage, frequency, route) with 95%+ accuracy from medical documents.
- AIR-007: System MUST recommend ICD-10 codes based on extracted clinical data with minimum confidence threshold of 90%.
- AIR-008: System MUST recommend CPT codes based on extracted clinical data and procedures with minimum confidence threshold of 85%.
- AIR-009: System MUST provide source citations (document page/location) for all extracted clinical data when using RAG pattern.

### AI Quality Requirements
- AIR-Q01: System MUST maintain AI-Human Agreement Rate ≥98% for extracted clinical fields on validation dataset.
- AIR-Q02: System MUST achieve p95 latency <10 seconds for conversational intake turn response.
- AIR-Q03: System MUST achieve p95 latency <30 seconds for complete document extraction including code mapping.
- AIR-Q04: System MUST enforce output schema validity ≥99% (all extracted fields conform to defined structure).
- AIR-Q05: System MUST track AI accuracy metrics continuously with alerts if agreement rate falls below 95%.

### AI Safety Requirements
- AIR-S01: System MUST redact all PII (patient name, SSN, medical record numbers, phone) from prompts before model invocation.
- AIR-S02: System MUST not store raw LLM prompts containing unredacted patient data; log only sanitized versions.
- AIR-S03: System MUST enforce document access control in retrieval pipeline; staff can only retrieve documents associated with their patient context.
- AIR-S04: System MUST log all AI invocations (model, prompt hash, response hash, user_id, timestamp) for audit with 7-year retention.

### AI Operational Requirements
- AIR-O01: System MUST enforce token budget limit of 4,000 tokens per inference request (input + output).
- AIR-O02: System MUST implement circuit breaker pattern for AI model provider failures; fallback to deterministic process after 3 consecutive failures.
- AIR-O03: System MUST support model version rollback within 5 minutes of detecting performance degradation.
- AIR-O04: System MUST cache embeddings and model responses (TTL: 24 hours) to reduce API calls and latency.

### RAG Pipeline Requirements
- AIR-R01: System MUST chunk documents into 512-token segments with 10% overlap to maintain context continuity.
- AIR-R02: System MUST retrieve top-5 chunks with vector similarity ≥0.75 threshold for grounding LLM responses.
- AIR-R03: System MUST re-rank retrieved chunks using Maximum Marginal Relevance (MMR) to balance relevance and diversity.
- AIR-R04: System MUST store document embeddings in pgvector extension with metadata (document_id, chunk_index, page_number).

**Note:** All AIR requirements trace to NFR and FR specifications. Each AIR supports specific AI features from spec.md.

### AI Architecture Pattern
**Selected Pattern:** HYBRID (RAG + Tool Calling + Conversational Interface)

**Pattern Composition:**
1. **RAG (Retrieval-Augmented Generation)**: Foundation for document-grounded clinical data extraction (FR-004, AIR-004 to AIR-009).
   - Vector embeddings stored in pgvector (PostgreSQL extension).
   - Retrieval augments LLM context with relevant document chunks.
   - Ensures AI outputs cite source documents (grounding) for auditing.

2. **Tool Calling**: Structured code mapping with deterministic validation (FR-005, AIR-007 to AIR-008).
   - LLM calls tools to map extracted data to ICD-10/CPT codes.
   - Tools invoke deterministic lookup tables with confidence scoring.
   - Staff verifies suggested codes before storage (HYBRID human-in-loop).

3. **Conversational Interface**: Multi-turn dialogue for patient intake (FR-002, AIR-001 to AIR-003).
   - Maintains conversation context over multiple turns.
   - Dynamically adjusts questions based on patient responses.
   - Fallback to structured form if confidence insufficient.

4. **Deterministic Rules Engine**: Conflict detection with safety rules (FR-009, AIR-S03).
   - Flags conflicting medications (e.g., drug-drug interactions).
   - Highlights ICD-10/CPT conflicts with care plans.
   - Surfaces high-severity conflicts to staff immediately.

**Rationale:** HYBRID pattern maximizes accuracy by grounding AI in source documents (reducing hallucinations) while enabling natural interaction through conversational interface. Human verification at critical points (code confirmation, conflict resolution) ensures patient safety and maintains trust. Deterministic fallbacks protect against model failures.

**Quality Gates:**
- Conversational accuracy: 98%+ agreement with manual intake.
- Extraction accuracy: 95%+ field accuracy on validation dataset.
- Code mapping accuracy: 90% ICD-10, 85% CPT confidence minimum.
- Safety: Zero PII leakage in logs or model inputs.

## Architecture and Design Decisions
- **Decision 1 - Frontend Architecture**: Adopt React 18+ (Vercel-optimized) over Angular to prioritize deployment flexibility, developer ecosystem, and NFR-001 performance targets. React's component-based model aligns with healthcare UI complexity.
- **Decision 2 - Backend Architecture**: Adopt .NET 8 (BRD-aligned, Windows Services support) with async/await patterns to meet NFR-003 (99.9% uptime) and NFR-006 (HIPAA compliance). .NET's strong typing reduces runtime errors critical in healthcare.
- **Decision 3 - API Design**: RESTful HTTP APIs with OpenID Connect (OIDC) for authentication, supporting HIPAA audit requirements. Async job processing for long-running tasks (document extraction) to meet NFR-002 (30-second latency).
- **Decision 4 - Caching Strategy**: Implement two-tier caching: in-memory cache (StackExchange.Redis via Upstash) for frequently accessed data (insurance records, appointment slots) to meet NFR-001, plus pgvector cache for embeddings to reduce model API calls.
- **Decision 5 - AI Integration**: Azure OpenAI backend (not direct OpenAI) for HIPAA-eligible infrastructure, enterprise compliance, and Regional redundancy. LangChain library for document processing orchestration across multiple source formats.
- **Decision 6 - Database Versioning**: Implement schema versioning with FluentMigrator or Entity Framework Core migrations to support DR-012 (zero-downtime migrations) critical for healthcare uptime.
- **Decision 7 - Event Streaming**: Message queue (RabbitMQ or Azure Service Bus) for async appointment reminders, document extraction jobs, and audit log ingestion to maintain NFR-003 responsiveness during spikes.
- **Decision 8 - Security Model**: OAuth 2.0 + OIDC for staff/admin authentication, JWT tokens with 15-minute expiry for session management (per BRD). Multi-factor authentication enforced for staff administrative actions.
- **Decision 9 - Deployment Infrastructure**: Vercel (frontend), Railway/Render (backend on free tier), Supabase (PostgreSQL + pgvector), Upstash (Redis). Terraform infrastructure-as-code for repeatability.
- **Decision 10 - Monitoring & Observability**: Application Insights (.NET native) + structured logging (Serilog) to meet NFR-007 (audit requirements) and enable rapid incident response for NFR-003 uptime SLA.

## Technology Stack
| Layer | Technology | Version | Justification (NFR/DR/AIR) |
|-------|------------|---------|----------------------------|
| **Frontend Framework** | React | 18.2+ | NFR-001 (fast rendering), NFR-009 (concurrent users), component reusability. Vercel deployment native support. |
| **Frontend Runtime** | Node.js | 18+ LTS | Development environment, build tooling (Webpack/Vite). |
| **Frontend Build** | Vite | 5.0+ | NFR-001 (fast HMR, reduced build time). Vercel-optimized. |
| **Frontend Styling** | Tailwind CSS | 3.4+ | Rapid responsive design for healthcare UI, accessibility (WCAG). |
| **Mobile Responsiveness** | React Native / Flutter | TBD | [UNCLEAR] Mobile app strategy not defined in spec; recommend deferring to Phase 2. |
| **Backend Framework** | .NET | 8 (LTS) | NFR-006 (HIPAA-ready), NFR-003 (99.9% uptime), BRD requirement. Built-in security features. |
| **Backend Web API** | ASP.NET Core | 8 | RESTful APIs, async support (Kestrel), OpenID Connect middleware. |
| **Backend Runtime** | .NET Runtime | 8 | Performance, security patches, LTS support. |
| **Database** | PostgreSQL | 15+ | DR-001-012 (structured data, HIPAA compliance). Open-source, no cost. |
| **Vector Store** | pgvector (PostgreSQL Extension) | 0.5+ | AIR-R04 (embeddings storage), eliminates separate vector DB cost. Integrates seamlessly with PostgreSQL. |
| **Cache Layer** | Redis | 7.0+ | NFR-001 (appointment slot caching), NFR-002 (embedding cache). Upstash serverless deployment. |
| **AI/LLM Provider** | Azure OpenAI | GPT-4 Turbo | AIR-001-009 (clinical conversation, extraction, coding). HIPAA-eligible infrastructure, Enterprise compliance. |
| **Document Processing** | LangChain | 0.1.0+ | AIR-004 (multi-format ingestion: PDF/JPG/PNG/DOCX). Python orchestration library for pipeline composition. |
| **PDF Processing** | PDFPlumber / pdfminer | Latest | AIR-R01 (document chunking). Lightweight, FOSS. |
| **Image OCR** | Tesseract OCR | 5.0+ | AIR-004 (extract text from JPG/PNG scans). Fallback to Azure Computer Vision if needed. |
| **Email Service** | SendGrid API | v3 | FR-006 (multi-channel reminders). Free tier for startups. |
| **SMS Service** | Twilio / AWS SNS | Latest | FR-006 (mobile reminders). Cost-effective pay-per-use. |
| **Calendar Sync** | Google Calendar API | v3 | FR-006 (patient calendar sync). Free tier, wide adoption. |
| **Authentication OAuth** | Azure AD / Auth0 | Latest | NFR-008 (RBAC), NFR-006 (HIPAA audit logs). |
| **Testing Framework** | xUnit / Moq | Latest | NFR-011 (code quality, automated tests). .NET standard. |
| **Monitoring & Observability** | Application Insights | Latest | NFR-007 (audit logs), NFR-003 (uptime monitoring). .NET native. |
| **Structured Logging** | Serilog | 3.0+ | NFR-007 (immutable audit trail), DR-006 (compliance). FOSS, .NET standard. |
| **Deployment Frontend** | Vercel | Latest | NFR-003 (global CDN, auto-scaling), NFR-001 (edge caching). Free tier supports traffic spikes. |
| **Deployment Backend** | Railway / Render | Latest | NFR-003 (managed PostgreSQL, auto-scaling). Free tier Docker support, HIPAA-ready infrastructure options. |
| **Infrastructure as Code** | Terraform | 1.6+ | Repeatability, disaster recovery, IaC best practices. |
| **Secrets Management** | Azure Key Vault / Doppler | Latest | NFR-004 (encryption keys rotation), NFR-008 (API key security). |
| **Message Queue** | RabbitMQ / Azure Service Bus | Latest | Async task processing (document extraction jobs, appointment reminders). Maintains NFR-003 response times during load spikes. |
| **Security & Compliance** | HashiCorp Vault | Latest | NFR-004 (PII encryption), AIR-S01 (PII redaction policies). |

**Note:** AI/ML row included only because AIR-XXX requirements exist (per template conditional rule). Mobile row marked [UNCLEAR] as mobile strategy not defined in BRD Phase 1 scope.

### Alternative Technology Options
- **Frontend Alternative**: Angular 17 considered but rejected: lower ecosystem for healthcare, less Vercel-native support, higher complexity for small team. React chosen for agility.
- **Backend Alternative**: Node.js + Express considered but rejected: HIPAA compliance features less mature, Windows Services deployment not supported, BRD specifies .NET/Java preference. .NET chosen for compliance readiness.
- **Database Alternative**: MySQL 8 considered but rejected: pgvector extension not available, less HIPAA compliance tooling. PostgreSQL chosen for AI vector support + compliance features.
- **Vector Store Alternative**: Pinecone/Weaviate considered but rejected: additional cost, external dependency, pgvector in PostgreSQL eliminates separate service. pgvector chosen for cost + maintainability.
- **AI Provider Alternative**: OpenAI direct API considered but rejected: HIPAA infrastructure not eligible, no Regional redundancy. Azure OpenAI chosen for enterprise compliance.
- **Deployment Alternative**: AWS/Azure paid tiers considered but rejected: BRD explicitly restricts to free platforms (Vercel/Netlify/Railway). Free tier services chosen per constraint.

### AI Component Stack
| Component | Technology | Purpose |
|-----------|------------|---------|
| **LLM Provider** | Azure OpenAI (GPT-4 Turbo) | Core inference for conversational intake, document extraction, code recommendation. |
| **Embedding Model** | text-embedding-3-small | Vector embeddings for document chunks in RAG pipeline. 512-dimensional vectors. |
| **Vector Store** | pgvector (PostgreSQL) | Storage and similarity search for embeddings. Re-ranks via Maximum Marginal Relevance. |
| **Document Processor** | LangChain | Orchestrates document parsing, chunking (512 tokens), retrieval, and LLM invocation. Handles RAG pipeline end-to-end. |
| **Schema Validator** | Pydantic | Validates AI-generated output conforms to defined schemas (vitals, medications, codes). |
| **Constraint Enforcement** | Custom middleware | Redacts PII from prompts (AIR-S01), enforces token budgets (AIR-O01), manages circuit breakers (AIR-O02). |
| **Observability** | LangChain callbacks + Serilog | Logs all AI interactions (prompt hash, response hash, confidence, model version) for audit trail. |

### Technology Decision
| Metric (from NFR/DR/AIR) | React + .NET + PostgreSQL | Angular + Java + MySQL | Decision |
|--------------------------|--------------------------|------------------------|----------|
| NFR-001 Performance (p95 <2s booking) | 9.5/10 | 7/10 | React chosen for client-side rendering speed, .NET for backend responsiveness. |
| NFR-003 Uptime (99.9% SLA) | 9/10 | 8/10 | .NET ecosystem has mature monitoring (Application Insights), better Windows support. |
| NFR-006 HIPAA Readiness | 10/10 | 8/10 | .NET has native compliance features, enterprise support, BAA-ready providers. |
| NFR-009 Concurrency (1K users) | 9/10 | 9/10 | Both capable, .NET's async/await preferred for simplicity at scale. |
| AIR-004-009 (AI Document Processing) | 9.5/10 | 8/10 | LangChain + Python ecosystem mature for document processing; .NET integration via API. |
| DR-001-012 (HIPAA Data) | 9/10 | 8/10 | PostgreSQL + pgvector eliminates external vector DB, reduces attack surface. |
| BRD Alignment | 10/10 | 5/10 | BRD specifies .NET/Java backend, React/Angular frontend. React + .NET chosen per BRD priorities. |
| Free Hosting Compatibility | 10/10 | 7/10 | Vercel (React), Railway (.NET) have seamless free tier. .NET less supported on compute-constrained platforms. |
| **Weighted Score** | **93/100** | **81/100** | **React + .NET + PostgreSQL + Azure OpenAI wins.** |

## Technical Requirements
- TR-001: System MUST use React 18+ framework for frontend to meet NFR-001 (response time <2s), enabling component reusability and fast rendering for healthcare dashboards.
- TR-002: System MUST deploy frontend to Vercel for global CDN, edge caching, and auto-scaling to support NFR-009 (1K concurrent users).
- TR-003: System MUST use .NET 8 (LTS) with ASP.NET Core for backend REST API to ensure NFR-006 (HIPAA compliance) and leverage built-in security middleware.
- TR-004: System MUST implement async/await patterns throughout backend to meet NFR-002 (30-second extraction latency) and NFR-003 (99.9% uptime).
- TR-005: System MUST use PostgreSQL 15+ database with pgvector extension for AIR-R04 (embedding storage) and DR-001-012 compliance requirements.
- TR-006: System MUST deploy database to Supabase (PostgreSQL managed service) for automated backups, HIPAA-ready infrastructure, and zero-downtime scaling.
- TR-007: System MUST use Upstash Redis for caching to meet NFR-001 (appointment slot cache p95 <2s). Serverless architecture eliminates free-tier Cold start penalties.
- TR-008: System MUST integrate Azure OpenAI for AIR-001-009 (conversational intake, document extraction, code mapping) with HIPAA-eligible infrastructure and Regional redundancy.
- TR-009: System MUST use LangChain library for AIR-R01-R03 (RAG pipeline orchestration): document chunking (512 tokens, 10% overlap), vector storage, retrieval, and re-ranking.
- TR-010: System MUST implement OpenID Connect (OIDC) authentication with Azure AD for NFR-008 (RBAC) and NFR-006 (audit trail integration).
- TR-011: System MUST use SendGrid API for automated email reminders (FR-006) and Twilio for SMS reminders. Calendar sync via Google Calendar API (free tier).
- TR-012: System MUST implement message queue (RabbitMQ or Azure Service Bus) for async document extraction, appointment reminders, and audit log ingestion to maintain NFR-001 responsiveness.
- TR-013: System MUST use FluentMigrator or Entity Framework Core migrations for DR-012 (zero-downtime schema versions) to maintain 99.9% uptime during database updates.
- TR-014: System MUST use Application Insights + Serilog structured logging for NFR-007 (immutable audit logs) and NFR-003 (uptime monitoring, alerting).
- TR-015: System MUST implement xUnit + Moq testing for NFR-011 (code quality) with minimum 80% code coverage on business logic.
- TR-016: System MUST use Terraform Infrastructure-as-Code to manage cloud resources (Vercel, Railroad, Supabase, Redis) for reproducibility and disaster recovery.

## Technical Constraints & Assumptions
- **Constraint 1 - Free Hosting (BRD-critical)**: System cannot use paid cloud (AWS, Azure paid tiers). Must deploy using free tiers: Vercel (frontend), Railway/Render (backend), Supabase (PostgreSQL). May require workload optimization for resource-constrained environments.
- **Constraint 2 - HIPAA Compliance**: All patient data must be encrypted at rest (256-bit AES) and in transit (TLS 1.2+). Audit logging mandatory for all access. BAA required with all infrastructure providers. Limits some SaaS options (must verify HIPAA eligibility).
- **Constraint 3 - Open-Source Technology**: Technology stack prioritizes open-source to reduce costs and licensing burden. No proprietary software except Azure OpenAI (justified for HIPAA + AI capability).
- **Constraint 4 - AI Model Constraints**: Azure OpenAI token budgets (AIR-O01: 4,000 tokens/request) require careful prompt engineering. Context window limits (8K/128K depending on model) drive chunking strategy (AIR-R01: 512-token chunks).
- **Constraint 5 - Performance at Scale**: Free-tier services have resource caps. Requires aggressive caching (TR-007: Redis), connection pooling, and query optimization to achieve NFR-001 (<2s response).
- **Constraint 6 - Medical Domain Knowledge**: ASR/NLP models default to general English; may require fine-tuning on medical terminology. Assumptions: Azure OpenAI GPT-4 sufficiently trained on medical domain; fallback to manual verification if accuracy below 95%.
- **Constraint 7 - Data Privacy for AI**: AIR-S01 requires PII redaction before LLM invocation. Cannot send raw patient names, SSNs, MRNs to models. Requires proxy layer to sanitize requests.
- **Constraint 8 - Deterministic Fallbacks**: AIR-003, AIR-O02 require fallback to structured forms/rules when AI confidence insufficient. Increases development complexity but ensures patient safety.
- **Assumption 1 - Predefined Insurance Records**: Assumes insurance validation uses predefined dummy records (per BRD). No real-time insurance API integration planned; soft validation only.
- **Assumption 2 - Single Clinic Scope**: Initial system assumes single healthcare clinic. Multi-clinic support (tenant isolation) deferred to Phase 2. Simplifies RBAC and data isolation initially.
- **Assumption 3 - Synchronous Document Processing**: Phase 1 assumes synchronous extraction (<30s). If volumes grow, Phase 2 will shift to async batching with queued results.
- **Assumption 4 - Staff Manual Verification**: All AI outputs (codes, conflicts) require staff review before storage. Reflects conservative healthcare approach; trade-off between automation and safety.
- **Assumption 5 - Document Format Coverage**: RAG pipeline handles PDF, JPG, PNG, DOCX; assumes documents fit within 10MB size limit. Larger documents would require chunking/pagination strategies.

## Development Workflow

1. **Phase 1a - Infrastructure Setup (Week 1)**: Terraform setup for Vercel (frontend), Railway (.NET backend), Supabase (PostgreSQL + pgvector), Upstash (Redis), Azure OpenAI account. Document infrastructure, DNS, SSL certificates. Establish CI/CD pipelines (GitHub Actions).

2. **Phase 1b - Backend API Scaffold (Week 2-3)**: .NET 8 ASP.NET Core project structure. Implement authentication (OpenID Connect + Azure AD), RBAC middleware, audit logging (Serilog). Set up Entity Framework Core with migrations. PostgreSQL schema for DR-001-012 entities. Redis integration for caching.

3. **Phase 1c - Frontend Scaffold (Week 2-3)**: React 18 project (Vite), establish component library (Tailwind CSS), routing (React Router), state management (TanStack Query). Implement patient login, staff dashboard layouts. Connect to backend API.

4. **Phase 2 - Core Booking Features (Week 4-5)**: Implement FR-001 (appointment booking), FR-006 (multi-channel reminders), FR-007 (PDF generation). Integration: SendGrid email, Twilio SMS, Google Calendar API. Testing: functional tests for booking workflows.

5. **Phase 3 - Clinical Data Pipelines (Week 6-8)**: Implement FR-004 (document upload/aggregation), FR-005 (ICD-10/CPT mapping). Set up LangChain pipelines: document parsing, chunking (AIR-R01), embedding generation, vector storage (pgvector). Connect to Azure OpenAI.

6. **Phase 4 - AI Intake & Extraction (Week 8-10)**: Implement FR-002 (conversational intake), AIR-001-003 (conversational dialogue with fallback). Implement AIR-004-009 (document extraction, code mapping). PII redaction layer (AIR-S01). Testing: validation on medical datasets.

7. **Phase 5 - Staff Dashboard & Verification (Week 11-12)**: Implement FR-008 (walk-in management), FR-009 (conflict highlighting), FR-010 (audit logging). Staff dashboard for code verification, appointment queue management. Testing: end-to-end workflows.

8. **Phase 6 - Security & Compliance (Week 13-14)**: Penetration testing, HIPAA compliance audit, BAA agreements with vendors. Encryption validation (at rest/transit). Audit log verification (DR-007, NFR-007). MFA enforcement for admin actions.

9. **Phase 7 - Performance & Loading (Week 15)**: Load testing (NFR-009: 1K concurrent users). Optimize database queries, Redis caching, LLM token usage. Benchmark appointment booking (<2s), extraction (<30s). Optimize vector similarity search.

10. **Phase 8 - Deployment & UAT (Week 16-17)**: Deploy to production infrastructure (Vercel/Railway/Supabase). User acceptance testing with clinic staff/patients. Documentation: runbooks, API docs, troubleshooting guides. Staff training.
