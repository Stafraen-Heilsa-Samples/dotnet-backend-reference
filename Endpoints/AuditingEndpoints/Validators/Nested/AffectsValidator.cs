using Directorate.Health.Audit.Core.Contracts.Audit;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;

/// <inheritdoc />
public class AffectsValidator : Validator<Affects>
{
    /// <inheritdoc />
    public AffectsValidator()
    {
        RuleFor(x => x.NationalId)
            .MaximumLength(11);

        RuleFor(x => x.FullName)
            .MaximumLength(100);
    }
}
