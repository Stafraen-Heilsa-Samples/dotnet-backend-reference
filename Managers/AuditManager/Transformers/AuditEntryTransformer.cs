using Directorate.Health.Audit.Core.Contracts.AuditBulk;
using Directorate.Health.Audit.Core.Contracts.AuditSingle;
using Directorate.Health.Audit.Core.Providers.Interfaces;
using Directorate.Health.Audit.Core.Providers.Interfaces.Formatters;
using Directorate.Health.Audit.Core.Providers.Interfaces.Providers;
using Directorate.Health.Audit.Managers.AuditManager.Interfaces.Transformers;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Models;

namespace Directorate.Health.Audit.Managers.AuditManager.Transformers;

/// <inheritdoc />
public class AuditEntryTransformer : IAuditEntryTransformer
{
    private readonly IGuidProvider guidProvider;
    private readonly IDateFormatter dateFormatter;
    private readonly IJsonSerializer jsonSerializer;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditEntryTransformer"/> class.
    /// </summary>
    /// <param name="guidProvider"></param>
    /// <param name="dateFormatter"></param>
    /// <param name="jsonSerializer"></param>
    public AuditEntryTransformer(
        IGuidProvider guidProvider,
        IDateFormatter dateFormatter,
        IJsonSerializer jsonSerializer)
    {
        this.guidProvider = guidProvider;
        this.dateFormatter = dateFormatter;
        this.jsonSerializer = jsonSerializer;
    }

    /// <inheritdoc />
    public DbAuditEntry Transform(AuditSingleCreateRequest request, long apikeyId)
    {
        return new DbAuditEntry()
               {
                   UniqueId = guidProvider.NewGuid(),
                   ApikeyId = apikeyId,
                   AuditData = jsonSerializer.Serialize(request),
                   Version = 1, // In the future this will come from the version header, for now only one version exists

                   // Other field values are auto-populated by the database on creation
               };
    }

    /// <inheritdoc />
    public AuditSingleCreateResponse Transform(DbAuditEntry dbAuditEntry)
    {
        return new AuditSingleCreateResponse()
               {
                   AuditId = dbAuditEntry.UniqueId,
                   CreateTimestamp = dateFormatter.ToIso8610(dbAuditEntry.Created),
               };
    }

    /// <inheritdoc />
    public DbAuditEntry[] Transform(AuditBulkCreateRequest request, long apikeyId)
    {
        return request.Entries.Select(x => Transform(x, apikeyId)).ToArray();
    }

    /// <inheritdoc />
    public AuditBulkCreateResponse Transform(DbAuditEntry[] dbAuditEntries)
    {
        return new AuditBulkCreateResponse()
               {
                   Count = dbAuditEntries.Length,
                   Entries = dbAuditEntries.Select(Transform).ToArray(),
               };
    }
}
