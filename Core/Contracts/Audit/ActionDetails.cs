using Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

namespace Directorate.Health.Audit.Core.Contracts.Audit;

/// <summary>
/// Describes the action that was taken on the patient data.
/// </summary>
public class ActionDetails
{
    /// <summary>
    /// The type of action taken
    /// </summary>
    public ActionType Type { get; set; }

    /// <summary>
    /// If <code>Type</code> is of type <code>Other</code> then the description field must contain a description of the action.
    /// </summary>
    public string Description { get; set; }
}
