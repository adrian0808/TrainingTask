using Customers.InternalShared.Commands;
using FluentValidation;

namespace Customers.Application.Validators;

/// <summary>
/// Walidator komendy RestoreCustomerCommand.
/// </summary>
public sealed class RestoreCustomerCommandValidator : AbstractValidator<RestoreCustomerCommand>
{
    public RestoreCustomerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Identyfikator klienta jest wymagany.");
    }
}
