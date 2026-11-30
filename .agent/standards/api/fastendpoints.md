# FastEndpoints

Use FastEndpoints instead of MVC controllers. Each endpoint is a self-contained class following the REPR pattern.

## Endpoint Configuration
```csharp
public override void Configure()
{
    Post("/api/your-endpoint");
    AuthSchemes(ApikeyConstants.SchemeName);
    Claims("your:scope");
    Description(d => d.Accepts<YourRequest>()
                      .Produces<YourResponse>()
                      .ProducesProblem(400)
                      .ProducesProblem(500));
    Summary(s => {
        s.Summary = "Your Endpoint Summary";
        s.Description = "What this endpoint does.";
    });
}
```

## Request Handling
```csharp
public override async Task HandleAsync(YourRequest req, CancellationToken ct)
{
    var result = await yourManager.DoSomethingAsync(req.Parameter);
    await SendAsync(result, cancellation: ct);
}
```

## Library Configuration
`UseFastEndpointsAndConfigure` from `Directorate.Health.Library.FastEndpoints` provides:
- `JsonStringEnumConverter` for enum serialization
- `camelCase` property naming
- Case-insensitive deserialization
- `WhenWritingNull` ignore condition
- `ProblemDetails` error format
- Automatic HEAD verb support for GET endpoints

## Swagger Configuration
`ConfigureSwagger` from `Directorate.Health.Library.FastEndpoints.Swagger`:
```csharp
builder.Services.ConfigureSwagger(
    s =>
    {
        s.Title = "Directorate of Health | Your Service";
        s.Version = "v1";
        s.AddAuth("ApiKey", new OpenApiSecurityScheme
        {
            Name = HeaderNames.Authorization,
            In = OpenApiSecurityApiKeyLocation.Header,
            Type = OpenApiSecuritySchemeType.ApiKey,
        });
    },
    contractAssemblies: [typeof(YourContractType).Assembly]);
```
Pass the Contracts assembly to `contractAssemblies` so Swagger discovers all enum types from the public contract.

## Assembly Discovery
```csharp
builder.Services.AddFastEndpoints(o =>
{
    o.Assemblies = AssemblyExtensions.LoadedAssemblies.Value.Concat([
        typeof(YourEndpoint).Assembly,
        typeof(IVersionInfo).Assembly
    ]);
});
builder.Services.AddFastEndpointsVersionEndpoint();
```

## Private HTTP Server
Backend services behind a firewall use:
```csharp
builder.Services.ConfigureAsPrivateHttpServer();
```
From `Directorate.Health.Library.HttpExtensions`. Configures the service to accept HTTP traffic only within the cluster.

## Rules
- Endpoints handle HTTP concerns only; delegate logic to Managers
- Use FluentValidation for all request validation
- Use `[BindFrom]` in request DTOs for parameter binding
- Use cancellation tokens throughout
- Do not catch exceptions in endpoints; let them propagate via `ep.DontCatchExceptions()`
- Do not access Repositories directly from Endpoints
- Route prefix `api` configured in Program.cs
- Swagger only enabled in Development or when not disabled by configuration
