# Infrastructure

The Infrastructure folder contains internal library projects that provide cross-cutting functionality used across the service. In the Onion Architecture, this layer sits in the outer Infrastructure ring and provides concrete implementations of shared utilities that are specific to this service but not part of the core business logic.

This folder is used for service-specific library code that doesn't fit into the standard Directorate.Health.Library.* packages but needs to be shared across multiple projects within the service. Common examples include custom console output utilities, service-specific middleware, or specialized data providers.

## Relationship to Other Layers

Infrastructure projects are referenced by other layers as needed, typically by Clients (for console applications) and Managers (for specialized utilities). They should not contain business logic and should not depend on the Endpoints, Managers, or Repositories layers.

The Infrastructure layer provides utilities that support the application but are not part of the core domain. These utilities are typically stateless and can be used across multiple projects within the service.

## Internal Libraries Used in This Layer

Infrastructure projects may reference the standard Directorate.Health.Library.* packages as needed for their implementation. Common dependencies include:

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.Spectre | Enhanced Spectre console components for CLI and console applications |

## Structure

The Infrastructure folder may contain one or more library projects:

**Library.Spectre** (example) provides enhanced console output utilities for CLI applications. It wraps the Spectre.Console library with service-specific extensions and interfaces for dependency injection.

Each infrastructure project typically contains:

**Interfaces/** contains contracts for the utilities provided by the library. Interfaces enable dependency injection and testability.

**Implementations/** contains the concrete implementations of the interfaces.

**ServiceRegistry.cs** registers services with the dependency injection container if the library needs to be registered during application startup.

### When to Use Infrastructure

Use the Infrastructure folder when you need to:

- Create service-specific utilities that don't fit into the standard library packages
- Wrap third-party libraries with service-specific interfaces for dependency injection
- Share code between multiple projects within the service that doesn't belong in Core
- Implement cross-cutting concerns that are specific to this service

### When Not to Use Infrastructure

Do not use the Infrastructure folder for:

- Business logic (belongs in Managers)
- Data access code (belongs in Repositories)
- API endpoint definitions (belongs in Endpoints)
- Shared contracts or configuration (belongs in Core)
- Utilities that could be useful across multiple services (should be a separate Directorate.Health.Library.* package)

## Do's and Don'ts

### Do's

- Keep infrastructure projects focused on specific cross-cutting concerns
- Define interfaces for all public functionality to enable dependency injection
- Include a ServiceRegistry.cs if the library needs to register services
- Document the purpose and usage of each infrastructure project
- Consider whether the functionality should be a separate library package if it could be useful across multiple services

### Don'ts

- Do not include business logic in infrastructure projects
- Do not create dependencies on Managers, Repositories, or Endpoints
- Do not duplicate functionality that already exists in Directorate.Health.Library.* packages
- Do not create infrastructure projects for code that belongs in Core
- Do not skip interface definitions; they are essential for testability
