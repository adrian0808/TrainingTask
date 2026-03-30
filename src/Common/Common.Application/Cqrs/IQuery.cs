using MediatR;

namespace Common.Application.Cqrs;

/// <summary>
/// Nakładka na MediatR <see cref="IRequest"/> – zapytanie bez zwracanej wartości.
/// </summary>
public interface IQuery : IRequest
{
}

/// <summary>
/// Nakładka na MediatR <see cref="IRequest{TResponse}"/> – zapytanie zwracające wartość.
/// </summary>
/// <typeparam name="TResponse">Typ zwracanej wartości.</typeparam>
public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
