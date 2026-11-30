namespace Directorate.Health.Audit.Core.Configuration.Security;

/// <summary>
/// Constants describing the available authorizaton claims/scopes in the API
/// </summary>
public static class AuthorizationScope
{
    /// <summary>
    /// Permits the creation of audit entries in the system
    /// </summary>
    public const string AuditWrite = "write:audit";
}
