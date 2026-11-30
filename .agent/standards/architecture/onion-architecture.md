# Onion Architecture

Dependency flow is strictly inward: Endpoints -> Managers -> Repositories -> Core.

## Layers
- **Clients/** - Entry points, composition root (Program.cs)
- **Endpoints/** - FastEndpoints API definitions, HTTP concerns only
- **Managers/** - Business logic, orchestrates repositories, returns DTOs
- **Repositories/** - Data access via Dapper, returns `Db`-prefixed models
- **Core/** - Contracts, configuration, exceptions, domain models, no outer dependencies
- **DependencyInjection/** - ServiceRegistry wiring via assembly scanning
- **Infrastructure/** - Cross-cutting utilities specific to this service

## Rules
- Endpoints never access Repositories directly
- Managers never have HTTP-specific logic
- Repositories return database models; Managers transform via custom Transformer classes (`I{Entity}Transformer`). **Do not use AutoMapper, Mapster, or similar mapping libraries.**
- Core never depends on outer layers
- Each layer has its own `ServiceRegistry.cs` implementing `IServiceRegistry`
- Repository DTOs and Contract DTOs are strictly separate types

## Data Access Rules (Dapper)
- **Strictly No Entity Framework**: Never inject, scaffold, or use Entity Framework Core or `DbContext`.
- **Async by Default**: All Dapper calls must be asynchronous (e.g., `QueryAsync`, `ExecuteAsync`, `QuerySingleOrDefaultAsync`).
- **Security**: Always use parameterized queries. Never use string interpolation (`$""`) or concatenation for SQL parameters to prevent SQL injection.
- **Connection Management**: Repositories must use an injected `IDbConnectionFactory` (or similar interface) to create database connections, not raw `SqlConnection` strings.