using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces;
using Directorate.Health.Library.Prometheus.Interfaces.MetricsProviders;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Directorate.Health.Audit.Repositories.AuditDatabaseAccess.HealthChecks;

/// <inheritdoc />
public class AuditDatabaseHealthCheck : IHealthCheck
{
    private const string CacheName = "AuditDatabaseHealthCheck";
    private const string CacheItemKey = $"healthcheck_AuditDatabaseHealthCheck";
    private readonly IAuditEntryDataAccess auditEntryDataAccess;
    private readonly IMemoryCache memoryCache;
    private readonly ICacheMetricsProvider cacheMetricsProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditDatabaseHealthCheck"/> class.
    /// </summary>
    /// <param name="auditEntryDataAccess"></param>
    /// <param name="memoryCache"></param>
    /// <param name="cacheMetricsProvider"></param>
    public AuditDatabaseHealthCheck(
        IAuditEntryDataAccess auditEntryDataAccess,
        IMemoryCache memoryCache,
        ICacheMetricsProvider cacheMetricsProvider)
    {
        this.auditEntryDataAccess = auditEntryDataAccess;
        this.memoryCache = memoryCache;
        this.cacheMetricsProvider = cacheMetricsProvider;
    }

    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        // If the key is not found in the cache then look it up
        if (!memoryCache.TryGetValue(CacheItemKey, out HealthCheckResult? existingHealthCheck) || existingHealthCheck == null)
        {
            cacheMetricsProvider.MemoryCacheMiss(CacheName);

            existingHealthCheck = await auditEntryDataAccess.HealthCheckAsync();

            memoryCache.Set(CacheItemKey, existingHealthCheck, TimeSpan.FromMinutes(5));
        }
        else
        {
            cacheMetricsProvider.MemoryCacheHits(CacheName);
        }

        return existingHealthCheck.Value;
    }
}
