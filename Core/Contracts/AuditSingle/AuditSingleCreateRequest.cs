using System.Diagnostics.CodeAnalysis;
using Directorate.Health.Audit.Core.Contracts.Audit;

namespace Directorate.Health.Audit.Core.Contracts.AuditSingle;

/// <summary>
/// Request to record a single audit entry in the system
/// </summary>
public class AuditSingleCreateRequest
{
    /// <summary>
    /// The timestamp that the data was accessed by the requesting system.
    /// </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/ISO_8601" target="_blank">Format: ISO 8601 (YYYY-MM-DDThh:mm:ssZ)</a>
    /// </remarks>
    /// <example>2024-06-01T21:22:31.305Z</example>
    public string AccessTimestamp { get; set; }

    /// <summary>
    /// Describes the action that was taken on the patient data.
    /// </summary>
    public ActionDetails Action { get; set; }

    /// <summary>
    /// Information about the computer terminal that hosts the software requesting the data about the patient.
    /// </summary>
    public Terminal Terminal { get; set; }

    /// <summary>
    /// Information about the person that the operation is being performed on behalf of.
    /// This is usually the logged in computer user or the employee that is using the computer system.
    /// </summary>
    public OnBehalfOf OnBehalfOf { get; set; }

    /// <summary>
    /// The person or persons that are affected by the data lookup. This is information about the person that the health information pertains to.
    /// </summary>
    /// <remarks>
    /// There can only ever be one person affected, in the case where information for more than one person is requested at the same time, i.e. early years in infant care where the child information is linked to the mothers,
    /// then two entries should be created, one for the mother and the other for the child.
    /// </remarks>
    public Affects Affects { get; set; }

    /// <summary>
    /// Plain text descriptions of why the data was requested. One entry per language.
    /// </summary>
    /// <example>Sjúkraskráreyðublað birt til skoðunar</example>
    public Reason[] Reasons { get; set; }

    /// <summary>
    /// The final status of the operation, indicating if the operation was successful or not.
    /// If not successful then this includes a description of the reason why the operation did not succeed.
    /// </summary>
    public OperationResults Results { get; set; }

    /// <summary>
    /// Indicator if the data requested included sensitive personal information as defined by the Icelandic Data Protection Authority and Act no. 90/2018 on Data Protection and the Processing of Personal Data.
    /// </summary>
    public PrivacyCategory Privacy { get; set; }

    /// <summary>
    /// List of identifiers that describe the relationship of this request to other systems at the requester side.
    /// This can include unique identifiers for registered patient operations, identifiers from imaging platforms, prescription identifier etc.
    /// </summary>
    /// <remarks>
    /// This information must be descriptive enough so that the general public understands the relationship between the data lookup and
    /// the entry in the requester system that necessitated the lookup.
    /// </remarks>
    public Relations[]? Relations { get; set; }

    /// <summary>
    /// Describes the treatment connection between the requester and the patient
    /// </summary>
    public Treatment Treatment { get; set; }

    /// <summary>
    /// Detailed information about where additional detailed information about the operation can be found in the source system.
    /// </summary>
    /// <remarks>
    /// This is used as a reference for the public to request detailed information about a change, update or deletion of information in the requester system.
    /// </remarks>
    public FurtherDetails FurtherDetails { get; set; }
}
