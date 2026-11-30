using Directorate.Health.Audit.Core.Configuration.Security;
using Directorate.Health.Audit.Core.Contracts.AuditSingle;
using Directorate.Health.Audit.Managers.AuditManager.Interfaces;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Endpoints;

/// <inheritdoc />
/// <summary>
/// Endpoint that allows the creation of a single auditing entry
/// </summary>
public class AuditSingleCreateEndpoint : Endpoint<AuditSingleCreateRequest, AuditSingleCreateResponse>
{
    private readonly ILogger<AuditSingleCreateEndpoint> logger;
    private readonly IAuditManager auditManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditSingleCreateEndpoint"/> class.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="auditManager"></param>
    public AuditSingleCreateEndpoint(
        ILogger<AuditSingleCreateEndpoint> logger,
        IAuditManager auditManager)
    {
        this.logger = logger;
        this.auditManager = auditManager;
    }

    /// <inheritdoc />
    public override void Configure()
    {
        Post("/audit/create");
        AuthSchemes(ApikeyConstants.SchemeName);
        Claims(AuthorizationScope.AuditWrite);

        Description(d => d.Accepts<AuditSingleCreateRequest>()
                          .Produces<AuditSingleCreateResponse>(contentType: "application/json")
                          .ProducesProblem(500)
                          .ProducesProblem(400));
        Summary(s =>
                {
                    s.Summary = "Create Single Audit";
                    s.Description = "Creates a single audit entry and returns the UUID of the newly created entry in the Directorate of Health systems";
                });
    }

    /// <inheritdoc />
    public override async Task HandleAsync(AuditSingleCreateRequest req, CancellationToken ct)
    {
        logger.LogInformation("Auditing a single entry");
        await Send.OkAsync(
                           await auditManager.AuditSingleAsync(req),
                           cancellation: ct);
    }
}
