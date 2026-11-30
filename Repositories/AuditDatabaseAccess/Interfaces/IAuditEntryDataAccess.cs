using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Models;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces;

/// <summary>
/// Accesses audit entries in the database
/// </summary>
public interface IAuditEntryDataAccess
{
    /// <summary>
    /// Performs a health check for the given database
    /// </summary>
    /// <returns>The health check result</returns>
    Task<HealthCheckResult> HealthCheckAsync();

    /// <summary>
    /// Writes the audit entry to database
    /// </summary>
    /// <param name="dbAuditEntry"></param>
    /// <returns>The database object that was written</returns>
    Task<DbAuditEntry> CreateSingleAuditAsync(DbAuditEntry dbAuditEntry);

    /// <summary>
    /// Writes a list of audit entries into the database at the same time and returns the persisted data back
    /// </summary>
    /// <param name="dbAuditEntries"></param>
    /// <returns>The database objects that were written</returns>
    Task<DbAuditEntry[]> CreateBulkAuditAsync(DbAuditEntry[] dbAuditEntries);
}
