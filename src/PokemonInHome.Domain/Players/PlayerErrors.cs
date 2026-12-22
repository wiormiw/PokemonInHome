using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Players;

/// <summary>All refusals about players, in one place. The codes are public API: do not change them.</summary>
public static class PlayerErrors
{
    public static ConflictError NameTaken(TrainerName name) => new("player.name_taken", $"The trainer name '{name}' is taken.");

    public static ConflictError PassportNeeded =>
        new("region.passport_needed", "Catch more than half of the species of each region that you opened. Then you can open another one.");

    public static NotFoundError NotFound(string name) => new("player.not_found", $"There is no trainer '{name}'.");
}
