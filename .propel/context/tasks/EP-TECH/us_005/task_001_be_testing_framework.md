# Task - TASK_001

## Requirement Reference
- **User Story**: US_005 — xUnit + Moq Testing Framework Setup
- **Story Location**: `.propel/context/tasks/EP-TECH/us_005/us_005.md`
- **Acceptance Criteria**:
  - AC-1: `dotnet test` executes all tests; produces XML results file and Coverlet coverage report.
  - AC-2: Unit tests using Moq to mock dependencies compile and run without live DB or external services.
  - AC-3: CI pipeline reports coverage for business-logic assemblies; commits dropping below 80% flagged as warnings.
  - AC-4: `dotnet test --filter Category=Integration` runs only integration tests targeting a TestContainers PostgreSQL instance.
  - AC-5: Failing test output shows test name, expected value, actual value, and stack trace.
- **Edge Cases**:
  - TestContainers unable to pull PostgreSQL image in CI: integration tests skipped with clear log message; unit tests still pass.
  - Flaky tests: tagged `[Trait("Flaky","true")]` and excluded from main gate; tracked in backlog.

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
| Testing | xUnit | 2.7+ |
| Mocking | Moq | 4.20+ |
| Coverage | Coverlet | 6.0+ |
| Integration Test DB | TestContainers | 3.x |
| Database | PostgreSQL (via TestContainers) | 15+ |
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
Create the `PropelIQ.Tests` xUnit test project wired to the main API project. Installs Moq for dependency mocking, Coverlet for code coverage collection, and TestContainers for isolated PostgreSQL integration tests. Establishes the convention patterns (trait categories, fixture base classes, mock factories) that all future test files must follow. Wires coverage threshold (80%) into the CI test step.

## Dependent Tasks
- `EP-TECH/us_002/task_001_be_api_scaffold.md` — Backend project must exist before test project is added.

## Impacted Components
- `server/PropelIQ.Tests/` — new xUnit test project
- `server/PropelIQ.Tests/PropelIQ.Tests.csproj` — project file with test package references
- `server/PropelIQ.Tests/Fixtures/` — shared test fixtures (DB, WebApplicationFactory)
- `server/PropelIQ.sln` — solution file updated with test project reference

## Implementation Plan
1. Create xUnit test project: `dotnet new xunit -n PropelIQ.Tests -o server/PropelIQ.Tests`; add to solution.
2. Add NuGet packages: `Moq`, `Coverlet.Collector`, `Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio`, `Testcontainers.PostgreSql`, `Microsoft.AspNetCore.Mvc.Testing`.
3. Add project reference from `PropelIQ.Tests` to `PropelIQ.Api`.
4. Configure Coverlet in `PropelIQ.Tests.csproj`: `<CollectCoverage>true</CollectCoverage>` with `CoverageThreshold` = 80 for line coverage.
5. Create `Fixtures/PostgreSqlFixture.cs`: class implementing `IAsyncLifetime`, spins up TestContainers PostgreSQL instance; exposes `ConnectionString`.
6. Create `Fixtures/WebApplicationFactoryFixture.cs`: extends `WebApplicationFactory<Program>` to override DB connection with TestContainers string.
7. Write a sample unit test (`HealthControllerTests.cs`) using Moq; write a sample integration test (`HealthIntegrationTests.cs`) tagged `[Trait("Category","Integration")]`.
8. Add conditional CI logic note: if TestContainers unavailable, integration category skip pattern.

## Current Project State
```
server/
├── PropelIQ.sln
└── PropelIQ.Api/
    ├── PropelIQ.Api.csproj
    ├── Program.cs
    ├── Data/AppDbContext.cs
    ├── Controllers/HealthController.cs
    └── Migrations/
```

## Expected Changes
| Action | File Path | Description |
|--------|-----------|-------------|
| CREATE | `server/PropelIQ.Tests/PropelIQ.Tests.csproj` | xUnit project file with Moq, Coverlet, TestContainers |
| CREATE | `server/PropelIQ.Tests/Fixtures/PostgreSqlFixture.cs` | TestContainers PostgreSQL fixture |
| CREATE | `server/PropelIQ.Tests/Fixtures/WebApplicationFactoryFixture.cs` | API integration test factory |
| CREATE | `server/PropelIQ.Tests/Unit/HealthControllerTests.cs` | Sample unit test with Moq |
| CREATE | `server/PropelIQ.Tests/Integration/HealthIntegrationTests.cs` | Sample integration test (Category=Integration) |
| MODIFY | `server/PropelIQ.sln` | Add PropelIQ.Tests project reference |

## External References
- [xUnit 2.7 Documentation](https://xunit.net/docs/getting-started/netcore/cmdline)
- [Moq 4 Quickstart](https://github.com/moq/moq4#readme)
- [Coverlet Integration with xUnit](https://github.com/coverlet-coverage/coverlet#readme)
- [TestContainers for .NET — PostgreSQL](https://dotnet.testcontainers.org/modules/postgres/)
- [ASP.NET Core Integration Tests (WebApplicationFactory)](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-8.0)

## Build Commands
```bash
# Run all unit tests with coverage
dotnet test server/PropelIQ.Tests --collect:"XPlat Code Coverage" --results-directory ./coverage

# Run only integration tests
dotnet test server/PropelIQ.Tests --filter "Category=Integration"

# Run only unit tests (exclude integration)
dotnet test server/PropelIQ.Tests --filter "Category!=Integration"

# Generate coverage report (requires reportgenerator)
reportgenerator -reports:coverage/**/*.xml -targetdir:coverage/report
```

## Implementation Validation Strategy
- [ ] `dotnet test` executes without errors; XML results file generated in `coverage/`
- [ ] Coverlet report shows >80% line coverage for `PropelIQ.Api` business logic assemblies
- [ ] Sample Moq unit test passes without live DB connection
- [ ] `--filter Category=Integration` runs only integration tests using TestContainers
- [ ] Integration test creates PostgreSQL container, runs test, tears down container
- [ ] CI test step blocks commit when coverage drops below 80% (warning threshold)

## Implementation Checklist
- [x] Create `PropelIQ.Tests` xUnit project; add to solution
- [x] Add Moq, Coverlet, TestContainers, WebApplicationFactory NuGet packages
- [x] Add reference from `PropelIQ.Tests` → `PropelIQ.Api`
- [x] Configure Coverlet threshold (80%) in `PropelIQ.Tests.csproj`
- [x] Create `PostgreSqlFixture` using TestContainers PostgreSQL module
- [x] Create `WebApplicationFactoryFixture` overriding DB connection string
- [x] Write sample unit test using Moq (`HealthControllerTests`)
- [x] Write sample integration test tagged `[Trait("Category","Integration")]`
- [ ] Verify `dotnet test --filter Category=Integration` skips unit tests
- [ ] Confirm failing test output includes test name, expected, actual, and stack trace
