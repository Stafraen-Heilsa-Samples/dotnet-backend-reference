# Error Handling

RFC 7807 ProblemDetails format for all error responses. Custom `IExceptionHandler` chain registered in Clients layer.

## Exception Handler Chain
Register handlers in order of specificity in Program.cs. Each handler checks if it can handle the exception type and calls `next()` if not.

1. `ValidationFailureExceptionHandler` - FluentValidation failures -> 400
2. `BadRequestExceptionTypeHandler` - `ArgumentExtendedException` -> 400
3. `AuthenticationExceptionHandler` - `AuthenticationException` -> 403
4. `ResourceNotFoundExceptionHandler` - `ResourceNotFoundException` -> 404
5. `GatewayExceptionHandler` - upstream service failures -> 502 (optional, add when service calls external APIs)
6. `GeneralExceptionHandler` - catch-all via `AddExceptionHandling()` -> 500

```csharp
builder.Services.AddExceptionHandler<ValidationFailureExceptionHandler>();
builder.Services.AddExceptionHandler<BadRequestExceptionTypeHandler>();
builder.Services.AddExceptionHandler<AuthenticationExceptionHandler>();
builder.Services.AddExceptionHandler<ResourceNotFoundExceptionHandler>();
builder.Services.AddExceptionHandling();
```

Reference: Stafraen-Heilsa/auth-service and Stafraen-Heilsa/medical-devices-service `Clients/*/ExceptionHandlers/`

## ProblemDetails Response
```csharp
var problemDetails = new ProblemDetails
{
    Status = (int)HttpStatusCode.InternalServerError,
    Instance = httpContext.Request.Path,
    TraceId = httpContext.TraceIdentifier,
    Detail = $"{exception.Message}. {exception.InnerException?.Message ?? string.Empty}",
};
await httpContext.Response.WriteProblemDetailsAsync(problemDetails, cancellationToken);
```

## Custom Exception Types (in Core)
- `ResourceNotFoundException` -> 404
- `ResourceAlreadyExistsException` -> 409
- `ArgumentExtendedException` -> 400
- `AuthenticationException` -> 403

## Frontend Error Propagation
Frontend Razor Pages projects display backend errors as toast notifications via JS interceptors in `hx-errorhandling.js`. The frontend standard `ui/error-handling` in the frontend template repo documents the JS layer.

Backend responsibilities:
- `ProblemDetails.Detail` must be user-friendly and display-safe, never stack traces or internal paths
- Error messages must be short, clear, and localizable
- Use 502 for upstream service failures, 503 for temporary outages, 500 for unexpected errors
- `WriteProblemDetailsAsync` sets content-type to `application/problem+json`

## Rules
- Throw domain-specific exceptions from Managers
- Never catch exceptions in Endpoints
- Always include TraceId for correlation
- Log full error server-side, return safe localizable message to client
- Error messages must be localizable in backend or frontend
- `ProblemDetails.Detail` must never contain stack traces, internal paths, or connection strings
- Use specific 5xx status codes to distinguish upstream failures from internal errors
