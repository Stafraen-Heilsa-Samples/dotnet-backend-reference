using Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

namespace Directorate.Health.Audit.Core.Contracts.Audit;

/// <summary>
/// Describes if there exists a treatment connection between the requester and the patient
/// </summary>
public class Treatment
{
    /// <summary>
    /// Is there a treatment link between the patient and the requester.
    /// </summary>
    public TreatmentLinkType LinkType { get; set; }

    /// <summary>
    /// Description of the treatment connection.
    /// </summary>
    public string Description { get; set; }
}
