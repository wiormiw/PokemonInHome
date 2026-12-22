namespace PokemonInHome.Api.Tests.Integration;

/// <summary>The real clock, moved forward by the test. Timers keep their real speed, so the outbox continues.</summary>
internal sealed class ShiftedClock : TimeProvider
{
    public TimeSpan Offset { get; set; }

    public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + Offset;
}
