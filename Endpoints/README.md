# Endpoints

The Endpoints folder contains the API endpoint definitions for the service. In the Onion Architecture, the Endpoints layer sits in the outer ring alongside the Clients layer and serves as the interface between HTTP requests and the application's business logic. Endpoints are implemented using the FastEndpoints framework, which provides a structured approach to defining HTTP endpoints with built-in support for validation, authentication, and documentation.

This layer is responsible for handling HTTP-specific concerns: routing, authentication, request validation, and response formatting. Endpoints receive HTTP requests, validate them, delegate to managers for business logic execution, and format the responses. They should not contain business logic or direct database access.

## Relationship to Other Layers

Endpoints sit at the top of the business logic stack, receiving HTTP requests and delegating to managers. They depend on the Managers layer for business logic and the Core layer for contracts (request/response DTOs). Endpoints should never directly access the Repositories layer; all data access must go through Managers.

The dependency flow is: Endpoints → Managers → Repositories, with all layers depending on Core for shared types. This ensures that HTTP concerns are separated from business logic, which is separated from data access.

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.FastEndpoints | Utility methods and extensions to standardize the way FastEndpoints is configured and used in applications |
| Directorate.Health.Library.ApikeyAuthentication | Standard implementation of API key authentication for securing endpoints with API key validation |

## Structure

Each endpoint project typically contains:

**Endpoints/** contains endpoint class definitions organized by domain. Each endpoint is a self-contained class that defines its HTTP method, route, authentication requirements, and request handling logic. Endpoints are organized into subfolders by domain area (e.g., `Token/`, `Users/`, `Apikeys/`).

**Validators/** contains FluentValidation validators for request DTOs. Validators are automatically discovered and applied by FastEndpoints during request processing.

**Examples/** contains example request/response objects for Swagger documentation. These provide sample data that appears in the Swagger UI to help API consumers understand the expected formats.

### FastEndpoints Framework

The service uses FastEndpoints instead of traditional ASP.NET MVC controllers. Each endpoint is a self-contained class that defines its HTTP method, route, authentication requirements, and request handling logic. This approach provides better separation of concerns and more explicit endpoint configuration. For more information about FastEndpoints, see the [official documentation](https://fast-endpoints.com/).

### Endpoint Configuration

Each endpoint class configures its behavior in the `Configure()` method:

```csharp
public override void Configure()
{
    Post("/api/your-endpoint");                         // HTTP method and route
    AuthSchemes(ApikeyConstants.SchemeName);            // Required authentication
    Claims("your:scope");                               // Required claims/scopes
    
    Description(d => d.Accepts<YourRequest>()           // Swagger documentation
                      .Produces<YourResponse>()
                      .ProducesProblem(400)
                      .ProducesProblem(500));
    
    Summary(s => {                                      // API summary
        s.Summary = "Your Endpoint Summary";
        s.Description = "Description of what this endpoint does.";
    });
}
```

### Request Handling

Endpoints implement the `HandleAsync` method to process requests:

```csharp
public override async Task HandleAsync(YourRequest req, CancellationToken ct)
{
    var result = await yourManager.DoSomethingAsync(req.Parameter);
    await SendAsync(result, cancellation: ct);
}
```

Endpoints delegate business logic to managers and focus on HTTP concerns like request parsing and response formatting.

### Error Handling

Endpoints do not catch exceptions directly. Instead, they allow exceptions to propagate to the global exception handlers configured in the Clients layer. This ensures consistent error response formatting across all endpoints using the RFC 7807 Problem Details format.

### Service Registration

Each endpoint project contains a `ServiceRegistry.cs` file that implements `IServiceRegistry`. Endpoints are automatically discovered by FastEndpoints during application startup through assembly scanning, so the registry typically only needs to register any endpoint-specific services.

## Do's and Don'ts

### Do's

- Keep endpoints focused on HTTP concerns only; delegate all business logic to Managers
- Use FluentValidation validators for request validation
- Configure authentication and authorization requirements explicitly in the `Configure()` method
- Provide comprehensive Swagger documentation with descriptions, examples, and error responses
- Use the `[BindFrom]` attribute in request DTOs for parameter binding
- Return appropriate HTTP status codes for different scenarios
- Use cancellation tokens throughout the request handling pipeline

### Don'ts

- Do not include business logic in endpoints; delegate to Managers
- Do not access Repositories directly from endpoints; always go through Managers
- Do not catch exceptions in endpoints; let them propagate to global exception handlers
- Do not hardcode authentication schemes or scopes; use constants from the Core layer
- Do not skip Swagger documentation; it is essential for API consumers
- Do not create endpoints without validators; all requests should be validated
- Do not return raw database models; always use DTOs from the Contracts project
