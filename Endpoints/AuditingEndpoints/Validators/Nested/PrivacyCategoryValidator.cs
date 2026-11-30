using Directorate.Health.Audit.Core.Contracts.Audit;
using Directorate.Health.Audit.Core.Contracts.Audit.Enumerations;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;

/// <inheritdoc />
public class PrivacyCategoryValidator : Validator<PrivacyCategory>
{
    /// <inheritdoc />
    public PrivacyCategoryValidator()
    {
        RuleFor(x => x.Scope)
            .NotEmpty()
            .IsInEnum();

        RuleFor(x => x.Fields)
            .NotEmpty().When(x => x.Scope == PrivacyScope.Sensitive);

        RuleForEach(x => x.Fields)
            .NotEmpty().When(x => x.Scope == PrivacyScope.Sensitive);
    }
}
