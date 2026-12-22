using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Feed;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokedex;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Infrastructure.Persistence;

internal sealed class PlayerData(AppDbContext db) : IPlayerData
{
    public async Task EraseAsync(PlayerId player, CancellationToken cancellationToken)
    {
        // Each statement would commit alone, and a failure later would leave half an account.
        if (db.Database.CurrentTransaction is null) throw new InvalidOperationException("Lock the player first.");
        await db.Set<ChatMessage>()
            .Where(message => (message.SenderId == player || message.RecipientId == player)
                && !db.Set<MessageReport>().Any(report => report.MessageId == message.Id && report.ClosedAt == null))
            .ExecuteDeleteAsync(cancellationToken);
        await db.Set<FeedPost>().Where(post => post.PlayerId == player).ExecuteDeleteAsync(cancellationToken);
        await db.Set<PlayerBlock>().Where(block => block.PlayerId == player || block.BlockedId == player).ExecuteDeleteAsync(cancellationToken);
        await db.Set<PlayerConnection>().Where(connection => connection.PlayerId == player).ExecuteDeleteAsync(cancellationToken);
        await db.Set<Encounter>().Where(encounter => encounter.PlayerId == player).ExecuteDeleteAsync(cancellationToken);
        await db.Set<PokedexEntry>().Where(entry => entry.PlayerId == player).ExecuteDeleteAsync(cancellationToken);
        await db.Set<OwnedPokemon>().Where(pokemon => pokemon.OwnerId == player).ExecuteUpdateAsync(
            pokemon => pokemon.SetProperty(one => one.OwnerId, (PlayerId?)null).SetProperty(one => one.Nickname, (Nickname?)null), cancellationToken);
    }
}
