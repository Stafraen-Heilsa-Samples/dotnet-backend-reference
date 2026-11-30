using Directorate.Health.Audit.Core.Contracts.AuditBulk;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators;

/// <inheritdoc />
public class AuditBulkCreateRequestValidator : Validator<AuditBulkCreateRequest>
{
    /// <inheritdoc />
    public AuditBulkCreateRequestValidator()
    {
        RuleFor(x => x.Entries)
            .Must(x => x.Length > 0);

        RuleForEach(x => x.Entries)
            .SetValidator(new AuditSingleCreateRequestValidator());
    }
}
