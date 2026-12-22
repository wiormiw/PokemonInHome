using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Application.Battles;
using PokemonInHome.Application.Friends;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.GiftPokemon;

internal sealed class GiftPokemonHandler(DbContext db, ICurrentUser user, IRowLocks locks) : ICommandHandler<GiftPokemonCommand, Success>
{
    public async Task<Result<Success>> Handle(GiftPokemonCommand command, CancellationToken cancellationToken)
    {
        var id = new OwnedPokemonId(command.PokemonId);
        var (pokemon, isLast) = await db.LockToGiveAwayAsync(locks, user.Id, id, cancellationToken);
        if (pokemon is null) return OwnedPokemonErrors.NotFound(id);
        if (await db.FindPlayerAsync(command.TrainerName, cancellationToken) is not { } recipient) return PlayerErrors.NotFound(command.TrainerName);
        if (!await db.AreFriendsAsync(user.Id, recipient.Id, cancellationToken)) return FriendErrors.Needed;
        if (await db.IsInBattleAsync([id], cancellationToken)) return OwnedPokemonErrors.InBattle;
        return pokemon.GiftTo(recipient.Id, isLast);
    }
}
