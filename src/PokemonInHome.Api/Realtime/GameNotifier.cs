using Microsoft.AspNetCore.SignalR;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Api.Realtime;

internal sealed class GameNotifier(IHubContext<GameHub, IGameClient> hub) : IGameNotifier
{
    public Task PokedexChanged(PlayerId player, CancellationToken cancellationToken) => To(player).PokedexChanged();

    private IGameClient To(PlayerId player) => hub.Clients.User(player.ToString());
}
