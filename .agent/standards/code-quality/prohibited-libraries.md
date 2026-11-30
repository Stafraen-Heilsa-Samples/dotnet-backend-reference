# Prohibited Libraries

These libraries must not be used in any Directorate backend service:

| Library | Reason | Alternative |
|---------|--------|-------------|
| MediatR | Unnecessary complexity | Direct dependency injection into Endpoints |
| elmah | Outdated error logging | Serilog with ECS format |
| Hangfire | In-process job scheduling | K8s CronJobs with console apps |
| Quartz | In-process job scheduling | K8s CronJobs with console apps |
| Entity Framework | ORM overhead, migration complexity | Dapper with resilient extensions |
| AutoMapper / Mapster | Magic string mapping, hidden complexity | Explicit `Transformer` classes or static extension methods |

## Rules
- Architecture tests (`ForbiddenLibraryTests`) enforce these restrictions automatically
- If Entity Framework exists in a legacy project, migrations are prohibited; use `SQL/` folder scripts instead
- Background jobs must be separate console apps, never in-process schedulers

## Background Jobs (K8s CronJobs)
- Background jobs must be built as separate Console Applications inside the `Clients/` folder.
- Console apps must use `Microsoft.Extensions.Hosting` (`Host.CreateDefaultBuilder()`) to reuse the existing `DependencyInjection` layer and DI container.
- Console apps must resolve a single `IManager` or "Job Runner" class from the DI container, execute the work, and exit cleanly so Kubernetes can track the job's completion status.