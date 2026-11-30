using System.Text.Json.Serialization;

namespace Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

/// <summary>
/// The language of the description text
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LanguageType
{
    /// <summary>
    /// Icelandic
    /// </summary>
    IS,

    /// <summary>
    /// English
    /// </summary>
    EN,

    /// <summary>
    /// Polish
    /// </summary>
    PL,
}
