using Common.Domain.Exceptions;
using Customers.Domain.Models;

namespace Customers.Application.Exceptions;

/// <summary>
/// Wyjątek biznesowy: klient o podanym PESEL już istnieje w systemie.
/// </summary>
public sealed class CustomerDuplicatePeselException : DuplicateValueException
{
    public CustomerDuplicatePeselException()
        : base("Pesel", "Klient o podanym PESEL już istnieje w systemie.", typeof(Customer))
    {
    }
}
