using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.ReleasePokemon;

internal sealed class ReleasePokemonHandler(DbContext db, ICurrentUser user, IRowLocks locks) : ICommandHandler<ReleasePokemonCommand, Success>
{
    public async Task<Result<Success>> Handle(ReleasePokemonCommand command, CancellationToken cancellationToken)
    {
        var id = new OwnedPokemonId(command.PokemonId);
        var (pokemon, isLast) = await db.LockToGiveAwayAsync(locks, user.Id, id, cancellationToken);
        return pokemon is null ? OwnedPokemonErrors.NotFound(id) : pokemon.Release(isLast);
    }
}
