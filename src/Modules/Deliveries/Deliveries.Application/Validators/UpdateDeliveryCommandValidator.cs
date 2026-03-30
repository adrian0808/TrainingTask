using Deliveries.InternalShared.Commands;
using FluentValidation;

namespace Deliveries.Application.Validators;

/// <summary>
/// Walidator komendy UpdateDeliveryCommand.
/// </summary>
public sealed class UpdateDeliveryCommandValidator : AbstractValidator<UpdateDeliveryCommand>
{
    public UpdateDeliveryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Identyfikator dostawy jest wymagany.");

        RuleFor(x => x.DeliveryDate)
            .NotEmpty().WithMessage("Data dostawy jest wymagana.");

        RuleFor(x => x.Items)
            .NotNull().WithMessage("Lista pozycji dostawy jest wymagana.")
            .NotEmpty().WithMessage("Dostawa musi zawierać co najmniej jedną pozycję.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.MaterialId)
                .NotEmpty().WithMessage("Identyfikator surowca jest wymagany dla każdej pozycji.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Ilość musi być większa od zera.");
        });
    }
}
