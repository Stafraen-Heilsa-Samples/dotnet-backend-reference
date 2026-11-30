using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.HealthChecks;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces;
using Directorate.Health.Library.Prometheus.Interfaces.MetricsProviders;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Repositories.AuditDatabaseAccess.HealthChecks;

public class AuditDatabaseHealthCheckTests
{
    [Fact]
    public async Task CheckHealthAsync_RepeatedTestsWithinTestWindow_ReturnValuesFromCache()
    {
        // Expectations
        var expectedHealthCheckResult = new HealthCheckResult(HealthStatus.Healthy);

        // Setup
        var realMemoryCache = new MemoryCache(Options.Create(new MemoryCacheOptions()));
        var mockCacheMetricsProvider = new Mock<ICacheMetricsProvider>();
        var mockAuditEntryDataAccess = new Mock<IAuditEntryDataAccess>();
        mockAuditEntryDataAccess.Setup(x => x.HealthCheckAsync()).ReturnsAsync(expectedHealthCheckResult);

        // Test
        var underTest = new AuditDatabaseHealthCheck(mockAuditEntryDataAccess.Object,
                                                     realMemoryCache,
                                                     mockCacheMetricsProvider.Object);
        var observed1 = await underTest.CheckHealthAsync(null, CancellationToken.None);
        var observed2 = await underTest.CheckHealthAsync(null, CancellationToken.None);

        // Verify
        observed2.Should().Be(observed1);
        mockAuditEntryDataAccess.Verify(x => x.HealthCheckAsync(), Times.Once);
        mockAuditEntryDataAccess.VerifyNoOtherCalls();

        mockCacheMetricsProvider.Verify(x=>x.MemoryCacheMiss(It.IsAny<string>(), It.IsAny<uint>()),
                                        Times.Once);
        mockCacheMetricsProvider.Verify(x=>x.MemoryCacheHits(It.IsAny<string>(), It.IsAny<uint>()),
                                        Times.Once);
        mockCacheMetricsProvider.VerifyNoOtherCalls();
    }
}
