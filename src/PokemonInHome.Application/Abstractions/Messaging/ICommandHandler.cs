using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Abstractions.Messaging;

public interface ICommandHandler<in TCommand, TResult> where TCommand : ICommand<TResult> where TResult : notnull
{
    Task<Result<TResult>> Handle(TCommand command, CancellationToken cancellationToken);
}
