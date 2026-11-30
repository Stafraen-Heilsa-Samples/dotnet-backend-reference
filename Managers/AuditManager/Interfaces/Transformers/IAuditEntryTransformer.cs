using Directorate.Health.Audit.Core.Contracts.AuditBulk;
using Directorate.Health.Audit.Core.Contracts.AuditSingle;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Models;

namespace Directorate.Health.Audit.Managers.AuditManager.Interfaces.Transformers;

/// <summary>
/// Transforms incoming audit entries to database objects
/// </summary>
public interface IAuditEntryTransformer
{
    /// <summary>
    /// Transforms an audit request into a database audit entry
    /// </summary>
    /// <param name="request"></param>
    /// <param name="apikeyId">The id of the API key that should be assigned to this audit</param>
    /// <returns>Valid database object to write</returns>
    DbAuditEntry Transform(AuditSingleCreateRequest request, long apikeyId);

    /// <summary>
    /// Transforms a database audit entry to a response entry
    /// </summary>
    /// <param name="dbAuditEntry"></param>
    /// <returns>A valid response object</returns>
    AuditSingleCreateResponse Transform(DbAuditEntry dbAuditEntry);

    /// <summary>
    /// Transforms a bulk audit request to a list of database audit entries
    /// </summary>
    /// <param name="request"></param>
    /// <param name="apikeyId"></param>
    /// <returns>List of valid database objects to write</returns>
    DbAuditEntry[] Transform(AuditBulkCreateRequest request, long apikeyId);

    /// <summary>
    /// Transforms a list of database audit entries to a bulk create response
    /// </summary>
    /// <param name="dbAuditEntries"></param>
    /// <returns>A valid response object</returns>
    AuditBulkCreateResponse Transform(DbAuditEntry[] dbAuditEntries);
}
