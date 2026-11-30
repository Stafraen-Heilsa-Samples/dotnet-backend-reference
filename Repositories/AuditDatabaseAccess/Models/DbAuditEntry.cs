using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using FastMember;

namespace Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Models;

/// <summary>
/// Main table storing the auditing data entries
/// </summary>
[Table("AuditEntry")]
public class DbAuditEntry
{
    /// <summary>
    /// Primary id key of the audit table
    /// </summary>
    /// <remarks>This is an autoincremented value and is not unique between databases</remarks>
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    /// <summary>
    /// The unique id, UUID, that is unique and stable between databases
    /// </summary>
    [NotNull]
    public string? UniqueId { get; set; }

    /// <summary>
    /// Version of the audit schema
    /// </summary>
    public int Version { get; set; }

    /// <summary>
    /// The primary key for the api key used to create the audit entry
    /// </summary>
    [Column("Apikey_ID")]
    public long ApikeyId { get; set; }

    /// <summary>
    /// Creation date of the entry
    /// </summary>
    public DateTimeOffset Created { get; set; }

    /// <summary>
    /// User that created the entry
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// The Audit data as JSON string
    /// </summary>
    [NotNull]
    public string? AuditData { get; set; }
}
