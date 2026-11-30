namespace Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

/// <summary>
/// Category of the type of process initiated the request.
/// </summary>
public enum BehalfOfType
{
    /// <summary>
    /// The action was initiated with a manual action made by a human.
    /// </summary>
    Manual,

    /// <summary>
    /// The action was initiated by automation processes, such as events or triggers.
    /// </summary>
    Automation,

    /// <summary>
    /// The action was initiated by a scheduled process that runs periodically.
    /// </summary>
    Schedule,
}
