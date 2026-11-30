using System.Diagnostics.CodeAnalysis;
using Digital.Health.Library.DependencyInjection.Abstractions;
using Directorate.Health.Audit.Core.Configuration.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Directorate.Health.Audit.Core.Configuration;

/// <inheritdoc />
[ExcludeFromCodeCoverage]
public class ServiceRegistry : IServiceRegistry
{
    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AuditDatabaseConfiguration>(configuration.GetSection(AuditDatabaseConfiguration.SectionName));
    }
}
