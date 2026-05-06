# Findings Registry (Active)

> **Constraints**: 40 entries max (oldest entries archived when limit reached)

## Index

```yaml
server/PropelIQ.Api/Entities/Session.cs: [F001]
server/PropelIQ.Api/Program.cs: [F002, F003]
server/PropelIQ.Api/Controllers/HealthController.cs: [F002]
server/PropelIQ.Api/appsettings.Development.json: [F004]
app/src/pages/HealthCheck.tsx: [F005]
app/package.json: [F006]
```

## Active Findings

```yaml
- id: F001
  file: server/PropelIQ.Api/Entities/Session.cs
  cat: security
  issue: session token stored in plaintext in database
  cause: SessionToken property holds raw bearer token; no hashing before persistence

- id: F002
  file: server/PropelIQ.Api/Program.cs
  cat: security
  issue: UseAuthentication missing from middleware pipeline
  cause: app.UseAuthorization called without preceding app.UseAuthentication

- id: F003
  file: server/PropelIQ.Api/Controllers/HealthController.cs
  cat: architecture
  issue: health controller shadows framework health check endpoint
  cause: [HttpGet("/health")] conflicts with MapHealthChecks("/health"); controller wins

- id: F004
  file: server/PropelIQ.Api/appsettings.Development.json
  cat: security
  issue: development database credentials committed to repository
  cause: plaintext password in connection string tracked by git

- id: F005
  file: app/src/pages/HealthCheck.tsx
  cat: quality
  issue: WCAG AA contrast failure on secondary text element
  cause: text-gray-500 on white yields 4.375:1 ratio; minimum required 4.5:1

- id: F006
  file: app/package.json
  cat: security
  issue: vulnerable npm dependencies esbuild and vite
  cause: esbuild <=0.24.2 CORS bypass CVE; vite <=6.4.1 path traversal CVE
```

## Archive Reference

- Archived findings: `.propel/learnings/findings-archive.md`
- Archive is write-only (never read to save tokens)
