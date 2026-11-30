# Repositories

The Repositories folder contains the data access layer of the service. In the Onion Architecture, the Repositories layer sits in the Infrastructure ring, providing the concrete implementations for data persistence and external system integration. Repositories abstract database interactions and external API calls, providing a clean interface for the manager layer to persist and retrieve data without knowledge of the underlying technology.

This layer is responsible for all data access operations including database queries, external API calls, and integration with other systems. Repositories should not contain business logic; they focus purely on data access and return database models that managers transform to domain models.

## Relationship to Other Layers

Repositories are called by managers and should not be accessed directly by endpoints. They depend on Core for configuration and shared types but should not depend on Managers or Endpoints. The dependency flow is: Endpoints → Managers → Repositories, with all layers depending on Core for shared types.

Repositories return database models (prefixed with `Db`, e.g., `DbUser`, `DbProcedure`) that managers transform to domain models using transformer classes. This separation ensures that database schema changes are isolated to the repository layer and do not affect the rest of the application.

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.Dapper | Utility methods to standardize Dapper ORM usage including resilient query extensions with retry logic and bulk operation providers |
| Directorate.Health.Library.HealthChecks | Utility methods to standardize health check implementations for verifying database connectivity |
| Directorate.Health.Library.Prometheus | Utility methods for Prometheus metric collection including database request duration histograms |
| Directorate.Health.Library.StandardProviders | Standard C# .NET implementations of common static framework elements wrapped as injectable services |
| Directorate.Health.Library.HttpExtensions | .NET library containing standard ASP.NET Http extension logic including retry logic for external API calls |
| Directorate.Health.Library.ApikeyAuthentication | Standard implementation of API key authentication, used for API key data access |

## Structure

Each repository project typically contains:

**DataAccess classes** implement the data access operations. Each class focuses on a specific domain area (e.g., `UserDataAccess`, `ProcedureDataAccess`) and implements an interface. Data access classes use Dapper for SQL Server databases and may use other technologies for external systems.

**Models/** contains database entity models that map directly to database tables. Models are prefixed with `Db` (e.g., `DbUser`, `DbProcedure`) to distinguish them from domain models. Models should be simple POCOs without business logic.

**Interfaces/** contains contracts for data access operations. Interfaces are defined separately from implementations to enable dependency injection and testability. Interface names follow the pattern `I{EntityName}DataAccess` (e.g., `IUserDataAccess`).

**HealthChecks/** contains health check implementations that verify database connectivity. Health checks are used by Kubernetes probes to determine if the service is ready to accept traffic.

**Enums/** (optional) contains database-specific enumerations that map to database values.

**Providers/** (optional) contains specialized data providers for complex operations like bulk inserts.

**Constants.cs** defines connection string names and other constants used for keyed service registration.

**ServiceRegistry.cs** registers services with the dependency injection container, including database connections and data access services.

### Database Technology

All repositories use Dapper as the micro-ORM for database access. Dapper provides a thin layer over ADO.NET, allowing direct SQL queries while handling parameter binding and result mapping. The solution supports multiple database types including SQL Server (primary) and Oracle (for legacy system integration).

### Resilience

Database operations are wrapped with resilience policies using the `*ResilientAsync` extension methods from the Dapper library. This includes retry logic for transient failures with exponential backoff. All Dapper operations should use the resilient variants (e.g., `QueryResilientAsync`, `ExecuteResilientAsync`, `QuerySingleOrDefaultResilientAsync`).

### Metrics

All database operations are instrumented with Prometheus metrics. The `DatabaseRequestDuration` histogram tracks query execution time by operation type (SELECT, INSERT, UPDATE, DELETE, INSERT_BULK), enabling performance monitoring and alerting. Metrics are recorded using the `IDatabaseMetricsProvider` interface.

### Connection Management

Database connections are managed through the dependency injection container using keyed services. Each database has a named connection registered in the service container, allowing repositories to request the appropriate connection:

```csharp
services.AddKeyedScoped<IDbConnection>(
    Constants.YourDatabaseConnectionName,
    (sp, key) => CreateConnection(configuration));
```

Repositories receive connections through constructor injection using the `[FromKeyedServices]` attribute:

```csharp
public class YourDataAccess(
    [FromKeyedServices(Constants.YourDatabaseConnectionName)] IDbConnection connection,
    IDatabaseMetricsProvider metricsProvider)
```

### External API Access

For repositories that access external APIs (e.g., AccessGUDID, Snowstorm), the pattern is similar but uses `HttpClient` with retry policies from the HttpExtensions library. These repositories typically include health checks that verify API connectivity.

## Do's and Don'ts

### Do's

- Use Dapper with resilient query methods (`*ResilientAsync`) for all database operations
- Instrument all database operations with Prometheus metrics using `IDatabaseMetricsProvider`
- Implement health checks for all database connections and external APIs
- Use keyed services for multiple database connections
- Return database models (prefixed with `Db`) and let managers handle transformation
- Use parameterized queries to prevent SQL injection
- Use `OUTPUT INSERTED.*` pattern for efficient entity creation with ID retrieval
- Use `COALESCE` pattern for partial updates to preserve existing values

### Don'ts

- Do not include business logic in repositories; they should focus purely on data access
- Do not return domain models from repositories; return database models for transformation
- Do not access repositories directly from endpoints; always go through managers
- Do not skip resilience patterns; all database operations should use retry logic
- Do not skip metrics instrumentation; it is required for observability
- Do not hardcode connection strings; use the Options pattern with keyed services
- Do not use raw SQL string concatenation; always use parameterized queries
