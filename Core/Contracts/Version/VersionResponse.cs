namespace Directorate.Health.Audit.Core.Contracts.Version;

/// <summary>
/// Information about the version of the service that is running and tracability information into the source and quality systems.
/// </summary>
public class VersionResponse
{
    /// <summary>
    /// The unique SHA identifier for the commit that this version was built from. Identifies the location in the source tree and exactly what version of the code is included in the release.
    /// </summary>
    public string? CommitSha { get; set; }

    /// <summary>
    /// The unique id of the CI pipeline or workflow that built this version of the source code. Contains information about the security and quality gates that were run prior to preparing the deliverable.
    /// </summary>
    public string? WorkflowRunId { get; set; }

    /// <summary>
    /// The version number for the release
    /// </summary>
    public string? Version { get; set; }
}
