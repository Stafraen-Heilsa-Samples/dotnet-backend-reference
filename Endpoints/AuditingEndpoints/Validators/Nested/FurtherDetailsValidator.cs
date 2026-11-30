using Directorate.Health.Audit.Core.Contracts.Audit;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;

/// <inheritdoc />
public class FurtherDetailsValidator : Validator<FurtherDetails>
{
    /// <inheritdoc />
    public FurtherDetailsValidator()
    {
        RuleFor(x => x.InternalChangeId)
            .MaximumLength(128);
    }
}
