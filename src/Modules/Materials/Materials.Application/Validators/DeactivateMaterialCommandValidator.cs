using Materials.InternalShared.Commands;
using FluentValidation;

namespace Materials.Application.Validators;

/// <summary>
/// Walidator komendy DeactivateMaterialCommand.
/// </summary>
public sealed class DeactivateMaterialCommandValidator : AbstractValidator<DeactivateMaterialCommand>
{
    public DeactivateMaterialCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Identyfikator surowca jest wymagany.");
    }
}
