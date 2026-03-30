using MediatR;

namespace Common.Application.Cqrs;

/// <summary>
/// Nakładka na MediatR <see cref="IRequest"/> – komenda bez zwracanej wartości.
/// </summary>
public interface ICommand : IRequest
{
}

/// <summary>
/// Nakładka na MediatR <see cref="IRequest{TResponse}"/> – komenda zwracająca wartość.
/// </summary>
/// <typeparam name="TResponse">Typ zwracanej wartości.</typeparam>
public interface ICommand<out TResponse> : IRequest<TResponse>
{
}
