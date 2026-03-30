using MediatR;

namespace Common.Application.Cqrs;

/// <summary>
/// Nakładka na MediatR <see cref="IRequestHandler{TRequest,TResponse}"/> – handler komendy bez zwracanej wartości.
/// </summary>
/// <typeparam name="TCommand">Typ komendy.</typeparam>
public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand>
    where TCommand : ICommand
{
}

/// <summary>
/// Nakładka na MediatR <see cref="IRequestHandler{TRequest,TResponse}"/> – handler komendy zwracającej wartość.
/// </summary>
/// <typeparam name="TCommand">Typ komendy.</typeparam>
/// <typeparam name="TResponse">Typ zwracanej wartości.</typeparam>
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}
