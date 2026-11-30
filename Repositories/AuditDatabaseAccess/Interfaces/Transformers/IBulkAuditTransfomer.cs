using System.Data;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Models;
using Microsoft.Data.SqlClient;

namespace Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces.Transformers;

/// <summary>
/// Transformer intended to convert values for bulk operations
/// </summary>
public interface IBulkAuditTransfomer
{
    /// <summary>
    /// Transforms the database entries into a datatable
    /// </summary>
    /// <param name="entries"></param>
    /// <param name="fields">A list of the fields that should be included in the bulk operation</param>
    /// <returns>A valid datatable</returns>
    IDataReader Transform(DbAuditEntry[] entries, string[] fields);
}
