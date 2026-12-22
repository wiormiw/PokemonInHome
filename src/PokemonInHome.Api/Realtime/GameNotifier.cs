using Microsoft.AspNetCore.SignalR;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Api.Realtime;

internal sealed class GameNotifier(IHubContext<GameHub, IGameClient> hub) : IGameNotifier
{
    public Task PokedexChanged(PlayerId player, CancellationToken cancellationToken) => To(player).PokedexChanged();

    public Task FriendsChanged(PlayerId player, CancellationToken cancellationToken) => To(player).FriendsChanged();

    public Task FeedChanged(IReadOnlyCollection<PlayerId> players, CancellationToken cancellationToken) =>
        To(players).FeedChanged();

    public Task ChatChanged(IReadOnlyCollection<PlayerId> players, CancellationToken cancellationToken) =>
        To(players).ChatChanged();

    public Task TradeOffered(PlayerId player, Guid tradeId, CancellationToken cancellationToken) => To(player).TradeOffered(tradeId);

    public Task TradeCompleted(PlayerId player, Guid tradeId, CancellationToken cancellationToken) => To(player).TradeCompleted(tradeId);

    public Task TradeClosed(PlayerId player, Guid tradeId, CancellationToken cancellationToken) => To(player).TradeClosed(tradeId);

    public Task GiftReceived(PlayerId player, Guid pokemonId, CancellationToken cancellationToken) => To(player).GiftReceived(pokemonId);

    public Task SightingsImported(PlayerId player, Guid importId, CancellationToken cancellationToken) => To(player).SightingsImported(importId);

    public Task BattleChallenged(PlayerId player, Guid battleId, CancellationToken cancellationToken) => To(player).BattleChallenged(battleId);

    public Task BattleChanged(PlayerId player, Guid battleId, CancellationToken cancellationToken) => To(player).BattleChanged(battleId);

    private IGameClient To(IReadOnlyCollection<PlayerId> players) => hub.Clients.Users([.. players.Select(player => player.ToString())]);

    private IGameClient To(PlayerId player) => hub.Clients.User(player.ToString());
}
