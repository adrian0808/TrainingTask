using Common.Domain.Exceptions;
using Customers.Domain.ValueObjects;
using Customers.InternalShared.Commands;
using FluentValidation;

namespace Customers.Application.Validators;

/// <summary>
/// Walidator komendy CreateCustomerCommand.
/// </summary>
public sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    private static readonly int PeselLength = 11;

    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Imię jest wymagane.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Nazwisko jest wymagane.")
            .MaximumLength(100);

        RuleFor(x => x.Pesel)
            .NotEmpty().WithMessage("PESEL jest wymagany.")
            .Length(PeselLength).WithMessage($"PESEL musi mieć {PeselLength} cyfr.")
            .Matches(@"^\d+$").WithMessage("PESEL może zawierać tylko cyfry.")
            .Custom((pesel, ctx) =>
            {
                if (string.IsNullOrWhiteSpace(pesel) || pesel.Length != PeselLength || pesel.Any(c => !char.IsDigit(c)))
                    return;
                try
                {
                    _ = new Pesel(pesel);
                }
                catch (InvalidFormatException ex)
                {
                    ctx.AddFailure(nameof(CreateCustomerCommand.Pesel), ex.Message);
                }
            });

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Numer telefonu jest wymagany.")
            .MaximumLength(20);

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Ulica i numer są wymagane.")
            .MaximumLength(200);

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("Miasto jest wymagane.")
            .MaximumLength(100);

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("Kod pocztowy jest wymagany.")
            .Matches(@"^\d{2}-\d{3}$").WithMessage("Kod pocztowy musi być w formacie XX-XXX.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Adres e-mail jest wymagany.")
            .EmailAddress().WithMessage("Nieprawidłowy format adresu e-mail.")
            .MaximumLength(256);
    }
}
