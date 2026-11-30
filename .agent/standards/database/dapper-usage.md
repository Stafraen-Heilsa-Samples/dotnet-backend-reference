# Dapper Usage

Dapper micro-ORM with resilient query extensions. Entity Framework is prohibited.

## Resilient Queries
Always use `*ResilientAsync` variants:
```csharp
await connection.QueryResilientAsync<DbUser>(sql, parameters);
await connection.ExecuteResilientAsync(sql, parameters);
await connection.QuerySingleOrDefaultResilientAsync<DbUser>(sql, parameters);
```

## Connection Management
Use library connection extensions from `Directorate.Health.Library.Dapper`:
- `SafeOpenAsync` - opens connection safely, closes only if it was closed before
- `TryOpenAsync` - async open with sync fallback
- `TryBeginTransactionAsync` / `TryCommitAsync` / `TryRollbackAsync` - transaction helpers

Keyed DI for multiple databases:
```csharp
services.AddKeyedScoped<IDbConnection>(
    Constants.YourDatabaseConnectionName,
    (sp, key) => CreateConnection(configuration));
```

## Metrics Instrumentation
All database operations must track Prometheus metrics:
```csharp
using var timer = metricsProvider.DatabaseRequestDuration
    .WithLabels("SELECT", "User")
    .NewTimer();
```
Track by operation: SELECT, INSERT, UPDATE, DELETE, INSERT_BULK.

## Database Models
- Prefix with `Db` (e.g., `DbUser`, `DbProcedure`)
- Simple POCOs without business logic
- Map directly to database tables
- Managers transform to domain models via Transformer classes

## Rules
- Always use parameterized queries
- Use `OUTPUT INSERTED.*` for entity creation with ID retrieval
- Use `COALESCE` pattern for partial updates
- Never return database models from Managers; transform to Contract DTOs
- Always include resilience and defensive coding for database communication
