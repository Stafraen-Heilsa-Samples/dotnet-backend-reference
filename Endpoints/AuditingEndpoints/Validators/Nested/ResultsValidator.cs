using Directorate.Health.Audit.Core.Contracts.Audit;
using Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;

/// <inheritdoc />
public class ResultsValidator : Validator<OperationResults>
{
    /// <inheritdoc />
    public ResultsValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().When(x => x.Result != OperationResult.Granted)
            .MaximumLength(100);
    }
}
