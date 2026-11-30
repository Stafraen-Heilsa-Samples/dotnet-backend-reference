using System.Data;
using System.Data.Common;
using Dapper;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces.Transformers;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Models;
using Directorate.Health.Library.Dapper.Interfaces.BulkOperations;
using Directorate.Health.Library.Prometheus.Enums;
using Directorate.Health.Library.Prometheus.Interfaces.MetricsProviders;
using Directorate.Health.Tests.UnitTestFramework;
using Directorate.Health.Tests.UnitTestFramework.Moq.Dapper;
using FluentAssertions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Moq;
using Polly.Retry;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Repositories.AuditDatabaseAccess;

public class AuditEntryDataAccessTests
{
    [Fact]
    public async Task HealthCheckAsync_SendsHealthy_WhenDatabaseAccessIsSuccessful()
    {
        // Setup
        var mockDbConnection = new Mock<IDbConnection>();
        mockDbConnection.SetupDapperAsync(c => c.ExecuteAsync(It.IsAny<string>(), It.IsAny<object?>(), It.IsAny<IDbTransaction?>(), It.IsAny<int?>(), It.IsAny<CommandType?>())).ReturnsAsync(1);

        var mockDatabaseMetricsProvider = new Mock<IDatabaseMetricsProvider>();
        mockDatabaseMetricsProvider.Setup(x => x.DatabaseRequestDuration(It.IsAny<string>(), It.IsAny<SqlOperationType>(), It.IsAny<string>(), It.IsAny<string?>())).Returns(new TestDisposable());

        // Test
        var underTest = new AuditEntryDataAccess(new Mock<ILogger<AuditEntryDataAccess>>().Object,
                                                 mockDbConnection.Object,
                                                 mockDatabaseMetricsProvider.Object,
                                                 new Mock<IBulkAuditTransfomer>().Object,
                                                 new Mock<IBulkOperationProvider>().Object);

        var observed = await underTest.HealthCheckAsync();
        observed.Status.Should().Be(HealthStatus.Healthy);

        // Verify
        mockDatabaseMetricsProvider.Verify(x => x.DatabaseRequestDuration(It.IsAny<string>(), It.IsAny<SqlOperationType>(), It.IsAny<string>(), It.IsAny<string?>()), Times.Once);
        mockDatabaseMetricsProvider.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task HealthCheckAsync_SendsUnhealthy_WhenExceptionOccurs()
    {
        // Setup
        var mockDbConnection = new Mock<IDbConnection>();
        mockDbConnection.SetupDapperAsync(c => c.ExecuteAsync(It.IsAny<string>(), It.IsAny<object?>(), It.IsAny<IDbTransaction?>(), It.IsAny<int?>(), It.IsAny<CommandType?>())).ReturnsAsync(1);

        var mockDatabaseMetricsProvider = new Mock<IDatabaseMetricsProvider>();
        mockDatabaseMetricsProvider.Setup(x => x.DatabaseRequestDuration(It.IsAny<string>(), It.IsAny<SqlOperationType>(), It.IsAny<string>(), It.IsAny<string?>())).Throws<InvalidOperationException>();

        // Test
        var underTest = new AuditEntryDataAccess(new Mock<ILogger<AuditEntryDataAccess>>().Object,
                                                 mockDbConnection.Object,
                                                 mockDatabaseMetricsProvider.Object,
                                                 new Mock<IBulkAuditTransfomer>().Object,
                                                 new Mock<IBulkOperationProvider>().Object);

        var observed = await underTest.HealthCheckAsync();
        observed.Status.Should().Be(HealthStatus.Unhealthy);
    }

    [Fact]
    public async Task CreateSingleAuditAsync_WritesEntryToDatabaseAndImmediatelyReadsItBack()
    {
        // Setup
        var expectedInputValueToWrite = new DbAuditEntry();
        var expectedDbReturnValue = new DbAuditEntry(){Id = 999};

        var mockDbConnection = new Mock<IDbConnection>();
        mockDbConnection.SetupDapperAsync<DbAuditEntry>(c => c.QuerySingleAsync<DbAuditEntry>(It.IsAny<string>(), It.IsAny<object?>(), It.IsAny<IDbTransaction?>(), It.IsAny<int?>(), It.IsAny<CommandType?>())).ReturnsAsync(expectedDbReturnValue);

        var mockDatabaseMetricsProvider = new Mock<IDatabaseMetricsProvider>();
        mockDatabaseMetricsProvider.Setup(x => x.DatabaseRequestDuration(It.IsAny<string>(), It.IsAny<SqlOperationType>(), It.IsAny<string>(), It.IsAny<string?>())).Returns(new TestDisposable());

        // Test
        var underTest = new AuditEntryDataAccess(new Mock<ILogger<AuditEntryDataAccess>>().Object,
                                                 mockDbConnection.Object,
                                                 mockDatabaseMetricsProvider.Object,
                                                 new Mock<IBulkAuditTransfomer>().Object,
                                                 new Mock<IBulkOperationProvider>().Object);

        var observed = await underTest.CreateSingleAuditAsync(expectedInputValueToWrite);
        observed.Id.Should().Be(expectedDbReturnValue.Id); // Note: we cannot do SameAs check here because the Dapper mocking creates a new instance of the object!

        // Verify
        mockDatabaseMetricsProvider.Verify(x => x.DatabaseRequestDuration(It.IsAny<string>(), It.IsAny<SqlOperationType>(), It.IsAny<string>(), It.IsAny<string?>()), Times.Once);
        mockDatabaseMetricsProvider.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateBulkAuditAsync_CallsTheCorrectFunctions_WhenWritingBulkEntriesToDatabase()
    {
        // Setup
        var expectedMaxIdFromDatabase = 1;
        var expectedDbAuditEntriesToWrite = new List<DbAuditEntry>()
                                            {
                                                new DbAuditEntry()
                                                {
                                                    Version = 1,
                                                    ApikeyId = 1,
                                                    AuditData = "{\"val\":1}",
                                                    UniqueId = "AA",
                                                },
                                                new DbAuditEntry()
                                                {
                                                    Version = 1,
                                                    ApikeyId = 1,
                                                    AuditData = "{\"val\":2}",
                                                    UniqueId = "BB",
                                                }
                                            };

        var mockTransaction = new Mock<DbTransaction>();

        var mockDbConnection = new Mock<IDbConnection>();
        mockDbConnection.SetupGet(x => x.State).Returns(ConnectionState.Open); // Simulate an already open connection
        mockDbConnection.Setup(x => x.BeginTransaction()).Returns(mockTransaction.Object);

        // First call to check the max ID
        mockDbConnection.SetupDapperAsync(c => c.QuerySingleAsync<long>(It.IsAny<string>(), It.IsAny<object?>(), It.IsAny<IDbTransaction?>(), It.IsAny<int?>(), It.IsAny<CommandType?>()),
                                                mockTransaction)
                        .ReturnsAsync(expectedMaxIdFromDatabase);

        // Second call to get the newly created entries, they are the same as were written
        mockDbConnection.SetupDapperAsync<IEnumerable<DbAuditEntry>>(c => c.QueryAsync<DbAuditEntry>(It.IsAny<string>(), It.IsAny<object?>(), It.IsAny<IDbTransaction?>(), It.IsAny<int?>(), It.IsAny<CommandType?>()),
                                                          mockTransaction)
                        .ReturnsAsync(expectedDbAuditEntriesToWrite);

        var mockDatabaseMetricsProvider = new Mock<IDatabaseMetricsProvider>();
        mockDatabaseMetricsProvider.Setup(x => x.DatabaseRequestDuration(It.IsAny<string>(), It.IsAny<SqlOperationType>(), It.IsAny<string>(), It.IsAny<string?>())).Returns(new TestDisposable());

        var mockDataReader = new Mock<IDataReader>();

        var mockBulkAuditTransformer = new Mock<IBulkAuditTransfomer>();
        mockBulkAuditTransformer.Setup(x => x.Transform(It.IsAny<DbAuditEntry[]>(), It.IsAny<string[]>())).Returns(mockDataReader.Object);

        var mockBulkOperationProvider = new Mock<IBulkOperationProvider>();

        // Test
        var underTest = new AuditEntryDataAccess(new Mock<ILogger<AuditEntryDataAccess>>().Object,
                                                 mockDbConnection.Object,
                                                 mockDatabaseMetricsProvider.Object,
                                                 mockBulkAuditTransformer.Object,
                                                 mockBulkOperationProvider.Object);

        var observed = await underTest.CreateBulkAuditAsync(expectedDbAuditEntriesToWrite.ToArray());

        // Verify
        observed.Should().NotBeEmpty();
        observed.Should().HaveCount(expectedDbAuditEntriesToWrite.Count);

        mockBulkAuditTransformer.Verify(x=>x.Transform(It.IsAny<DbAuditEntry[]>(), It.IsAny<string[]>()), Times.Once);
        mockBulkOperationProvider.Verify(x=>x.WriteToServerResilientAsync<DbAuditEntry>(It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(), It.IsAny<IDataReader>(), It.IsAny<string[]>(), It.IsAny<int>(), It.IsAny<string?>(), It.IsAny<AsyncRetryPolicy?>()), Times.Once);
        mockBulkOperationProvider.VerifyNoOtherCalls();

        mockTransaction.Verify(x=>x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);  // Data must be committed!
    }

}
