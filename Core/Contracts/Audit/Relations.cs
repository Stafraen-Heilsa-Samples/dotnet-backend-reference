namespace Directorate.Health.Audit.Core.Contracts.Audit;

/// <summary>
/// Describes the relationship to data in external systems
/// </summary>
public class Relations
{
    /// <summary>
    /// Unique id for an entry in the external system. This identifier is only relevant to the external system and can be used
    /// to uniquely connect the audit entry to the relevant data in the external system.
    /// </summary>
    /// <example>458898798335</example>
    public string ExternalId { get; set; }

    /// <summary>
    /// The identifier of the system at the requester, something that holds meaning to the system administrators
    /// within the organization or uniquely identifies this system within the organization.
    /// </summary>
    /// <example>MILO-21</example>
    public string SystemId { get; set; }

    /// <summary>
    /// Name of the external system in plain language that is accessible and can be understood by the general public.
    /// </summary>
    /// <remarks>
    ///     This text should be in Icelandic.
    ///     It should be assumed that this information will be visible to the general public.
    /// </remarks>
    /// <example>"Upplýsingakerfi LSH", "Heilsugátt", "Lyfjagátt", "Heilsuvera" etc</example>
    public string SystemName { get; set; }

    /// <summary>
    ///     Describes, in plain language, the relationship that this external data has to the audit entry.
    /// </summary>
    /// <remarks>
    ///     This text should be in Icelandic.
    ///     It should be assumed that this information will be visible to the general public.
    /// </remarks>
    /// <example>
    ///    "Afgreiðsla lyfja", "Bólusetningarblað", "Innlögn", "Uppskurður", "Myndgreining" etc
    /// </example>
    public string Description { get; set; }
}
