namespace Directorate.Health.Audit.Core.Contracts.AuditSingle;

/// <summary>
/// Success response indicating that an audit record has been successfully accepted by the system.
/// </summary>
public class AuditSingleCreateResponse
{
    /// <summary>
    /// The globally unique id of the new audit record that was created.
    /// </summary>
    public string AuditId { get; set; }

    /// <summary>
    /// The timestamp that the data was created in the audit system.
    /// </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/ISO_8601" target="_blank">Format: ISO 8601 (YYYY-MM-DDThh:mm:ssZ)</a>
    /// </remarks>
    /// <example>2024-06-02T15:23:00.100Z</example>
    public string CreateTimestamp { get; set; }
}
