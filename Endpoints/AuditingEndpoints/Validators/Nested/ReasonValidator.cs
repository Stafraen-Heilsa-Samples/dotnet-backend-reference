using Directorate.Health.Audit.Core.Contracts.Audit;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;

/// <inheritdoc />
public class ReasonValidator : Validator<Reason>
{
    /// <inheritdoc />
    public ReasonValidator()
    {
        RuleFor(x => x.Language)
            .IsInEnum();

        RuleFor(x => x.Description)
            .NotEmpty();
    }
}
