namespace Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

/// <summary>
/// The type of action taken upon the patient data.
/// </summary>
public enum ActionType
{
    /// <summary>
    /// The information was used to look up values for other system processes (manual or automatic).
    /// </summary>
    Lookup,

    /// <summary>
    /// The information was requested to be viewed by the requester.
    /// </summary>
    View,

    /// <summary>
    /// The information was being modified, updated or in other ways changed.
    /// </summary>
    Change,

    /// <summary>
    /// The information was deleted or removed from the system.
    /// </summary>
    Deletion,

    /// <summary>
    /// The information was intended to be shared externally, i.e. printing, sent to other departments or systems automatically.
    /// </summary>
    Sharing,

    /// <summary>
    /// The information was being registered into the system.
    /// </summary>
    Registration,

    /// <summary>
    /// The information was being printed to a hard-copy.
    /// </summary>
    Printing,

    /// <summary>
    /// Unclassified action, use the description field to describe the action in more detail.
    /// </summary>
    Other,
}
