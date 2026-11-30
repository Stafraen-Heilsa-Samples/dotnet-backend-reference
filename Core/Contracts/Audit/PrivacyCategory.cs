using Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

namespace Directorate.Health.Audit.Core.Contracts.Audit;

/// <summary>
/// Documents if the data requested included sensitive personal information as defined by the Icelandic Data Protection Authority and Act no. 90/2018 on Data Protection and the Processing of Personal Data.
/// </summary>
public class PrivacyCategory
{
    /// <summary>
    /// The type of personal information included in the data.
    /// </summary>
    public PrivacyScope Scope { get; set; }

    /// <summary>
    /// The names of the fields that contained sensitive personal information only.
    /// This should only be the names of the fields as they appear in the system or database and under no circumstances should this contain the data itself.
    /// </summary>
    /// <remarks>THIS FIELD SHOULD UNDER NO CIRCUMSTANCES CONTAIN PERSONAL INFORMATION!</remarks>
    public List<string> Fields { get; set; }
}
