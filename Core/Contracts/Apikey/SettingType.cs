using System.Text.Json.Serialization;

namespace Directorate.Health.Audit.Core.Contracts.Apikey;

/// <summary>
/// Data setting type in the system
/// </summary>
public class SettingType
{
    /// <summary>
    /// The internal database ID for the apikey
    /// </summary>
    [JsonIgnore]
    public long InternalId { get; set; }

    /// <summary>
    /// Setting name
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Setting default value if not assigned any value
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// Is the setting enabled in the system
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Description of the setting purpose
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Creation date of the setting
    /// </summary>
    public DateTimeOffset Created { get; set; }

    /// <summary>
    /// User that created the setting
    /// </summary>
    public string? CreatedBy { get; set; }
}
