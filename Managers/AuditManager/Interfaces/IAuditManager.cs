using Directorate.Health.Audit.Core.Contracts.AuditBulk;
using Directorate.Health.Audit.Core.Contracts.AuditSingle;

namespace Directorate.Health.Audit.Managers.AuditManager.Interfaces;

/// <summary>
/// Manages the creation of audit message in the system
/// </summary>
public interface IAuditManager
{
    /// <summary>
    /// Stores a single audit message
    /// </summary>
    /// <param name="request"></param>
    /// <returns>A success response</returns>
    Task<AuditSingleCreateResponse> AuditSingleAsync(AuditSingleCreateRequest request);

    /// <summary>
    /// Stores one or more audit messages in the system
    /// </summary>
    /// <param name="request"></param>
    /// <returns>A list of the unique identifiers that each message was assigned in the same order as they were retrieved</returns>
    Task<AuditBulkCreateResponse> AuditBulkAsync(AuditBulkCreateRequest request);
}
