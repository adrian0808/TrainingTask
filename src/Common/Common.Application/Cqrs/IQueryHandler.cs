using MediatR;

namespace Common.Application.Cqrs;

/// <summary>
/// Nakładka na MediatR <see cref="IRequestHandler{TRequest,TResponse}"/> – handler zapytania zwracającego wartość.
/// </summary>
/// <typeparam name="TQuery">Typ zapytania.</typeparam>
/// <typeparam name="TResponse">Typ zwracanej wartości.</typeparam>
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}
