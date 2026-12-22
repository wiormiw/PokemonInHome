using Microsoft.AspNetCore.SignalR;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Api.Realtime;

/// <summary>The live connection of a player. The server only sends. All actions of the player go through HTTP.</summary>
public sealed class GameHub(IPresence presence) : Hub<IGameClient>
{
    public override Task OnConnectedAsync() =>
        presence.ConnectedAsync(Context.ConnectionId, new PlayerId(Guid.Parse(Context.UserIdentifier!)), Context.ConnectionAborted);

    // The connection is gone, so its token is cancelled. The row must go anyway.
    public override Task OnDisconnectedAsync(Exception? exception) => presence.DisconnectedAsync(Context.ConnectionId, CancellationToken.None);
}
