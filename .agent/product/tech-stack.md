# Tech Stack & AI Developer Instructions

This document defines the technology stack and strict coding guidelines for .NET backend API services at the Directorate of Health (Iceland). **AI Agents: You must strictly adhere to these rules and utilize the specified internal packages. Never deviate or guess.**

## 1. Core Technology Stack
- **Runtime:** .NET 10.0, C# with nullable reference types (`<TargetFramework>net10.0</TargetFramework>`).
- **Domain Context:** Icelandic health sector. Always use `NationalId` (10 digits) instead of SSN. Use `is-IS` cultural formatting where applicable.
- **API Framework:** FastEndpoints (MVC controllers are strictly prohibited).
- **Data Access:** Dapper micro-ORM (Entity Framework is strictly prohibited). SQL Server primary, Oracle for legacy integration. Keyed DI for multiple database connections.
- **Observability:** Serilog with ECS format (Coralogix), Prometheus metrics (`/system/metrics`), Health checks (`/system/alive`, `/system/ready`).

## 2. Directorate NuGet Packages (Mandatory)
Source: `https://nuget.pkg.github.com/Stafraen-Heilsa/index.json`

**Rule:** You must use these internal packages for infrastructure concerns. **Do not** install standard public equivalents from `nuget.org` unless explicitly instructed.

| Package | Purpose |
|---------|---------|
| Directorate.Health.Library.Dapper | Resilient query extensions, SafeOpenAsync, bulk operations |
| Directorate.Health.Library.FastEndpoints | UseFastEndpointsAndConfigure with JSON config, ProblemDetails, HEAD support |
| Directorate.Health.Library.FastEndpoints.VersionEndpoint | /api/version endpoint |
| Directorate.Health.Library.Serilog | AddLoggingConfiguration, UseLogging, ECS format |
| Directorate.Health.Library.Prometheus | AddPrometheusMetrics, UsePrometheusMetrics, metric providers |
| Directorate.Health.Library.HealthChecks | AddHealthMonitoring, UseHealthMonitoring |
| Directorate.Health.Library.AspMiddleware | AddTracingMiddleware, UseTracingMiddleware, header propagation |
| Directorate.Health.Library.ApikeyAuthentication | API key authentication scheme |
| Directorate.Health.Library.HttpExtensions | ConfigureAsPrivateHttpServer, HTTP client extensions, Polly retry policies |
| Directorate.Health.Library.StandardProviders | DateTime/Guid/JSON providers, BaseDbConfiguration, BaseApiConfiguration |
| Directorate.Health.Library.UnitTestFramework | Dapper mock helpers, solution/assembly extensions |
| Directorate.Health.Library.Spectre | Console output for CLI apps |
| Directorate.Health.Library.VersionEndpoint | /api/version for WebAPI (controller/minimal API) |
| Digital.Health.Library.DependencyInjection | AddServiceRegistries assembly scanning |
| Digital.Health.Library.DependencyInjection.Abstractions | IServiceRegistry interface |

## 3. Architecture Constraints (Strict Onion)
- **Core Layer:** Zero external dependencies. Contains Contracts (DTOs), Exceptions, and Domain Models.
- **Repositories Layer:** Data access only. Returns `Db`-prefixed models.
- **Managers Layer:** Business logic. Orchestrates repositories. Never contains HTTP logic. Transforms `Db` models to Contract DTOs using explicit `Transformer` classes.
- **Endpoints Layer:** FastEndpoints only. HTTP concerns only. No business logic.
- **Clients Layer:** Entry points (`Program.cs` or CLI Main).

## 4. Strictly Prohibited Technology
Never generate code using or referencing the following:
- **Entity Framework Core:** Use Dapper.
- **MVC Controllers:** Use FastEndpoints (`[ApiController]`, `ControllerBase`, and `[Route]` are banned).
- **AutoMapper / Mapster:** Use explicit custom `Transformer` classes.
- **MediatR:** Use direct dependency injection of Managers.
- **Hangfire / Quartz:** Background jobs are separate K8s CronJobs, not in-process.

## 5. API & Endpoints (FastEndpoints)
- Endpoints must inherit from FastEndpoints base classes (e.g., `Endpoint<TRequest, TResponse>`).
- Do not catch exceptions in Endpoints; use `ep.DontCatchExceptions()` and let the custom `IExceptionHandler` chain return RFC 7807 ProblemDetails.
- Input validation must use FluentValidation in the `Endpoints/Validators/` folder.
- All endpoints must require authorization by default using `Directorate.Health.Library.ApikeyAuthentication`.
- List responses must be wrapped in a specific Response class (e.g., `GetDevicesResponse`), never a raw `IEnumerable`.

## 6. Data Access (Dapper)
- **Resilient Methods:** Never use standard Dapper methods. You must use `*ResilientAsync` (e.g., `QueryResilientAsync`) from `Directorate.Health.Library.Dapper`.
- **Security:** Always use parameterized queries. String interpolation for SQL variables is strictly banned.
- **Connections:** Use keyed DI for connections (`AddKeyedScoped<IDbConnection>`) and library extensions like `SafeOpenAsync`.
- **Migrations:** Do not generate C# migrations. Use numbered `.sql` scripts in the `SQL/` folder with `IF NOT EXISTS` idempotency.

## 7. Background Jobs (K8s CronJobs)
- Jobs are built as separate Console Apps in the `Clients/` folder using `Microsoft.Extensions.Hosting`.
- **CRITICAL:** Because these are K8s CronJobs, they must exit when finished. Do not write infinite `while` loops in the `IHostedService`. Inject `IHostApplicationLifetime` and call `StopApplication()` upon task completion. Return exit code 0 on success, 100 on fatal error.
- Use `System.CommandLine` for argument parsing.

## 8. Observability & Security
- **Logging:** Use structured Serilog. Never use string interpolation in log templates.
- **PII Masking:** Never log PII (`NationalId`, names) or secrets. You must explicitly mask or ignore PII properties before logging objects.
- **Metrics:** Track database request durations using `IMetricsProvider` injected into Repositories.
- **Vault:** Application settings must support `appsettings.override.json` populated by HashiCorp Vault.

## 9. Code Quality & Testing
- Nullable reference types are enabled. Fix all `CS8618` warnings. `TreatWarningsAsErrors` is `true`.
- All public members require XML documentation explaining *why*, not just *what*.
- **Unit Tests:** Use xUnit, Moq, and FluentAssertions. Name tests using `MethodName_StateUnderTest_ExpectedBehavior`. Mock Repositories for Manager tests.
- **Integration Tests:** Do not mock Dapper. Test Repositories against a real test database.