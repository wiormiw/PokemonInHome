using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Abstractions.Persistence;

/// <summary>Deletes in bulk, because an old account has thousands of rows. It needs the transaction of <see cref="IRowLocks"/>.</summary>
public interface IPlayerData
{
    /// <summary>
    /// Deletes the messages, news, blocks, encounters and the Pokédex of a player, and sets all their Pokémon free.
    /// Words with an open report stay for the moderators.
    /// </summary>
    Task EraseAsync(PlayerId player, CancellationToken cancellationToken);
}
