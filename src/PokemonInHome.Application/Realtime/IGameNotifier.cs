using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Realtime;

/// <summary>Live messages to all devices of one player. They say what changed, not the new data: the client reads it again over HTTP.</summary>
public interface IGameNotifier
{
    Task PokedexChanged(PlayerId player, CancellationToken cancellationToken);
}
