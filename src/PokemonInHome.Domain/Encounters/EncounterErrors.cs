using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Encounters;

/// <summary>All refusals about encounters, in one place. The codes are public API: do not change them.</summary>
public static class EncounterErrors
{
    public static ConflictError TooSoon => new("encounter.too_soon", $"Wait {EncounterRules.Cooldown.TotalSeconds:0} seconds between two encounters.");

    public static ConflictError NoLegend => new("encounter.no_legend", "There is no legendary Pokémon near you now.");

    public static NotFoundError NotFound(EncounterId id) => new("encounter.not_found", $"You have no encounter {id}.");

    public static ConflictError NotActive => new("encounter.not_active", "This encounter ended.");

    public static ConflictError Expired => new("encounter.expired", "The Pokémon walked away. Look for another one.");

    public static NotFoundError NoneActive => new("encounter.none_active", "There is no Pokémon in front of you.");
}
