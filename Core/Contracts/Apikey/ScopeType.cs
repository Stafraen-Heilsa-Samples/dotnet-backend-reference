using System.Text.Json.Serialization;

namespace Directorate.Health.Audit.Core.Contracts.Apikey;

/// <summary>
///  Security Scope type available in the system
/// </summary>
public class ScopeType
{
    /// <summary>
    /// The internal database ID for the apikey
    /// </summary>
    [JsonIgnore]
    public long InternalId { get; set; }

    /// <summary>
    /// Scope name
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Is the scope enabled in the system
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Description of the scopes purpose
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Creation date of the scope
    /// </summary>
    public DateTimeOffset Created { get; set; }

    /// <summary>
    /// User that created the scope
    /// </summary>
    public string? CreatedBy { get; set; }
}
