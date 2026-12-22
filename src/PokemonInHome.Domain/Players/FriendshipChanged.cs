using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Players;

/// <summary>Somebody asked, said yes, said no or stopped.</summary>
public sealed record FriendshipChanged(Guid FirstId, Guid SecondId) : IOutboxEvent;
