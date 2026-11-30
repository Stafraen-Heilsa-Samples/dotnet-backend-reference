using System.Data;
using Dapper;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces.Transformers;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Models;
using Directorate.Health.Library.Dapper;
using Directorate.Health.Library.Dapper.Interfaces.BulkOperations;
using Directorate.Health.Library.Dapper.Resilience;
using Directorate.Health.Library.Prometheus.Enums;
using Directorate.Health.Library.Prometheus.Interfaces.MetricsProviders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.Audit.Repositories.AuditDatabaseAccess;

/// <inheritdoc />
public class AuditEntryDataAccess : IAuditEntryDataAccess
{
    private readonly ILogger<AuditEntryDataAccess> logger;
    private readonly IDbConnection dbConnection;
    private readonly IDatabaseMetricsProvider databaseMetricsProvider;
    private readonly IBulkAuditTransfomer bulkAuditTransfomer;
    private readonly IBulkOperationProvider bulkOperationProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditEntryDataAccess"/> class.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="dbConnection"></param>
    /// <param name="databaseMetricsProvider"></param>
    /// <param name="bulkAuditTransfomer"></param>
    /// <param name="bulkOperationProvider"></param>
    public AuditEntryDataAccess(
        ILogger<AuditEntryDataAccess> logger,
        [FromKeyedServices(Constants.AuditDatabaseConnectionName)]IDbConnection dbConnection,
        IDatabaseMetricsProvider databaseMetricsProvider,
        IBulkAuditTransfomer bulkAuditTransfomer,
        IBulkOperationProvider bulkOperationProvider)
    {
        this.logger = logger;
        this.dbConnection = dbConnection;
        this.databaseMetricsProvider = databaseMetricsProvider;
        this.bulkAuditTransfomer = bulkAuditTransfomer;
        this.bulkOperationProvider = bulkOperationProvider;
    }

    /// <inheritdoc />
    public async Task<HealthCheckResult> HealthCheckAsync()
    {
        try
        {
            using (databaseMetricsProvider.DatabaseRequestDuration(Constants.AuditDatabaseConnectionName, SqlOperationType.SELECT, "SELECT 1"))
            {
                await dbConnection.ExecuteResilientAsync("SELECT 1;");
            }

            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unable to complete health check for {DatabaseName} due to an error", Constants.AuditDatabaseConnectionName);
            return HealthCheckResult.Unhealthy($"Unable to connect to the {Constants.AuditDatabaseConnectionName}", exception: ex);
        }
    }

    /// <inheritdoc />
    public async Task<DbAuditEntry> CreateSingleAuditAsync(DbAuditEntry dbAuditEntry)
    {
        using (databaseMetricsProvider.DatabaseRequestDuration(Constants.AuditDatabaseConnectionName, SqlOperationType.INSERT, "INSERT INTO AuditEntry"))
        {
            // Insert the audit entry and get back the inserted entry with all auto generated fields (via the OUTPUT INSERTED.* command)
            var insertedAuditEntry = await dbConnection.QuerySingleResilientAsync<DbAuditEntry>(
                                                                               @"INSERT 
                                                                                    INTO AuditEntry 
                                                                                        (UniqueId, Version, Apikey_ID, AuditData) 
                                                                                    OUTPUT 
                                                                                        INSERTED.* 
                                                                                    VALUES 
                                                                                        (@UniqueId, @Version, @Apikey_ID, @AuditData)",
                                                                               new
                                                                               {
                                                                                   UniqueId = dbAuditEntry.UniqueId,
                                                                                   Version = dbAuditEntry.Version,
                                                                                   Apikey_ID = dbAuditEntry.ApikeyId,
                                                                                   AuditData = dbAuditEntry.AuditData,
                                                                               });
            return insertedAuditEntry;
        }
    }

    /// <inheritdoc />
    public async Task<DbAuditEntry[]> CreateBulkAuditAsync(DbAuditEntry[] dbAuditEntries)
    {
        using (databaseMetricsProvider.DatabaseRequestDuration(Constants.AuditDatabaseConnectionName, SqlOperationType.INSERT_BULK, "INSERT INTO AuditEntry"))
        {
            using (await dbConnection.SafeOpenAsync())
            {
                // Execute all of this within the same transaction to ensure isolation to be able to select the correct rows back and so that we don't
                // leave any batches in the table if some parts of the bulk operation fail.
                using (var transaction = await dbConnection.TryBeginTransactionAsync())
                {
                    try
                    {
                        // Begin by reading the rowid from the table to know where to select from
                        var rowId = await dbConnection.QuerySingleResilientAsync<long>("SELECT MAX(ID) FROM AuditEntry", transaction: transaction);

                        // Bulk insert all rows
                        using (var dataReader = bulkAuditTransfomer.Transform(dbAuditEntries, ["UniqueId", "Version", "ApikeyId", "AuditData"]))
                        {
                            await bulkOperationProvider.WriteToServerResilientAsync<DbAuditEntry>(
                                                                                                  dbConnection,
                                                                                                  transaction,
                                                                                                  dataReader,
                                                                                                  ["UniqueId", "Version", "ApikeyId", "AuditData"]);
                        }

                        // Select all rows from the previous rowid and return as objects
                        var rows = (await dbConnection.QueryResilientAsync<DbAuditEntry>("SELECT * FROM AuditEntry WHERE [ID] > @RowId", new { RowId = rowId }, transaction: transaction)).ToArray();

                        // Ensure that the transaction is committed otherwise the data wont be persisted
                        await transaction.TryCommitAsync();

                        return rows;
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Bulk operation failed. No data was saved, transaction was rolled back. Method {MethodName}, Message {ErrorMessage}", nameof(CreateBulkAuditAsync), ex.Message);
                        await transaction.TryRollbackAsync();
                        throw new InvalidOperationException($"Bulk operation failed, no data was saved. {ex.Message}", ex);
                    }
                }
            }
        }
    }
}
