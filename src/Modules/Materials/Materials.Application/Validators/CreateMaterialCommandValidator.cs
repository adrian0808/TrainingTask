using Materials.Domain.Enums;
using Materials.InternalShared.Commands;
using FluentValidation;

namespace Materials.Application.Validators;

/// <summary>
/// Walidator komendy CreateMaterialCommand.
/// </summary>
public sealed class CreateMaterialCommandValidator : AbstractValidator<CreateMaterialCommand>
{
    private static readonly string[] ValidUnits = Enum.GetNames<UnitOfMeasure>();

    public CreateMaterialCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nazwa surowca jest wymagana.")
            .MaximumLength(200);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Kod surowca jest wymagany.")
            .MaximumLength(50);

        RuleFor(x => x.Unit)
            .NotEmpty().WithMessage("Jednostka miary jest wymagana.")
            .Must(BeValidUnit).WithMessage($"Jednostka miary musi być jedną z: {string.Join(", ", ValidUnits)}.");
    }

    private static bool BeValidUnit(string? unit) =>
        !string.IsNullOrWhiteSpace(unit) &&
        Enum.TryParse<UnitOfMeasure>(unit, ignoreCase: true, out _);
}
