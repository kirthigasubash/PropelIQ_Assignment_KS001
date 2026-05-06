# Task - TASK_001

## Requirement Reference
- **User Story**: US_011 — pgvector Extension & Redis Cache Configuration
- **Story Location**: `.propel/context/tasks/EP-DATA/us_011/us_011.md`
- **Acceptance Criteria**:
  - AC-1: `SELECT * FROM pg_extension WHERE extname = 'vector'` returns one row confirming extension is active.
  - AC-2: `document_embeddings` table has `embedding VECTOR(1536)` column; `ivfflat` index on the embedding column.
  - AC-3: `ORDER BY embedding <=> $query_vector LIMIT 5` returns top-5 similar chunks in <500ms for 10K-row dataset.
  - AC-4: Redis `SetStringAsync` persists value with 300-second TTL in Upstash.
  - AC-5: Redis unreachable → app falls back to PostgreSQL query; warning logged; no unhandled exception.
- **Edge Cases**:
  - Embedding dimensionality change: create new versioned table; retain old until re-indexing completes.
  - Upstash rate limit: exponential back-off (max 3 attempts); live data returned on final failure.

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
| Vector Store | pgvector | 0.5+ |
| ORM | Entity Framework Core | 8.x |
| Cache | Redis (Upstash) | 7.0+ |
| Cache Client | StackExchange.Redis | 2.7+ |
| AI/ML | text-embedding-3-small | Latest |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | Yes |
| **AIR Requirements** | AIR-R04 |
| **AI Pattern** | RAG |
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
Enable the pgvector PostgreSQL extension and create the `document_embeddings` table with a 1536-dimensional VECTOR column and `ivfflat` index for approximate nearest-neighbor search (AIR-R04). Configure the Upstash Redis connection in the .NET backend using `StackExchange.Redis` + `IDistributedCache`, including a circuit-breaker fallback to PostgreSQL when Redis is unreachable. Establishes the data infrastructure required by the RAG pipeline.

## Dependent Tasks
- `EP-DATA/us_007/task_001_db_patient_staff_schema.md` — Base schema and DB connection must exist.

## Impacted Components
- `server/PropelIQ.Api/Data/AppDbContext.cs` — DocumentEmbedding DbSet
- `server/PropelIQ.Api/Entities/DocumentEmbedding.cs` — vector embedding entity
- `server/PropelIQ.Api/Infrastructure/CacheService.cs` — Redis wrapper with fallback
- `server/PropelIQ.Api/Program.cs` — Redis + pgvector DI registration
- `server/PropelIQ.Api/Migrations/` — pgvector extension + embeddings table migration

## Implementation Plan
1. Add NuGet packages: `Pgvector.EntityFrameworkCore` (for VECTOR type support), `StackExchange.Redis`, `Microsoft.Extensions.Caching.StackExchangeRedis`.
2. Create migration to enable pgvector: `migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS vector")`.
3. Create `DocumentEmbedding.cs`: `Id (Guid PK)`, `DocumentId (Guid FK)`, `ChunkIndex (int)`, `PageNumber (int)`, `ChunkText (string)`, `Embedding (Vector(1536))`, `CreatedAt`.
4. Configure Fluent API: `HasIndex(e => e.Embedding).HasMethod("ivfflat").HasOperators("vector_cosine_ops")` with `lists = 100`.
5. Register Upstash Redis in `Program.cs`: `builder.Services.AddStackExchangeRedisCache(o => o.Configuration = config["Redis:ConnectionString"])`.
6. Implement `CacheService.cs`: generic `GetOrSetAsync<T>` that tries Redis first; on `RedisException` falls back to `Func<Task<T>> dbFallback`; logs warning on fallback; implements exponential back-off for rate-limit errors (3 retries, delays: 1s, 2s, 4s).
7. Register `CacheService` as scoped in DI.

## Current Project State
```
server/PropelIQ.Api/
├── Data/AppDbContext.cs
├── Entities/ (Patient, Staff, Session, Appointment, InsuranceRecord, ClinicalDocument, ExtractedData, MedicalCode, AuditLog, DataConflict)
├── Program.cs
└── Migrations/…
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Entities/DocumentEmbedding.cs` | pgvector embedding entity with VECTOR(1536) column |
| CREATE | `server/PropelIQ.Api/Infrastructure/CacheService.cs` | Redis wrapper with PostgreSQL fallback + retry |
| MODIFY | `server/PropelIQ.Api/Data/AppDbContext.cs` | Add DocumentEmbedding DbSet; configure ivfflat index |
| MODIFY | `server/PropelIQ.Api/Program.cs` | Register Redis distributed cache + CacheService |
| MODIFY | `server/PropelIQ.Api/PropelIQ.Api.csproj` | Add Pgvector.EntityFrameworkCore + StackExchange.Redis packages |
| CREATE | `server/PropelIQ.Api/Migrations/YYYYMMDD_AddPgvectorEmbeddings.*` | Enable vector extension + create embeddings table |

## External References
- [pgvector 0.5 README](https://github.com/pgvector/pgvector#readme)
- [Pgvector.EntityFrameworkCore](https://github.com/pgvector/pgvector-dotnet#entity-framework-core)
- [pgvector ivfflat Index](https://github.com/pgvector/pgvector#ivfflat)
- [StackExchange.Redis Docs](https://stackexchange.github.io/StackExchange.Redis/)
- [ASP.NET Core Redis Distributed Cache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/distributed?view=aspnetcore-8.0#distributed-redis-cache)
- [Upstash Redis Connection String](https://docs.upstash.com/redis/howto/connectwithredisclient)

## Build Commands
```bash
dotnet add server/PropelIQ.Api package Pgvector.EntityFrameworkCore
dotnet add server/PropelIQ.Api package StackExchange.Redis
dotnet ef migrations add AddPgvectorEmbeddings --project server/PropelIQ.Api
dotnet ef database update --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- [ ] `SELECT * FROM pg_extension WHERE extname = 'vector'` returns one row
- [ ] `document_embeddings` table exists with `embedding vector(1536)` column
- [ ] `ivfflat` index visible on `document_embeddings.embedding` via `\d document_embeddings`
- [ ] Insert 10K test embeddings; cosine similarity query returns in <500ms (EXPLAIN ANALYZE)
- [ ] Redis `SetStringAsync` with 300s TTL; TTL confirmed with Redis `TTL` command
- [ ] Simulate Redis disconnect; verify CacheService falls back to DB and logs `Warning`
- [ ] Exponential back-off: verify 3 retry attempts with increasing delays on `RedisException`

## Implementation Checklist
- [ ] Add `Pgvector.EntityFrameworkCore` and `StackExchange.Redis` NuGet packages
- [ ] Create migration enabling `CREATE EXTENSION IF NOT EXISTS vector`
- [ ] Create `DocumentEmbedding.cs` entity with `Vector(1536)` property
- [ ] Configure `ivfflat` index with `vector_cosine_ops` in `AppDbContext`
- [ ] Register Redis distributed cache with Upstash connection string from config
- [ ] Implement `CacheService.GetOrSetAsync` with Redis-first + PostgreSQL fallback
- [ ] Implement exponential back-off retry (1s, 2s, 4s; max 3 attempts) on Redis errors
- [ ] Register `CacheService` in DI; verify injection in a test controller
- [ ] Apply migration; verify extension and table in Supabase SQL editor
