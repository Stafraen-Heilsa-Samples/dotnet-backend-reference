using Directorate.Health.Audit.Core.Contracts.Audit;
using Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;

/// <inheritdoc />
public class ActionDetailsValidator : Validator<ActionDetails>
{
    /// <inheritdoc />
    public ActionDetailsValidator()
    {
        RuleFor(x => x.Type)
            .NotEmpty()
            .IsInEnum();

        RuleFor(x => x.Description)
            .NotEmpty().When(x => x.Type == ActionType.Other)
            .MaximumLength(100);
    }
}
