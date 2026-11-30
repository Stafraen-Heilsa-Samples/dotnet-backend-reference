using System.Diagnostics.CodeAnalysis;

namespace Directorate.Health.Audit.Core.Configuration.Options;

/// <summary>
/// Base configuration information for all database connections
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Simple POCO")]
public class BaseDbConfiguration
{
    /// <summary>
    /// Should the Username and Password be used to log into the server
    /// </summary>
    public bool? UseLogin { get; set; }

    /// <summary>
    /// The connection string.
    /// </summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// The DB username.
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// DB Password.
    /// </summary>
    public string? Password { get; set; }
}
