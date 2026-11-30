using Directorate.Health.Audit.Core.Contracts.Audit;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;

/// <inheritdoc />
public class TerminalValidator : Validator<Terminal>
{
    /// <inheritdoc />
    public TerminalValidator()
    {
        RuleFor(x => x.Location)
            .MaximumLength(100)
            .NotEmpty();

        RuleFor(x => x.Department)
            .MaximumLength(100)
            .NotEmpty();

        RuleFor(x => x.Unit)
            .MaximumLength(100);

        RuleFor(x => x.DeviceId)
            .NotEmpty()
            .MaximumLength(50);
    }
}
