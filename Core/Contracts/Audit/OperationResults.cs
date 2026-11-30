using Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

namespace Directorate.Health.Audit.Core.Contracts.Audit;

/// <summary>
/// The final status of the operation, indicating if the operation was successful or not.
/// If not successful then this includes a description of the reason why the operation did not succeed.
/// </summary>
public class OperationResults
{
    /// <summary>
    /// The final result of the request for information
    /// </summary>
    /// <remarks>Mostly this should be <code>Granted</code> however in some cases it may be of interest to audit operations that may not have been granted.</remarks>
    public OperationResult Result { get; set; }

    /// <summary>
    /// Optional, the reason why an operation was NOT granted.
    /// </summary>
    /// <remarks>Only applicable when the Result is not <code>Granted</code></remarks>
    public string Reason { get; set; }
}
