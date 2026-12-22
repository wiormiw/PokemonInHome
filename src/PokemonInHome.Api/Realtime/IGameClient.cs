namespace PokemonInHome.Api.Realtime;

/// <summary>The messages that a client can get. The method names are the message names: do not rename them.</summary>
public interface IGameClient
{
    Task PokedexChanged();

    Task FriendsChanged();

    Task FeedChanged();

    Task ChatChanged();

    Task TradeOffered(Guid tradeId);

    Task TradeCompleted(Guid tradeId);

    Task TradeClosed(Guid tradeId);

    Task GiftReceived(Guid pokemonId);

    Task SightingsImported(Guid importId);

    Task BattleChallenged(Guid battleId);

    Task BattleChanged(Guid battleId);
}
