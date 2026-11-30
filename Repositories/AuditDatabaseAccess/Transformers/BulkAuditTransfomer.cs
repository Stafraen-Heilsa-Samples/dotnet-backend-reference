using System.Data;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces.Transformers;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Models;
using Directorate.Health.Library.Dapper.Transformers;

namespace Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Transformers;

/// <inheritdoc />
public class BulkAuditTransfomer : IBulkAuditTransfomer
{
    /// <inheritdoc />
    public IDataReader Transform(DbAuditEntry[] entries, string[] fields)
    {
        return ObjectReader.Create(entries, fields);
    }
}
