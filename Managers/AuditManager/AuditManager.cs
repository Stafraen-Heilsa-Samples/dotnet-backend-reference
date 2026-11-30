using Directorate.Health.Audit.Core.Contracts.AuditBulk;
using Directorate.Health.Audit.Core.Contracts.AuditSingle;
using Directorate.Health.Audit.Managers.AuditManager.Interfaces;
using Directorate.Health.Audit.Managers.AuditManager.Interfaces.Transformers;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces;
using Directorate.Health.Library.ApikeyAuthentication.Interfaces.Accessors;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.Audit.Managers.AuditManager;

/// <inheritdoc />
public class AuditManager : IAuditManager
{
    private readonly ILogger<AuditManager> logger;
    private readonly IAuditEntryDataAccess auditEntryDataAccess;
    private readonly IAuditEntryTransformer transformer;
    private readonly IApikeyAccessor apikeyAccessor;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditManager"/> class.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="auditEntryDataAccess"></param>
    /// <param name="transformer"></param>
    /// <param name="apikeyAccessor"></param>
    public AuditManager(
        ILogger<AuditManager> logger,
        IAuditEntryDataAccess auditEntryDataAccess,
        IAuditEntryTransformer transformer,
        IApikeyAccessor apikeyAccessor)
    {
        this.logger = logger;
        this.auditEntryDataAccess = auditEntryDataAccess;
        this.transformer = transformer;
        this.apikeyAccessor = apikeyAccessor;
    }

    /// <inheritdoc />
    public async Task<AuditSingleCreateResponse> AuditSingleAsync(AuditSingleCreateRequest request)
    {
        // Transform the audit entry into a database entity
        var apikeyId = (await apikeyAccessor.GetApikeyAsync()).Id;

        var dbAuditEntry = await auditEntryDataAccess.CreateSingleAuditAsync(transformer.Transform(request, apikeyId));

        logger.LogInformation("Auditing written successfully");
        return transformer.Transform(dbAuditEntry);
    }

    /// <inheritdoc />
    public async Task<AuditBulkCreateResponse> AuditBulkAsync(AuditBulkCreateRequest request)
    {
        // Transform the audit entry into a database entity
        var apikeyId = (await apikeyAccessor.GetApikeyAsync()).Id;

        var dbAuditEntries = await auditEntryDataAccess.CreateBulkAuditAsync(transformer.Transform(request, apikeyId));

        logger.LogInformation("{AuditEntryCount} audit entries written successfully", request.Entries.Length);
        return transformer.Transform(dbAuditEntries);
    }
}
