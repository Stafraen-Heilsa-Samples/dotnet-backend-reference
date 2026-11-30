using System.Diagnostics.CodeAnalysis;
using Digital.Health.Library.DependencyInjection.Abstractions;
using Directorate.Health.Audit.Managers.AuditManager.Interfaces;
using Directorate.Health.Audit.Managers.AuditManager.Interfaces.Transformers;
using Directorate.Health.Audit.Managers.AuditManager.Transformers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Directorate.Health.Audit.Managers.AuditManager;

/// <inheritdoc />
[ExcludeFromCodeCoverage]
public class ServiceRegistry : IServiceRegistry
{
    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IAuditManager, AuditManager>();
        services.AddTransient<IAuditEntryTransformer, AuditEntryTransformer>();
    }
}
