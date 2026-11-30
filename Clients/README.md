# Clients

The Clients folder contains the application entry points for the service. In the Onion Architecture, this layer sits at the outermost ring and represents the infrastructure that hosts and runs the application. It is responsible for bootstrapping the application, configuring the HTTP pipeline, registering services, and hosting the API endpoints. The Clients layer depends on all other layers but is not depended upon by any, making it the composition root where all dependencies are wired together.

This layer handles all infrastructure concerns such as web server configuration, middleware setup, authentication schemes, logging configuration, and health monitoring. It translates HTTP requests into application operations and formats responses for external consumers.

## Relationship to Other Layers

The Clients layer sits at the top of the application architecture as the outermost ring of the Onion. It orchestrates the assembly of the complete application by discovering and registering services from the Endpoints, Managers, Repositories, and Core layers through the dependency injection system. The `Program.cs` file serves as the composition root where all dependencies are resolved and the application pipeline is configured.

This layer references all other layers but should not contain business logic. Its responsibility is purely infrastructural: receiving HTTP requests, delegating to the appropriate endpoints, and returning HTTP responses. Any business rules or data access logic should be delegated to the inner layers (Managers and Repositories respectively).

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.ApikeyAuthentication | Standard implementation of API key authentication for validating incoming requests using API keys stored in the authorization service |
| Directorate.Health.Library.AspMiddleware | Standard ASP.NET middleware implementations including tracing, correlation ID handling, and request/response logging |
| Directorate.Health.Library.FastEndpoints | Utility methods and extensions to standardize the way FastEndpoints is configured and used in applications |
| Directorate.Health.Library.FastEndpoints.VersionEndpoint | Standard endpoint implementation for serving version information including commit SHA and build metadata |
| Directorate.Health.Library.HealthChecks | Utility methods to standardize health check implementations for liveness and readiness probes |
| Directorate.Health.Library.Prometheus | Utility methods for Prometheus metric collection and exposure at the /system/metrics endpoint |
| Directorate.Health.Library.Serilog | Utility methods to standardize Serilog logging configuration with ECS format for Elasticsearch/Coralogix compatibility |
| Directorate.Health.Library.Spectre | Enhanced Spectre console components for CLI and console applications (used in administrator/console applications) |

## Structure

The Clients folder typically contains one or more application projects. A Web API Service Project (e.g., YourService) is the main ASP.NET Core web application that serves as the HTTP API entry point. It contains the `Program.cs` entry point that configures the application pipeline, `appsettings.json` for base configuration, an `ExceptionHandlers/` folder with custom exception handler implementations that map application exceptions to HTTP responses following RFC 7807 Problem Details format, a `Properties/` folder with launch settings, and a `wwwroot/` folder for static web assets.

A Console/Administrator Application (e.g., YourConsoleApp) is an optional command-line tool for administrative operations such as data synchronization or batch processing. It uses the System.CommandLine framework with a command-handler pattern and Spectre.Console for rich terminal output. It contains a `Commands/` folder with command definitions organized hierarchically, a `CommandHandlers/` folder with the business logic for each command, and `Interfaces/` and `Transformers/` folders for abstractions and data conversion.

### Application Startup Flow

When the web application starts, it performs the following steps in order: creates a bootstrap Serilog logger for startup logging, builds the WebApplication with configuration from multiple sources (appsettings.json, appsettings.override.json from Vault, environment variables, and optionally user secrets), reads security configuration to determine feature flags, configures JSON serialization with camelCase naming and enum string conversion, sets up the final Serilog logger configuration, registers all services via `AddServiceRegistries()` which discovers `IServiceRegistry` implementations, configures exception handlers and middleware, discovers and registers FastEndpoints from referenced assemblies, configures Swagger if not disabled, sets up authentication and authorization, adds health checks and Prometheus metrics, and finally builds and runs the application.

### Middleware Pipeline

The middleware pipeline processes requests in the following order: static file serving for cached endpoints, tracing middleware for correlation IDs, forwarded headers processing, output caching, exception handling, request/response logging, authentication, authorization, FastEndpoints routing, Swagger (if enabled), health monitoring, and Prometheus metrics.

### Configuration Sources

Configuration is loaded from multiple sources in order of precedence: `appsettings.json` provides the base configuration, `appsettings.override.json` contains Vault-injected overrides for sensitive values, environment variables provide runtime overrides, and user secrets are available when `AllowUserSecrets` is true during local development.

## Template Projects

### YourService

The YourService project is the main web API service template. It demonstrates the standard configuration for an ASP.NET Core application using FastEndpoints. Key components include:

**Program.cs** configures the complete application pipeline including Serilog logging, JSON serialization, dependency injection via the ServiceRegistry pattern, exception handling middleware, FastEndpoints discovery, Swagger documentation, API key authentication, health monitoring endpoints (/system/alive, /system/ready), and Prometheus metrics (/system/metrics).

**ExceptionHandlers/** contains exception handler implementations that map domain exceptions to appropriate HTTP responses. The `GeneralExceptionHandler` serves as a catch-all for unexpected errors (500), while `ValidationFailureExceptionHandler` handles validation errors (400). Additional handlers can be added for specific exception types like `ResourceNotFoundException` (404) or `AuthenticationException` (403).

### YourConsoleApp

The YourConsoleApp project is a template for command-line administrative tools. It demonstrates the command-handler pattern using System.CommandLine. Key components include:

**Commands/** contains command definitions organized hierarchically. The `MainRootCommand` serves as the entry point, with subcommands organized by domain (e.g., `DoctorCommands/`).

**CommandHandlers/** contains the business logic for each command, implementing interfaces defined in `Interfaces/CommandHandlers/`.

**CommandLine/CommandLineParser.cs** provides the command-line parsing infrastructure.

## Do's and Don'ts

### Do's

- Keep the Clients layer focused on infrastructure concerns only and delegate all business logic to Managers
- Use the ServiceRegistry pattern for dependency injection to maintain modularity
- Configure exception handlers to return consistent RFC 7807 Problem Details responses
- Use strongly-typed configuration classes bound from appsettings.json
- Implement health checks for both liveness (/system/alive) and readiness (/system/ready) probes
- Configure Prometheus metrics for observability
- Use Serilog with structured logging in ECS format for log aggregation
- Store sensitive configuration values in Vault and inject via appsettings.override.json

### Don'ts

- Do not place business logic in Program.cs or exception handlers; delegate to Managers
- Do not access repositories directly from the Clients layer; always go through Managers
- Do not hardcode configuration values; use the Options pattern with strongly-typed classes
- Do not commit sensitive values to appsettings.json; use Vault for secrets
- Do not disable Swagger in development environments; it aids API exploration and testing
- Do not skip health check implementation; they are required for Kubernetes deployments
- Do not use synchronous logging; Serilog async sinks should be configured for production
