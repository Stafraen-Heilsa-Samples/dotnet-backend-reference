namespace Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

/// <summary>
/// Describes the result of the data request operation
/// </summary>
public enum OperationResult
{
    /// <summary>
    /// Access to the data was granted
    /// </summary>
    Granted,

    /// <summary>
    /// Access to the data was denied
    /// </summary>
    Denied,

    /// <summary>
    /// Access to the data is pending and has not yet been served
    /// </summary>
    /// <remarks>I.e. when access to data is dependent on a secondary approval</remarks>
    Pending,
}
