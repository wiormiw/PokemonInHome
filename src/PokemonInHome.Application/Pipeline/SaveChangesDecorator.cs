using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pipeline;

/// <summary>
/// Saves the changes of a command in one transaction, only when the command succeeds.
/// The <see cref="DbContext"/> is the unit of work, so there is no wrapper around it.
/// After a refusal nothing is saved, also when the handler already changed an aggregate in memory.
/// </summary>
internal static class SaveChangesDecorator
{
    internal sealed class CommandHandler<TCommand, TResult>(ICommandHandler<TCommand, TResult> inner, DbContext db)
        : ICommandHandler<TCommand, TResult> where TCommand : ICommand<TResult> where TResult : notnull
    {
        public async Task<Result<TResult>> Handle(TCommand command, CancellationToken cancellationToken)
        {
            var result = await inner.Handle(command, cancellationToken);
            if (result is Error) return result;
            await db.SaveChangesAsync(cancellationToken);
            // A save has its own transaction. Only a use case that needs row locks starts one earlier. After a refusal it rolls back with the scope.
            if (db.Database.CurrentTransaction is { } transaction) await transaction.CommitAsync(cancellationToken);
            return result;
        }
    }
}
