using Customers.InternalShared.Commands;
using FluentValidation;

namespace Customers.Application.Validators;

/// <summary>
/// Walidator komendy DeleteCustomerCommand.
/// </summary>
public sealed class DeleteCustomerCommandValidator : AbstractValidator<DeleteCustomerCommand>
{
    public DeleteCustomerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Identyfikator klienta jest wymagany.");
    }
}
