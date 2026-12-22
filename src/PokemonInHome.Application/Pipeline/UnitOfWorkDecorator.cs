using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pipeline;

/// <summary>
/// Saves the changes of a command in one transaction, only when the command succeeds.
/// After a refusal nothing is saved, also when the handler already changed an aggregate in memory.
/// </summary>
internal static class UnitOfWorkDecorator
{
    internal sealed class CommandHandler<TCommand, TResult>(ICommandHandler<TCommand, TResult> inner, IUnitOfWork unitOfWork)
        : ICommandHandler<TCommand, TResult> where TCommand : ICommand<TResult> where TResult : notnull
    {
        public async Task<Result<TResult>> Handle(TCommand command, CancellationToken cancellationToken)
        {
            var result = await inner.Handle(command, cancellationToken);
            if (result is not Error) await unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}
