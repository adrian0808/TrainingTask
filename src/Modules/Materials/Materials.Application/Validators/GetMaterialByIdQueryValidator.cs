using Materials.InternalShared.Queries;
using FluentValidation;

namespace Materials.Application.Validators;

/// <summary>
/// Walidator zapytania GetMaterialByIdQuery.
/// </summary>
public sealed class GetMaterialByIdQueryValidator : AbstractValidator<GetMaterialByIdQuery>
{
    public GetMaterialByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Identyfikator surowca jest wymagany.");
    }
}
