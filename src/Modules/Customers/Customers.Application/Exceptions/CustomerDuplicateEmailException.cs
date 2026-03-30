using Common.Domain.Exceptions;
using Customers.Domain.Models;

namespace Customers.Application.Exceptions;

/// <summary>
/// Wyjątek biznesowy: klient o podanym adresie e-mail już istnieje w systemie.
/// </summary>
public sealed class CustomerDuplicateEmailException : DuplicateValueException
{
    public CustomerDuplicateEmailException()
        : base("Email", "Klient o podanym adresie e-mail już istnieje w systemie.", typeof(Customer))
    {
    }
}
