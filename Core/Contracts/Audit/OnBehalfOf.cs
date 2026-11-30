using Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;

namespace Directorate.Health.Audit.Core.Contracts.Audit;

/// <summary>
/// Information about the person that the operation is being performed on behalf of.
/// This is usually the logged in computer user or the employee that is using the computer system.
/// </summary>
public class OnBehalfOf
{
    /// <summary>
    /// Category of the type of process initiated the request.
    /// </summary>
    /// <example>Automation</example>
    public BehalfOfType Type { get; set; }

    /// <summary>
    /// Unique login id of the user or the system credentials of the automated process.
    /// </summary>
    /// <example>DOMAIN\user or user@example.is</example>
    public string LoginId { get; set; }

    /// <summary>
    /// The unique employee identifier
    /// </summary>
    /// <remarks>Only applies to <code>Type</code>=<code>Manual</code></remarks>
    /// <example>16444</example>
    public string EmployeeId { get; set; }

    /// <summary>
    /// The national id of the person that requested the operation.
    /// </summary>
    /// <remarks>Only applies to <code>Type</code>=<code>Manual</code></remarks>
    /// <example>010130-2989</example>
    public string NationalId { get; set; }

    /// <summary>
    /// The full name of the person that initiated or completed the operation that processed the data
    /// In case of automation then this should contain the name of the event that triggered the operation or the name of the trigger
    /// </summary>
    /// <remarks>Only required when using <code>Manual</code> or <code>Automation</code></remarks>
    public string FullName { get; set; }
}
