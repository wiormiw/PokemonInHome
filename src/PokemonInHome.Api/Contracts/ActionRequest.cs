using PokemonInHome.Domain.Battles;

namespace PokemonInHome.Api.Contracts;

public sealed record ActionRequest
{
    /// <summary>The turn that I see. The server refuses an action for a different one.</summary>
    public required int Turn { get; init; }

    /// <summary>One of the three attacks that it knows, SwitchTo1, SwitchTo2, SwitchTo3 or Auto.</summary>
    public required BattleAction Action { get; init; }
}
