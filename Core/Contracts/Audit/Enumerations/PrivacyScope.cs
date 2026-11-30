namespace Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

/// <summary>
/// The type of personal information included in the data.
/// </summary>
public enum PrivacyScope
{
    /// <summary>
    /// No personal information was included.
    /// </summary>
    None,

    /// <summary>
    /// Only general personal information was included.
    /// </summary>
    General,

    /// <summary>
    /// Sensitive personal information was included.
    /// Refer to the list of fields to understand what sensitive data was included.
    /// </summary>
    Sensitive,
}
