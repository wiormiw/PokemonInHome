using PokemonInHome.Domain.Battles;

namespace PokemonInHome.Api.Contracts;

public sealed record ActionRequest
{
    /// <summary>The turn that I see. The server refuses an action for a different one.</summary>
    public required int Turn { get; init; }

    /// <summary>Quick, Primary, Secondary, SwitchTo1, SwitchTo2 or SwitchTo3.</summary>
    public required BattleAction Action { get; init; }
}
