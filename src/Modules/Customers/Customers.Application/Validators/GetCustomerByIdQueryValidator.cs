using Customers.InternalShared.Queries;
using FluentValidation;

namespace Customers.Application.Validators;

/// <summary>
/// Walidator zapytania GetCustomerByIdQuery.
/// </summary>
public sealed class GetCustomerByIdQueryValidator : AbstractValidator<GetCustomerByIdQuery>
{
    public GetCustomerByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Identyfikator klienta jest wymagany.");
    }
}
