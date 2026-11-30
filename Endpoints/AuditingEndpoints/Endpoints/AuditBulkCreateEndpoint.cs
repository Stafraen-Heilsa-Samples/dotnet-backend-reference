using Directorate.Health.Audit.Core.Configuration.Security;
using Directorate.Health.Audit.Core.Contracts.AuditBulk;
using Directorate.Health.Audit.Managers.AuditManager.Interfaces;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Endpoints;

/// <inheritdoc />
/// <summary>
/// Endpoint that accepts multiple audit entries to be submitted at the same time
/// </summary>
public class AuditBulkCreateEndpoint : Endpoint<AuditBulkCreateRequest, AuditBulkCreateResponse>
{
    private readonly ILogger<AuditBulkCreateEndpoint> logger;
    private readonly IAuditManager auditManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditBulkCreateEndpoint"/> class.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="auditManager"></param>
    public AuditBulkCreateEndpoint(
        ILogger<AuditBulkCreateEndpoint> logger,
        IAuditManager auditManager)
    {
        this.logger = logger;
        this.auditManager = auditManager;
    }

    /// <inheritdoc />
    public override void Configure()
    {
        Post("/audit/bulk");
        AuthSchemes(ApikeyConstants.SchemeName);
        Claims(AuthorizationScope.AuditWrite);

        Description(d => d.Accepts<AuditBulkCreateRequest>()
                          .Produces<AuditBulkCreateResponse>(contentType: "application/json")
                          .ProducesProblem(500)
                          .ProducesProblem(400));
        Summary(s =>
                {
                    s.Summary = "Create Bulk Audit";
                    s.Description = "Creates multiple audit entry and returns the UUID of the newly created entries in the Directorate of Health systems. The ids are returned in the same order as the bulk items were submitted in. In case of a failure then none of the entries are inserted, the user is advised to resubmit the entire request when retrying";
                });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(AuditBulkCreateRequest req, CancellationToken ct)
    {
        logger.LogInformation("Auditing bulk entries");
        await Send.OkAsync(
                           await auditManager.AuditBulkAsync(req),
                           cancellation: ct);
    }
}
