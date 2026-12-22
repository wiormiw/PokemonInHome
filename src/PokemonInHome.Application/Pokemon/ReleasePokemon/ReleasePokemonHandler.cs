using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Application.Battles;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.ReleasePokemon;

internal sealed class ReleasePokemonHandler(DbContext db, ICurrentUser user, IRowLocks locks) : ICommandHandler<ReleasePokemonCommand, Success>
{
    public async Task<Result<Success>> Handle(ReleasePokemonCommand command, CancellationToken cancellationToken)
    {
        var id = new OwnedPokemonId(command.PokemonId);
        var (pokemon, isLast) = await db.LockToGiveAwayAsync(locks, user.Id, id, cancellationToken);
        if (pokemon is null) return OwnedPokemonErrors.NotFound(id);
        if (await db.IsInBattleAsync([id], cancellationToken)) return OwnedPokemonErrors.InBattle;
        return pokemon.Release(isLast);
    }
}
