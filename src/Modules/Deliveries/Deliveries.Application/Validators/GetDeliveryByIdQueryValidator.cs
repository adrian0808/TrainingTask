using Deliveries.InternalShared.Queries;
using FluentValidation;

namespace Deliveries.Application.Validators;

/// <summary>
/// Walidator zapytania GetDeliveryByIdQuery.
/// </summary>
public sealed class GetDeliveryByIdQueryValidator : AbstractValidator<GetDeliveryByIdQuery>
{
    public GetDeliveryByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Identyfikator dostawy jest wymagany.");
    }
}
