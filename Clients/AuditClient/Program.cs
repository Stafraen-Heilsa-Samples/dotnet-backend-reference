using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Digital.Health.Library.DependencyInjection;
using Directorate.Health.Audit.Clients.AuditClient.CodeGen;
using Directorate.Health.Audit.Clients.AuditClient.ExceptionHandlers;
using Directorate.Health.Audit.Core.Contracts.Version;
using Directorate.Health.Audit.DependencyInjection;
using Directorate.Health.Library.ApikeyAuthentication;
using Directorate.Health.Library.AspMiddleware;
using Directorate.Health.Library.AspMiddleware.Middleware;
using Directorate.Health.Library.FastEndpoints.Swagger;
using Directorate.Health.Library.HealthChecks;
using Directorate.Health.Library.Prometheus;
using Directorate.Health.Library.Serilog;
using FastEndpoints;
using FastEndpoints.Swagger;
using Kiota.Builder;
using Microsoft.Net.Http.Headers;
using NSwag;
using Serilog;
using SerilogTracing;

namespace Directorate.Health.Audit.Clients.AuditClient;

/// <summary>
/// Main entry point.
/// </summary>
[ExcludeFromCodeCoverage]
#pragma warning disable S1118
internal class Program
#pragma warning restore S1118
{
    /// <summary>
    /// Main entry point into the application.
    /// </summary>
    /// <param name="args"></param>
    /// <returns>The return code to the console</returns>
    public static async Task<int> Main(string[] args)
    {
        // Start with the logger creation, and create a mutable logger instance
        Log.Logger = new LoggerConfiguration()
                     .WriteTo.Console()
                     .Enrich.WithProperty("Application", "AuditService")
                     .Enrich.WithSpanTimingMilliseconds() // Adds elapsed information to request logging
                     .CreateBootstrapLogger();

        // Enable request logging for ASP.NET
        using var loggingListener = LoggingExtensions.StartSerilogRequestLogging();

        Log.Information("Starting up");
        try
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Configuration
                   .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                   .AddJsonFile("appsettings.override.json", optional: true, reloadOnChange: false) // Override file comes from the Deployment system and contains the values that should be applied in Prod and PreProd
                   .AddEnvironmentVariables();

            // Disable the built in logging that happens in ASP.NET at startup, this produces unstructured logs written directly with writing to console
            builder.Services.Configure<ConsoleLifetimeOptions>(o => { o.SuppressStatusMessages = true; });

            builder.Configuration.AddUserSecrets<Program>();

            // Enable the memory cache service to be able to cache database retrievals
            builder.Services.AddMemoryCache();

            // Add all tracing related services
            builder.Services.AddTracingMiddleware();

            builder.Services.ConfigureHttpJsonOptions();

            // Set up the logging format
            builder.AddLoggingConfiguration();

            // Caching middleware, see: https://learn.microsoft.com/en-us/aspnet/core/performance/caching/output
            builder.Services.AddOutputCache();

            // Register all dependencies
            builder.Services.AddServiceRegistries(builder.Configuration);

            // Connect exception handling and standard error reporting
            builder.Services.AddExceptionHandler<GeneralExceptionHandler>();
            builder.Services.AddProblemDetails();

            // Discover the endpoints
            builder.Services.AddFastEndpoints(o => { o.Assemblies = AssemblyExtensions.LoadedAssemblies.Value; })
                   .ConfigureSwagger(
                                     s =>
                                     {
                                         s.Title = "Directorate of Health | Audit Service ";
                                         s.Version = "v1"; // document name set
                                         s.AddAuth(
                                                   "ApiKey",
                                                   new OpenApiSecurityScheme
                                                   {
                                                       Name = HeaderNames.Authorization, In = OpenApiSecurityApiKeyLocation.Header,
                                                       Type = OpenApiSecuritySchemeType.ApiKey,
                                                   });
                                     },
                                     contractAssemblies: [typeof(VersionResponse).Assembly]); // Gets all enum types in the public contract assembly

            builder.Services
                   .AddAuthorization()
                   .AddApikeyAuthentication(builder.Configuration);

            // Connect metric services and checks
            builder.Services.AddPrometheusMetrics()
                   .AddHealthMonitoring();

            var app = builder.Build();

            app.UseTracingMiddleware();

            app.UseOutputCache(); // Enable caching
            app.UseStaticFiles(); // Enable static HTML files, the files under wwwroot folder
            app.UseExceptionHandler();

            // Set up authentication and authorization for the API,
            // Note. the order of these lines is IMPORTANT, authentication first, authorization second!
            app.UseAuthentication()
               .UseAuthorization();

            app.UseFastEndpoints(c =>
                                 {
                                     // This is necessary to enable correct serialization of Enum values
                                     c.Serializer.Options.Converters.Add(new JsonStringEnumConverter());
                                     c.Serializer.Options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                                     c.Serializer.Options.PropertyNameCaseInsensitive = true;
                                     c.Serializer.Options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

                                     c.Endpoints.ShortNames = true;
                                     c.Endpoints.RoutePrefix = "api";

                                     c.Errors.ProducesMetadataType = typeof(ProblemDetails);
                                     c.Errors.UseProblemDetails(p =>
                                                                {
                                                                    p.AllowDuplicateErrors = true;
                                                                });
                                 })
               .UseSwaggerGen();

            // Add health monitoring endpoints
            app.UseHealthMonitoring();

            // Add metrics
            app.UsePrometheusMetrics();

            app.UseHttpsRedirection();

            await app.RunAsync();
            Log.Information("Shutdown complete");
            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Unhandled exception occurred and the service must be terminated.");
            return 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}
