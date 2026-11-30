namespace Directorate.Health.Audit.Core.Contracts.Audit;

/// <summary>
/// The person or persons that are affected by the data lookup. This is information about the person that the health information pertains to.
/// </summary>
/// <remarks>
/// There can only ever be one person affected, in the case where information for more than one person is requested at the same time, i.e. early years in infant care where the child information is linked to the mothers,
/// then two entries should be created, one for the mother and the other for the child.
/// </remarks>
public class Affects
{
    /// <summary>
    /// The national id of the person/patient that the information belongs to
    /// </summary>
    /// <example>010130-2989</example>
    public string NationalId { get; set; }

    /// <summary>
    /// The full name of the person/patient
    /// </summary>
    public string FullName { get; set; }
}
