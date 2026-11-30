namespace Directorate.Health.Audit.Core.Contracts.Audit;

/// <summary>
/// Detailed information about where additional detailed information about the operation can be found in the source system.
/// </summary>
/// <remarks>
/// This is used as a reference for the public to request detailed information about a change, update or deletion of information in the requester system.
/// </remarks>
public class FurtherDetails
{
    /// <summary>
    /// Internal Id for a detailed change audit in the source system. This information should be used to be able to refer directly to a detailed change audit if applicable.
    /// </summary>
    /// <remarks>This value only has meaning for the requester system</remarks>
    public string InternalChangeId { get; set; }
}
