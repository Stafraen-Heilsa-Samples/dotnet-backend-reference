using FastEndpoints.ClientGen.Kiota;
using Kiota.Builder;

namespace Directorate.Health.Audit.Clients.AuditClient.CodeGen;

/// <summary>
/// Creates the necessary endpoints to implement codegen SDK libraries.
/// </summary>
public static class CodeGenEndpointExtensions
{
    /// <summary>
    /// Registers a new endpoint for the specified programming language SDK download.
    /// </summary>
    /// <param name="builder">the builder.</param>
    /// <param name="language">The programming language to generate code for.</param>
    /// <returns>The endpoint builder for chaining.</returns>
    public static IEndpointRouteBuilder AddCodeGenSdk(
        this IEndpointRouteBuilder builder,
        GenerationLanguage language)
    {
        builder.MapApiClientEndpoint(
            $"sdk/{language}".ToLowerInvariant(),
            c =>
            {
                c.SwaggerDocumentName = "v1"; // must match document name set above
                c.Language = language;
                c.ClientNamespaceName = "Directorate.Health";
                c.ClientClassName = "Audit";
            },
            o => // endpoint customization settings
            {
                o.CacheOutput(p => p.Expire(TimeSpan.FromDays(365))); // cache the zip
                o.ExcludeFromDescription(); // hides this endpoint from swagger docs
                o.WithName($"{language} SDK");
                o.WithDisplayName($"{language} SDK");
                o.WithDescription($"Download the {language} SDK library for this API");
                o.WithTags("Client SDKs");
            });
        return builder;
    }
}
