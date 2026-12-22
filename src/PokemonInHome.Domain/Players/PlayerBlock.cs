namespace PokemonInHome.Domain.Players;

/// <summary>A player does not want to hear from another one. The other one is not told.</summary>
public sealed class PlayerBlock(PlayerId playerId, PlayerId blockedId)
{
    public PlayerId PlayerId { get; private init; } = playerId;

    public PlayerId BlockedId { get; private init; } = blockedId;
}
