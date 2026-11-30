using Directorate.Health.Audit.Core.Contracts.Audit;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;

/// <inheritdoc />
public class TreatmentValidator : Validator<Treatment>
{
    /// <inheritdoc />
    public TreatmentValidator()
    {
        RuleFor(x => x.LinkType)
            .NotEmpty()
            .IsInEnum();

        RuleFor(x => x.Description)
            .MaximumLength(100);
    }
}
