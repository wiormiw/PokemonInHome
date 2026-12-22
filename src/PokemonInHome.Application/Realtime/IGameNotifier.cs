using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Realtime;

/// <summary>Live messages to all devices of one player. They say what changed, not the new data: the client reads it again over HTTP.</summary>
public interface IGameNotifier
{
    Task PokedexChanged(PlayerId player, CancellationToken cancellationToken);

    /// <summary>A question, an answer or an end.</summary>
    Task FriendsChanged(PlayerId player, CancellationToken cancellationToken);

    /// <summary>One message for all these players.</summary>
    Task FeedChanged(IReadOnlyCollection<PlayerId> players, CancellationToken cancellationToken);

    /// <summary>One message for all these players. It is about a message, an invite or a member.</summary>
    Task ChatChanged(IReadOnlyCollection<PlayerId> players, CancellationToken cancellationToken);

    Task TradeOffered(PlayerId player, Guid tradeId, CancellationToken cancellationToken);

    Task TradeCompleted(PlayerId player, Guid tradeId, CancellationToken cancellationToken);

    /// <summary>The trade was rejected or cancelled.</summary>
    Task TradeClosed(PlayerId player, Guid tradeId, CancellationToken cancellationToken);

    Task GiftReceived(PlayerId player, Guid pokemonId, CancellationToken cancellationToken);

    Task SightingsImported(PlayerId player, Guid importId, CancellationToken cancellationToken);

    Task BattleChallenged(PlayerId player, Guid battleId, CancellationToken cancellationToken);

    Task BattleChanged(PlayerId player, Guid battleId, CancellationToken cancellationToken);
}
