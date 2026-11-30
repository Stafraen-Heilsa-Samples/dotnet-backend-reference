# Managers

The Managers folder contains the business logic layer of the service. In the Onion Architecture, the Managers layer sits in the Application Services ring, between the outer infrastructure layers (Endpoints, Clients) and the inner domain/data access layers (Repositories, Core). Managers implement the core application logic, orchestrating operations between the endpoint layer and the repository layer. They handle validation, data transformation, and coordination of complex operations.

This layer is the heart of the application where business rules are implemented. Managers receive requests from endpoints, apply business logic, call repositories for data access, transform data between layers, and return results. They should not have direct knowledge of HTTP concepts; they work with domain models and throw domain exceptions that are mapped to HTTP responses by the endpoint layer.

## Relationship to Other Layers

Managers sit between the endpoint layer (above) and the repository layer (below). They depend on Repositories for data access and Core for shared types, configuration, and exceptions. Endpoints depend on Managers but Managers should never depend on Endpoints.

The dependency flow is: Endpoints → Managers → Repositories, with all layers depending on Core for shared types. Managers orchestrate the flow of data between layers, applying business rules and transforming data as needed. They are the only layer that should contain business logic.

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.ApikeyAuthentication | Standard implementation of API key authentication, used for API key accessor interfaces |
| Directorate.Health.Library.StandardProviders | Standard C# .NET implementations of common static framework elements (DateTime, Guid, etc.) wrapped as injectable services for testability |
| Directorate.Health.Library.AspMiddleware | Standard ASP.NET middleware implementations, used for correlation ID and tracing context access |
| Directorate.Health.Library.HttpExtensions | .NET library containing standard ASP.NET Http extension logic including retry logic for external API calls |

## Structure

Each manager project typically contains:

**Manager classes** implement the core business logic. Each manager focuses on a specific domain area and implements one or more interfaces. Managers are named after their domain (e.g., `TokenManager`, `UserManager`, `ProcedureManager`).

**Interfaces/** contains contracts for manager operations. Interfaces are defined separately from implementations to enable dependency injection and testability. Interface names follow the pattern `I{ManagerName}` (e.g., `ITokenManager`).

**Transformers/** contains data transformation logic for converting between database models and domain models. Transformers implement interfaces (e.g., `IUserTransformer`) and are injected into managers. They keep the conversion logic separate from business logic.

**Contracts/** (optional) contains manager-specific contracts that are not part of the public API, such as internal claim names or token structures.

**ServiceRegistry.cs** registers services with the dependency injection container. Managers are typically registered with transient lifetime.

### Design Principles

The manager layer follows these design principles:

**Single Responsibility** means each manager focuses on a specific domain area. A `TokenManager` handles token generation and validation, while a `UserManager` handles user CRUD operations.

**Interface Segregation** means managers implement focused interfaces rather than large monolithic contracts. This enables consumers to depend only on the operations they need.

**Dependency Injection** means managers receive their dependencies through constructor injection, enabling testability. All dependencies should be interfaces, not concrete implementations.

**Transformation** means managers use transformer classes to convert between database models and domain models, keeping the conversion logic separate from business logic.

### Service Registration

Each manager project contains a `ServiceRegistry.cs` file that implements `IServiceRegistry`. These registries are discovered at startup and register the manager services with the dependency injection container. Managers are typically registered with transient lifetime:

```csharp
public void Register(IServiceCollection services, IConfiguration configuration)
{
    services.AddTransient<IYourManager, YourManager>();
    services.AddTransient<IYourTransformer, YourTransformer>();
}
```

## Do's and Don'ts

### Do's

- Keep business logic in managers; this is the appropriate layer for business rules
- Use transformer classes to convert between database models and domain models
- Implement focused interfaces that follow the Interface Segregation Principle
- Use dependency injection for all dependencies to enable testability
- Throw domain-specific exceptions (e.g., `ResourceNotFoundException`) that are mapped to HTTP responses
- Use the `createdBy` parameter pattern for audit trails when creating or modifying data
- Validate business rules before calling repositories

### Don'ts

- Do not include HTTP-specific logic in managers; they should be HTTP-agnostic
- Do not access the database directly; always go through Repositories
- Do not return database models from managers; transform to domain models or DTOs
- Do not catch and swallow exceptions; let them propagate to be handled by exception handlers
- Do not hardcode configuration values; use the Options pattern with injected configuration
- Do not create managers with too many responsibilities; split into focused managers
- Do not skip transformer interfaces; they enable testability and separation of concerns
