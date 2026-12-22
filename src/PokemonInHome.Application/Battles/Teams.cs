using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Battles;

internal static class Teams
{
    /// <summary>The Pokémon in the order of the ids, ready to fight. All must belong to the player.</summary>
    public static async Task<Result<IReadOnlyList<Fighter>>> LoadTeamAsync(
        this DbContext db, PlayerId owner, IReadOnlyList<Guid> pokemonIds, CancellationToken cancellationToken)
    {
        // A long list is refused by the battle. Do not load it first.
        var ids = pokemonIds.Take(BattleRules.MaxTeam + 1).Select(id => new OwnedPokemonId(id)).ToArray();
        var owned = await db.Set<OwnedPokemon>().Where(pokemon => ids.Contains(pokemon.Id) && pokemon.OwnerId == owner)
            .Join(db.Set<PokemonSpecies>(), pokemon => pokemon.SpeciesId, species => species.Id, (pokemon, species) => new { Pokemon = pokemon, Species = species })
            .ToDictionaryAsync(row => row.Pokemon.Id, cancellationToken);

        List<Fighter> team = [];
        foreach (var id in ids)
        {
            if (!owned.TryGetValue(id, out var row)) return OwnedPokemonErrors.NotFound(id);
            team.Add(Fighter.From(row.Pokemon, row.Species));
        }
        return team;
    }

    /// <summary>A Pokémon in a running battle cannot leave its owner. Lock it first with <c>ChangeOwnersAsync</c>, or a battle can start after this answer.</summary>
    public static Task<bool> IsInBattleAsync(this DbContext db, OwnedPokemonId[] pokemon, CancellationToken cancellationToken) =>
        db.Set<Battle>().AnyAsync(battle => battle.State == BattleState.Active && battle.Fighters.Any(one => pokemon.Contains(one.PokemonId)), cancellationToken);
}
