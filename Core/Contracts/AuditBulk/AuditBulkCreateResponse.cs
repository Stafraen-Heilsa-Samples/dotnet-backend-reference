using Directorate.Health.Audit.Core.Contracts.AuditSingle;

namespace Directorate.Health.Audit.Core.Contracts.AuditBulk;

/// <summary>
/// Response from a successful bulk create request
/// </summary>
public class AuditBulkCreateResponse
{
    /// <summary>
    /// Information about the entries that were created
    /// </summary>
    public AuditSingleCreateResponse[] Entries { get; set; }

    /// <summary>
    /// Total number of entries in the response
    /// </summary>
    public int Count { get; set; }
}
