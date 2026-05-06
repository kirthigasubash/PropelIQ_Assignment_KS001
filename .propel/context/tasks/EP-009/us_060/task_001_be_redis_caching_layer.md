# Task - TASK_001

## Requirement Reference
- **User Story**: US_060 — Redis Caching Layer Implementation
- **Story Location**: `.propel/context/tasks/EP-009/us_060/us_060.md`
- **Acceptance Criteria**:
  - AC-1: `slots:{date}` TTL 300s; cache hit ≤50ms.
  - AC-2: `insurance:all` TTL 86400s; no DB query on cache hit.
  - AC-3: Slot booked → `slots:{date}` invalidated immediately.
  - AC-4: `embed:{doc_id}:{model_version}` TTL 86400s.
  - AC-5: Redis unavailable → DB fallback; no crash; cache-miss warn logged.
- **Edge Cases**:
  - Stale slot race condition → DB partial unique index as final arbiter; 409 on conflict.
  - Redis full → `allkeys-lru` eviction policy.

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
| Cache | Redis 7.0+ (Upstash) | StackExchange.Redis 2.7+ |
| Database | PostgreSQL | 15+ |
| Mobile | N/A | N/A |

## AI References (AI Tasks Only)
| Reference Type | Value |
|----------------|-------|
| **AI Impact** | No |
| **AIR Requirements** | AIR-O04 (cache embeddings TTL 24h) |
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
Consolidate and formalize the Redis caching patterns that are referenced in multiple earlier tasks (EP-001, EP-003, EP-004) into a single `CacheService` with typed key helpers, TTL constants, and a graceful fallback wrapper. Verify `allkeys-lru` eviction is configured on Upstash. Add cache hit/miss Serilog structured metrics.

## Dependent Tasks
- `EP-DATA/us_011/task_001_db_pgvector_redis_config.md` — `CacheService.GetOrSetAsync` base implementation exists; this task formalises and extends it.

## Impacted Components
- `server/PropelIQ.Api/Services/CacheService.cs` — MODIFY (extend with new keys and fallback)
- `server/PropelIQ.Api/Services/CacheKeys.cs` — new constants file

## Implementation Plan
1. Create `CacheKeys.cs` with static helpers:
   - `Slots(date)` → `"slots:{date:yyyy-MM-dd}"` TTL `300`.
   - `InsuranceAll()` → `"insurance:all"` TTL `86400`.
   - `Embedding(docId, modelVersion)` → `"embed:{docId}:{modelVersion}"` TTL `86400`.
   - `IntakeSession(id)` → `"intake:session:{id}"` TTL `900`.
2. Extend `CacheService.GetOrSetAsync<T>(key, factory, ttl)`:
   - Wrap `StackExchange.Redis` calls in try/catch `RedisException`.
   - On catch → log `Serilog.Warning("Redis unavailable, falling back to DB for key {Key}", key)`; execute `factory` directly.
   - On cache hit → increment `cache.hit:{key_prefix}` counter (Serilog structured log).
3. Ensure slot cache invalidation in `BookingService.CreateBookingAsync` calls `_cache.Remove(CacheKeys.Slots(slotDate))`.
4. Verify Upstash configuration: set `maxmemory-policy = allkeys-lru` via Upstash dashboard or IaC.
5. Document all cache keys and TTLs in `docs/cache-strategy.md`.

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Api/Services/CacheKeys.cs` | Typed cache key constants |
| MODIFY | `server/PropelIQ.Api/Services/CacheService.cs` | Add fallback + hit/miss logging |
| CREATE | `docs/cache-strategy.md` | Cache key registry and TTL documentation |

## Build Commands
```bash
dotnet run --project server/PropelIQ.Api
```

## Implementation Validation Strategy
- GET /slots with Redis running → response ≤50ms on second call (cache hit logged)
- Book slot → `slots:{date}` key evicted; next slot query hits DB
- Redis stopped → slot query falls back to DB; app does not crash
- `insurance:all` → served from cache on second lookup; no DB query logged

## Implementation Checklist
- [ ] Create `CacheKeys.cs` with all typed key helpers and TTL constants
- [ ] Wrap all Redis calls with try/catch fallback to DB factory
- [ ] Log cache hit/miss with structured Serilog events
- [ ] Confirm `slots:{date}` invalidated on booking creation
- [ ] Verify `allkeys-lru` eviction policy on Upstash
- [ ] Document cache keys, TTLs, and invalidation triggers in `docs/cache-strategy.md`
