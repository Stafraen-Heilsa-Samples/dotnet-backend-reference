namespace Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

/// <summary>
/// Describes the type of the treatment connection between the requester and the patient
/// </summary>
public enum TreatmentLinkType
{
    /// <summary>
    /// No treatment connection exists.
    /// </summary>
    NoLink,

    /// <summary>
    /// Treatment connection.
    /// </summary>
    Link,
}
