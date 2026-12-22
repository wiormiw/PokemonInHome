using Microsoft.AspNetCore.SignalR;

namespace PokemonInHome.Api.Realtime;

/// <summary>The live connection of a player. The server only sends. All actions of the player go through HTTP.</summary>
public sealed class GameHub : Hub<IGameClient>;
