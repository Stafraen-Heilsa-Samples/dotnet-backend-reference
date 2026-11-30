# DependencyInjection

The DependencyInjection folder contains the centralized dependency injection infrastructure for the service. In the Onion Architecture, this layer serves as the composition root infrastructure that wires together all the application components. While not a traditional layer in the Onion model, it provides the mechanism for automatically discovering and registering services from all projects in the solution, enabling the loose coupling that the architecture requires.

This layer implements the ServiceRegistry pattern, which allows each project to be responsible for registering its own services while maintaining a single point of assembly discovery. This approach keeps registration logic close to the services being registered while enabling automatic discovery of new services without modifying the main application.

## Relationship to Other Layers

The DependencyInjection layer is referenced by the Clients layer and references all other layers indirectly through assembly scanning. It serves as the glue that connects all components of the application, enabling the dependency inversion principle that is central to the Onion Architecture.

At application startup, the `AddServiceRegistries` method scans all loaded assemblies for `IServiceRegistry` implementations and invokes them to register their services. This creates the complete object graph that the application needs to function, with dependencies flowing inward from outer layers to inner layers.

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.ApikeyAuthentication | Standard implementation of API key authentication, registered for validating incoming API requests |
| Directorate.Health.Library.StandardProviders | Standard C# .NET implementations of common static framework elements wrapped as injectable services |
| Directorate.Health.Library.Dapper | Utility methods for Dapper ORM including bulk operation providers and resilient query extensions |
| Directorate.Health.Library.Prometheus | Utility methods for Prometheus metric collection, registered for database and cache metrics |
| Directorate.Health.Library.FastEndpoints.VersionEndpoint | Standard endpoint for version information, registered during service discovery |

## Structure

The DependencyInjection folder contains a single project with the following components:

**ServiceCollectionExtensions.cs** provides the `AddServiceRegistries` extension method that discovers and invokes all `IServiceRegistry` implementations. This is the entry point called from `Program.cs` to wire up the entire application.

**AssemblyExtensions.cs** provides utilities for loading and scanning assemblies to find `IServiceRegistry` implementations.

**Registries/** contains registry implementations that configure cross-cutting concerns. The `ConfigurationRegistry.cs` binds all configuration sections to strongly-typed options classes. Additional registries may be added for library-specific configuration such as `LibraryPrometheusRegistry.cs` for metrics providers or `LibraryDapperRegistry.cs` for bulk operation providers.

### ServiceRegistry Pattern

The solution uses a custom ServiceRegistry pattern for dependency injection. Each project that needs to register services implements the `IServiceRegistry` interface with a `Register` method. At application startup, all implementations are discovered through reflection and invoked to register their services.

This pattern provides several benefits: decentralization keeps registration logic close to the services being registered, discoverability means new services are automatically discovered without modifying the main application, and modularity allows projects to be added or removed without changing the startup code.

### IServiceRegistry Interface

The `IServiceRegistry` interface is defined in `Core/Configuration/Interfaces/DependencyInjection/` and defines a single method:

```csharp
public interface IServiceRegistry
{
    void Register(IServiceCollection services, IConfiguration configuration);
}
```

Each project implements this interface in a `ServiceRegistry.cs` file to register its services.

### Service Lifetimes

The solution uses the following service lifetime conventions: Singleton for services that are expensive to create and can be safely shared across requests (such as HttpClient factories and certificate loaders), Transient for services that are lightweight and should be created fresh for each use (most managers and data access classes use transient lifetime), and Scoped for services that should be shared within a single request but not across requests (such as database connections).

### Keyed Services

For services that need multiple implementations (like database connections to different databases), the solution uses keyed services:

```csharp
services.AddKeyedScoped<IDbConnection>(
    Constants.YourDatabaseConnectionName,
    (sp, key) => CreateConnection(configuration));
```

Consumers request the specific implementation by key using the `[FromKeyedServices]` attribute:

```csharp
public class YourDataAccess(
    [FromKeyedServices(Constants.YourDatabaseConnectionName)] IDbConnection connection)
```

## Do's and Don'ts

### Do's

- Implement `IServiceRegistry` in each project that needs to register services
- Keep registration logic close to the services being registered
- Use the appropriate service lifetime (Singleton, Scoped, Transient) based on the service's requirements
- Use keyed services for multiple implementations of the same interface (e.g., multiple database connections)
- Bind configuration sections to strongly-typed options classes in the ConfigurationRegistry
- Register library-specific services in dedicated registry classes for organization

### Don'ts

- Do not register services directly in Program.cs; use the ServiceRegistry pattern for modularity
- Do not create circular dependencies between registries; keep registration order-independent
- Do not use Singleton lifetime for services that hold request-specific state
- Do not hardcode connection strings or configuration values; use the Options pattern
- Do not skip registering health checks and metrics providers; they are required for observability
- Do not register services with overly broad interfaces; prefer focused, single-purpose interfaces
