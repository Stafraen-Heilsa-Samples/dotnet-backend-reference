# Middleware Pipeline Order

Registration order in Program.cs is critical. Follow this exact sequence.

## Builder Service Registration
```csharp
builder.Services.AddTracingMiddleware();
builder.Services.AddFastEndpoints(o => { /* assembly discovery */ });
builder.Services.AddFastEndpointsVersionEndpoint();
builder.Services.ConfigureSwagger(/* ... */);
builder.Services.AddAuthorization().AddApikeyAuthentication(builder.Configuration);
builder.Services.ConfigureAsPrivateHttpServer();
builder.Services.AddPrometheusMetrics().AddHealthMonitoring();
```

## App Pipeline
```csharp
app.UseDefaultCachedEndpoints().UsePublicStaticFiles();
app.UseTracingMiddleware();      // Correlation/session/action ID headers
app.UseForwardedHeaders();
app.UseOutputCache();
app.UseExceptionHandler();
app.UseLogging();
app.UseAuthentication().UseAuthorization();
app.UseFastEndpointsAndConfigure(c => {
    c.Validation.EnableDataAnnotationsSupport = true;
    c.Endpoints.RoutePrefix = "api";
    c.Endpoints.Configurator = ep => ep.DontCatchExceptions();
});

// Development only (or controlled by SecurityConfiguration.DisableSwagger):
app.UseSwaggerGen();

app.UseHealthMonitoring();       // /system/alive, /system/ready
app.UsePrometheusMetrics();      // /system/metrics

// Development only:
app.UseHttpsRedirection();
```

## Library Methods
- `AddTracingMiddleware()` / `UseTracingMiddleware()` from `Directorate.Health.Library.AspMiddleware` - CorrelationId, SessionId, ActionId, XRoadClient middleware plus header propagation
- `UseLogging()` from `Directorate.Health.Library.Serilog` - request logging
- `UseFastEndpointsAndConfigure()` from `Directorate.Health.Library.FastEndpoints` - JSON serialization, ProblemDetails, HEAD support
- `ConfigureAsPrivateHttpServer()` from `Directorate.Health.Library.HttpExtensions` - configures service for internal-only HTTP traffic
- `UseHealthMonitoring()` from `Directorate.Health.Library.HealthChecks`
- `UsePrometheusMetrics()` from `Directorate.Health.Library.Prometheus`

## Rules
- HTTPS redirection only in Development (K8s handles TLS)
- Swagger only in Development or controlled by configuration flag
- Exception handler before logging
- Authentication before authorization
- Health and metrics endpoints always last
- `DontCatchExceptions()` required so custom IExceptionHandler chain handles all errors
