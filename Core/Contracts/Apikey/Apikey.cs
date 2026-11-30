using System.Text.Json.Serialization;

namespace Directorate.Health.Audit.Core.Contracts.Apikey;

/// <summary>
/// Domain model for the API key
/// </summary>
public class Apikey
{
    /// <summary>
    /// The internal database ID for the apikey
    /// </summary>
    [JsonIgnore]
    public long InternalId { get; set; }

    /// <summary>
    /// The Api key value itself
    /// </summary>
    public required string Value { get; set; }

    /// <summary>
    /// Is the key enabled, if disabled then users cannot login using it
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Denotes when the key expires, if null then the key has no expiry
    /// </summary>
    public DateTimeOffset? Expires { get; set; }

    /// <summary>
    /// Description of the apikey's purpose and why it was created
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Security scopes assigned to the key
    /// </summary>
    public string[]? Scopes { get; set; }

    /// <summary>
    /// Data settings assigned to the key
    /// </summary>
    public Tuple<string, string?>[]? Settings { get; set; }

    /// <summary>
    /// Creation date of the apikey
    /// </summary>
    public DateTimeOffset Created { get; set; }

    /// <summary>
    /// User that created the apikey
    /// </summary>
    public string? CreatedBy { get; set; }
}
