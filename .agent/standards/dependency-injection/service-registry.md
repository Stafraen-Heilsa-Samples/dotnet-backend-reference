# Service Registry Pattern

Every project registers services via `IServiceRegistry` from `Digital.Health.Library.DependencyInjection.Abstractions`.

## Interface
```csharp
public interface IServiceRegistry
{
    void Register(IServiceCollection services, IConfiguration configuration);
}
```

## Per-Project Implementation
```csharp
public class ServiceRegistry : IServiceRegistry
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IYourManager, YourManager>();
        services.AddTransient<IYourTransformer, YourTransformer>();
    }
}
```

## Auto-Discovery in Program.cs
```csharp
builder.Services.AddServiceRegistries(builder.Configuration);
```
`AddServiceRegistries` from `Digital.Health.Library.DependencyInjection` scans all loaded assemblies for `IServiceRegistry` implementations and invokes `Register` on each.

## Service Lifetimes
- **Transient** - default for most classes (Managers, DataAccess, Transformers)
- **Scoped** - `IDbConnection` and request-specific state
- **Singleton** - expensive shared resources (HttpClient factories, certificate loaders)

## Rules
- Every project must have a `ServiceRegistry.cs`
- Never register services directly in Program.cs
- Use Options pattern for configuration binding
- Keep registration order-independent
