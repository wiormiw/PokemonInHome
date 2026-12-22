using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Players;

/// <summary>All refusals about players, in one place. The codes are public API: do not change them.</summary>
public static class PlayerErrors
{
    public static ConflictError NameTaken(TrainerName name) => new("player.name_taken", $"The trainer name '{name}' is taken.");
}
