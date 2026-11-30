using System.Data;
using System.Diagnostics.CodeAnalysis;
using Digital.Health.Library.DependencyInjection.Abstractions;
using Directorate.Health.Audit.Core.Configuration.Options;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.HealthChecks;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces.Transformers;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Transformers;
using Directorate.Health.Library.Dapper;
using Directorate.Health.Library.Dapper.BulkOperations;
using Directorate.Health.Library.Dapper.Interfaces.BulkOperations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Directorate.Health.Audit.Repositories.AuditDatabaseAccess;

/// <inheritdoc />
[ExcludeFromCodeCoverage]
public class ServiceRegistry : IServiceRegistry
{
    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        this.GetType().Assembly.MapContractClassesForDapper();

        services.AddHealthChecks().AddCheck<AuditDatabaseHealthCheck>(nameof(AuditDatabaseHealthCheck), tags: [Library.HealthChecks.Constants.ReadyTag]);

        services.AddTransient<IAuditEntryDataAccess, AuditEntryDataAccess>();
        services.AddTransient<IBulkAuditTransfomer, BulkAuditTransfomer>();
        services.TryAddTransient<IBulkOperationProvider, BulkOperationProvider>();

        services.AddKeyedTransient<IDbConnection>(Constants.AuditDatabaseConnectionName, (provider, o) =>
                                                                                         {
                                                                                             var config = provider.GetService<IOptions<AuditDatabaseConfiguration>>()?.Value;
                                                                                             if (config == null)
                                                                                             {
                                                                                                 throw new InvalidOperationException("Could not locate the database configuration for Audit database");
                                                                                             }

                                                                                             var builder = new SqlConnectionStringBuilder(config.ConnectionString);
                                                                                             if (config.UseLogin.GetValueOrDefault(false))
                                                                                             {
                                                                                                 builder.Password = config.Password;
                                                                                                 builder.UserID = config.Username;
                                                                                             }

                                                                                             return new SqlConnection(builder.ConnectionString);
                                                                                         });
    }
}
