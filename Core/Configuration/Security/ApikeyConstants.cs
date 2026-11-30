namespace Directorate.Health.Audit.Core.Configuration.Security;

/// <summary>
/// Constants used by the API key authentication scheme
/// </summary>
public static class ApikeyConstants
{
    /// <summary>
    /// Name of the authentication scheme
    /// </summary>
    public const string SchemeName = "ApiKey";

    /// <summary>
    /// The prefix used in the header value to signal the type of the authorization data
    /// Follows the pattern
    ///     Authorization: type credentials
    /// Example:
    ///     Authorization: ApiKey XXXX
    /// </summary>
    public const string AuthorizationType = "ApiKey";
}
