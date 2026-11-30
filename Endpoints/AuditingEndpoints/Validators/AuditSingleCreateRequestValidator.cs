using Directorate.Health.Audit.Core.Contracts.AuditSingle;
using Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators.Nested;
using Directorate.Health.Library.FastEndpoints.Validation;
using FastEndpoints;
using FluentValidation;

namespace Directorate.Health.Audit.Endpoints.AuditingEndpoints.Validators;

/// <inheritdoc />
public class AuditSingleCreateRequestValidator : Validator<AuditSingleCreateRequest>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AuditSingleCreateRequestValidator"/> class.
    /// </summary>
    public AuditSingleCreateRequestValidator()
    {
        RuleFor(x => x.AccessTimestamp)
            .NotEmpty()
            .IsValidIsoDate();

        RuleFor(x => x.Action)
            .NotEmpty()
            .SetValidator(new ActionDetailsValidator());

        RuleFor(x => x.Terminal)
            .NotNull()
            .SetValidator(new TerminalValidator());

        RuleFor(x => x.OnBehalfOf)
            .NotNull()
            .SetValidator(new OnBehalfOfValidator());

        RuleFor(x => x.Affects)
            .NotNull()
            .SetValidator(new AffectsValidator());

        RuleFor(x => x.Reasons)
            .NotEmpty();

        RuleForEach(x => x.Reasons)
            .NotNull()
            .SetValidator(new ReasonValidator());

        RuleFor(x => x.Results)
            .NotNull()
            .SetValidator(new ResultsValidator());

        RuleFor(x => x.Privacy)
            .SetValidator(new PrivacyCategoryValidator());

        RuleForEach(x => x.Relations)
            .SetValidator(new RelationsValidator());

        RuleFor(x => x.Treatment)
            .NotNull()
            .SetValidator(new TreatmentValidator());

        RuleFor(x => x.FurtherDetails)
            .SetValidator(new FurtherDetailsValidator());
    }
}
