using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Realtime;

/// <summary>The hub tells it when an app opens and closes its connection.</summary>
public interface IPresence
{
    Task ConnectedAsync(string connection, PlayerId player, CancellationToken cancellationToken);

    Task DisconnectedAsync(string connection, CancellationToken cancellationToken);
}
