using Common.Domain.Exceptions;
using Materials.Domain.Models;

namespace Materials.Application.Exceptions;

/// <summary>
/// Wyjątek biznesowy: surowiec o podanym kodzie już istnieje w systemie.
/// </summary>
public sealed class MaterialDuplicateCodeException : DuplicateValueException
{
    public MaterialDuplicateCodeException()
        : base("Code", "Surowiec o podanym kodzie już istnieje w systemie.", typeof(Material))
    {
    }
}
