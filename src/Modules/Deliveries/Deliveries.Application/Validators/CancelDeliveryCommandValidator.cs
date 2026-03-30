using Deliveries.InternalShared.Commands;
using FluentValidation;

namespace Deliveries.Application.Validators;

/// <summary>
/// Walidator komendy CancelDeliveryCommand.
/// </summary>
public sealed class CancelDeliveryCommandValidator : AbstractValidator<CancelDeliveryCommand>
{
    public CancelDeliveryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Identyfikator dostawy jest wymagany.");
    }
}
