using Directorate.Health.Audit.Core.Contracts.AuditSingle;

namespace Directorate.Health.Audit.Core.Contracts.AuditBulk;

/// <summary>
/// Request to create multiple audit entries in one action
/// </summary>
public class AuditBulkCreateRequest
{
    /// <summary>
    /// List of one or more audit requests
    /// </summary>
    public AuditSingleCreateRequest[] Entries { get; set; }
}
