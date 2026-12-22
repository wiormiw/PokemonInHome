namespace PokemonInHome.Domain.Players;

/// <summary>One open app of a player. The server refreshes it while the connection lives, so the rows of a crashed server get old.</summary>
public sealed class PlayerConnection(string id, PlayerId playerId, DateTimeOffset seenAt)
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(90);

    /// <summary>The id of the SignalR connection.</summary>
    public string Id { get; private init; } = id;

    public PlayerId PlayerId { get; private init; } = playerId;

    public DateTimeOffset SeenAt { get; private init; } = seenAt;
}
