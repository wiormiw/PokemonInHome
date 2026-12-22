using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Encounters;

/// <summary>All refusals about encounters, in one place. The codes are public API: do not change them.</summary>
public static class EncounterErrors
{
    public static ConflictError TooSoon => new("encounter.too_soon", $"Wait {EncounterRules.Cooldown.TotalSeconds:0} seconds between two encounters.");

    public static NotFoundError NoneActive => new("encounter.none_active", "There is no Pokémon in front of you.");
}
