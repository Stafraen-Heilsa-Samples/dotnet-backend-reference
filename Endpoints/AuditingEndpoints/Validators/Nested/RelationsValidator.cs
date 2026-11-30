using Directorate.Health.Audit.Core.Contracts.Audit;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;

/// <inheritdoc />
public class RelationsValidator : Validator<Relations>
{
    /// <inheritdoc />
    public RelationsValidator()
    {
        RuleFor(x => x.ExternalId)
            .MaximumLength(50);

        RuleFor(x => x.SystemId)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.SystemName)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(100);
    }
}
