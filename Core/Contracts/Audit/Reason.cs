using Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

namespace Directorate.Health.Audit.Core.Contracts.Audit;

/// <summary>
/// Plain text descriptions of why the data was requested.
/// </summary>
/// <remarks>One entry per language.</remarks>
public class Reason
{
    /// <summary>
    ///     A plain text description of the reason why the data was requested by the requester system.
    /// </summary>
    /// <remarks>
    ///     It should be assumed that this information will be visible to the general public.
    /// </remarks>
    /// <example>Sjúkraskráreyðublað birt til skoðunar</example>
    public string Description { get; set; }

    /// <summary>
    ///     The language of the text in <code>Description</code>.
    /// </summary>
    public LanguageType Language { get; set; }
}
