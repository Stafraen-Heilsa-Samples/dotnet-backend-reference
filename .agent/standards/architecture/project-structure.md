# Project Structure

```
your-service/
  Clients/
    YourService/          # Web API entry point (Program.cs)
    YourConsoleApp/       # CLI for background jobs (K8s CronJobs)
  Endpoints/
    Endpoints/            # Organized by domain
    Validators/           # FluentValidation request validators
    Examples/             # Swagger example objects
  Managers/
    Interfaces/
    Transformers/
  Repositories/
    DataAccess/
    Models/               # Db-prefixed POCOs
    Interfaces/
    HealthChecks/
  Core/
    Contracts/            # DTOs, packable as NuGet for frontend consumption
      Requests/
      Responses/
      Models/
    Configuration/
  DependencyInjection/
  Infrastructure/
  Tests/UnitTests/
  SQL/                    # Numbered database scripts
  .kube/                  # Kubernetes Helm charts
  .github/                # Workflows and CODEOWNERS
```

## Naming
- Solution: `your-service.sln`
- Assemblies: `Digital.Health.{Domain}.{Layer}.{Project}`
- Namespaces must start with `Digital.Health.`, `Directorate.Health.`, or `Ministry.Health.`
- Base the root namespace on the existing files in the current solution, or default to `Ministry.Health.` if unsure.
- Database models: `Db` prefix (e.g., `DbUser`)
- Interfaces: `I` prefix (e.g., `IUserManager`)
- Transformers: `I{Entity}Transformer`
- Use `NationalId` for Icelandic national identifiers, never `SSN`

## Database Migrations
- All database schema changes must be written as raw, numbered `.sql` scripts inside the `SQL/` folder (e.g., `001_CreateUsersTable.sql`).
- Do not generate C# migration files.

## FastEndpoints & Validation
- Endpoints must inherit from FastEndpoints base classes (e.g., `Endpoint<TRequest, TResponse>`, `EndpointWithoutRequest`).
- Place all input validation logic in FluentValidation classes inside the `Endpoints/Validators/` folder. Do not put validation logic inside Core or Managers.
- FastEndpoints will automatically wire up the validators; do not manually invoke them in the Endpoint's `HandleAsync` method.

## Testing
- **Managers**: Write Unit Tests using a mocking framework (like Moq or NSubstitute) to mock Repository interfaces.
- **Repositories**: Do not mock Dapper or `IDbConnection`. Write Integration Tests for Repositories using a real test database (e.g., Testcontainers).