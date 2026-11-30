using System.Diagnostics.CodeAnalysis;
using Digital.Health.Library.DependencyInjection.Abstractions;
using Directorate.Health.Audit.Core.Providers.Formatters;
using Directorate.Health.Audit.Core.Providers.Interfaces;
using Directorate.Health.Audit.Core.Providers.Interfaces.Formatters;
using Directorate.Health.Audit.Core.Providers.Interfaces.Providers;
using Directorate.Health.Audit.Core.Providers.Providers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Directorate.Health.Audit.Core.Providers;

/// <inheritdoc />
[ExcludeFromCodeCoverage]
public class ServiceRegistry : IServiceRegistry
{
    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IGuidProvider, GuidProvider>();
        services.AddTransient<IStopwatchProvider, StopwatchProvider>();
        services.AddTransient<IDateFormatter, DateFormatter>();
        services.AddTransient<IPasswordProvider, PasswordProvider>();
        services.AddTransient<IApiMaskingProvider, ApiMaskingProvider>();

        // Add a consistent JSON serializer implementation
        services.AddTransient<IJsonSerializer, JsonSerializer>();
    }
}
