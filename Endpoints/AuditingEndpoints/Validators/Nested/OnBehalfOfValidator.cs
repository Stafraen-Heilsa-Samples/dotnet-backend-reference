using Directorate.Health.Audit.Core.Contracts.Audit;
using Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;

/// <inheritdoc />
public class OnBehalfOfValidator : Validator<OnBehalfOf>
{
    /// <inheritdoc />
    public OnBehalfOfValidator()
    {
        RuleFor(x => x.LoginId)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.EmployeeId)
            .NotEmpty().When(x => x.Type == BehalfOfType.Manual)
            .MaximumLength(100);

        RuleFor(x => x.NationalId)
            .NotEmpty().When(x => x.Type == BehalfOfType.Manual)
            .MaximumLength(11);

        RuleFor(x => x.FullName)
            .NotEmpty().When(x => x.Type is BehalfOfType.Manual or BehalfOfType.Automation)
            .MaximumLength(100);
    }
}
