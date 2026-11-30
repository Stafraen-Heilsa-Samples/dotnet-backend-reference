# Background Jobs

Background jobs are separate console app CLIs, never `IHostedService` in the web API.

## Location
```
Clients/
  YourService/          # Web API
  YourConsoleApp/       # CLI for background jobs
```

## Structure
```
YourConsoleApp/
  Program.cs
  Main.cs               # IHostedService entry point
  ServiceRegistry.cs
  CommandHandlers/
  Commands/
```

## Program.cs Pattern
```csharp
var builder = Host.CreateDefaultBuilder(args)
    .ConfigureServices((builder, services) => {
        services.Configure<ConsoleLifetimeOptions>(o => o.SuppressStatusMessages = true);
        services.AddMemoryCache();
        services.AddSerilog(c => c.ReadFrom.Configuration(builder.Configuration));
        services.AddLoggingConfiguration(builder);
        services.AddServiceRegistries(builder.Configuration);
        services.AddHostedService<Main>();
    });
```

## Configuration
```
appsettings.json -> appsettings.override.json (Vault) -> UserSecrets (dev) -> Environment variables
```

## Deployment
- K8s CronJobs with separate `DockerfileCron`
- Vault: `agent-pre-populate-only: "true"` annotation
- Use `System.CommandLine` for CLI argument parsing
- Exit codes: 0 = success, 100 = fatal error

## Architecture Compliance
- The Console App is strictly a presentation/entry point layer, exactly like the Web API.
- **Delegation**: Commands and `Main.cs` must inject `IManager` interfaces to perform business logic.
- **No Direct Data Access**: Never inject Repositories or use Dapper directly inside the Console App.