using Materials.Domain.Enums;
using Materials.InternalShared.Commands;
using FluentValidation;

namespace Materials.Application.Validators;

/// <summary>
/// Walidator komendy UpdateMaterialCommand.
/// </summary>
public sealed class UpdateMaterialCommandValidator : AbstractValidator<UpdateMaterialCommand>
{
    private static readonly string[] ValidUnits = Enum.GetNames<UnitOfMeasure>();

    public UpdateMaterialCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Identyfikator surowca jest wymagany.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nazwa surowca jest wymagana.")
            .MaximumLength(200);

        RuleFor(x => x.Unit)
            .NotEmpty().WithMessage("Jednostka miary jest wymagana.")
            .Must(BeValidUnit).WithMessage($"Jednostka miary musi być jedną z: {string.Join(", ", ValidUnits)}.");
    }

    private static bool BeValidUnit(string? unit) =>
        !string.IsNullOrWhiteSpace(unit) &&
        Enum.TryParse<UnitOfMeasure>(unit, ignoreCase: true, out _);
}
