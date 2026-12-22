using PokemonInHome.Domain.Battles;

namespace PokemonInHome.Api.Contracts;

public sealed record MovesRequest
{
    /// <summary>Three different ones of Quick, Primary, Secondary (only with a second type), Heavy, Cover, Slow and Heal.</summary>
    public required IReadOnlyList<BattleAction> Moves { get; init; }
}
