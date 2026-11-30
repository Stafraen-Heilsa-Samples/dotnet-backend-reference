# Core

The Core folder contains shared components used across all layers of the service. In the Onion Architecture, the Core layer represents the innermost ring and contains the domain model, contracts, configuration, and shared abstractions that define the common vocabulary and behavior for the entire application. This layer has no dependencies on outer layers and establishes the foundation upon which all other layers are built.

The Core layer is the most stable part of the application and should change infrequently. It defines the contracts that external clients depend on, the configuration options that control application behavior, the exception types that represent domain errors, and the shared interfaces that enable loose coupling between layers.

## Relationship to Other Layers

The Core layer sits at the center of the Onion Architecture and is referenced by all other layers in the solution. It provides the common types and contracts that enable communication between layers while maintaining loose coupling. The dependency direction always points inward: outer layers depend on Core, but Core never depends on outer layers.

The Contracts project is particularly important as it defines the API surface that external clients depend on. It can be published as a separate NuGet package that client applications reference to ensure type-safe communication with the service. Changes to Core types should be made carefully as they can affect multiple layers and external consumers. Breaking changes to the Contracts project require version updates and coordination with client applications.

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.StandardProviders | Standard C# .NET implementations of common static framework elements (DateTime, Guid, etc.) wrapped as injectable services for testability |
| Directorate.Health.Library.FastEndpoints | Utility methods and extensions for FastEndpoints, used in Contracts for request binding attributes |

## Structure

The Core folder typically contains multiple projects organized by concern:

**Contracts** defines all data transfer objects (DTOs) used in API requests and responses. This project is packable and can be published as a NuGet package for external consumers. It contains a `Requests/` folder with request DTOs organized by domain, a `Responses/` folder with response DTOs organized by domain, and a `Models/` folder with shared model classes and enumerations.

**Configuration** contains strongly-typed configuration classes that map to `appsettings.json` sections, custom exception types, and shared interfaces. It includes an `Options/` folder with configuration classes using the ASP.NET Core Options pattern, an `Exceptions/` folder with custom exception types mapped to HTTP status codes, an `Interfaces/` folder with shared interface definitions including `IServiceRegistry`, and a `Security/` folder with authorization scope constants.

**Providers** (optional) contains utility services and data providers that wrap static framework elements for testability. It includes formatters, providers for DateTime/Guid generation, and other cross-cutting utilities.

**Domain** (optional) contains domain models, queries, and domain services when the application requires a rich domain model beyond simple DTOs.

### Contracts Design Principles

The contracts follow these design principles: immutable where possible using `required` properties, nullable reference types enabled for explicit null handling, JSON serialization attributes for consistent API formatting, validation attributes for request validation, and `[BindFrom]` attributes for FastEndpoints parameter binding.

### Configuration Options Pattern

Each configuration class includes a `SectionName` constant that matches the corresponding section in `appsettings.json`. Configuration classes use data annotation attributes for validation and are registered in the DI container using `services.Configure<TOptions>()`.

### Exception Types

Custom exception types are mapped to HTTP status codes by the exception handlers in the Clients layer. Common exceptions include `ResourceNotFoundException` (maps to 404), `ResourceAlreadyExistsException` (maps to 409), `ArgumentExtendedException` (maps to 400), and `AuthenticationException` (maps to 403).

### IServiceRegistry Interface

The `IServiceRegistry` interface is the foundation of the modular dependency injection pattern. Each project implements this interface in a `ServiceRegistry.cs` file to register its services with the DI container. The interface defines a single method: `void Register(IServiceCollection services, IConfiguration configuration)`.

## Do's and Don'ts

### Do's

- Keep the Core layer free of dependencies on outer layers; it should only reference .NET framework libraries and approved internal packages
- Use the Options pattern for all configuration with strongly-typed classes and validation attributes
- Define clear, focused interfaces that follow the Interface Segregation Principle
- Make contracts immutable where possible using `required` properties and init-only setters
- Use nullable reference types consistently to make null handling explicit
- Version the Contracts NuGet package following semantic versioning for breaking changes
- Document all public types and members with XML documentation comments
- Use custom exception types for domain-specific errors rather than generic exceptions

### Don'ts

- Do not add dependencies on outer layers (Endpoints, Managers, Repositories, Clients) from Core
- Do not include business logic in Core; it should only contain data structures and abstractions
- Do not make breaking changes to Contracts without incrementing the major version
- Do not use static methods directly; wrap them in injectable services for testability
- Do not hardcode values that should be configurable; use the Options pattern
- Do not create overly broad interfaces; prefer focused, single-purpose interfaces
- Do not skip XML documentation; it is required for NuGet package documentation
