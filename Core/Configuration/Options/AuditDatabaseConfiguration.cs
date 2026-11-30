namespace Directorate.Health.Audit.Core.Configuration.Options;

/// <inheritdoc />
/// <summary>
/// Configuration for the Audit database login.
/// </summary>
#pragma warning disable S2094
public class AuditDatabaseConfiguration : BaseDbConfiguration
#pragma warning restore S2094
{
    /// <summary>
    /// Name of the configuration section
    /// </summary>
    public const string SectionName = "AuditDatabase";
}
