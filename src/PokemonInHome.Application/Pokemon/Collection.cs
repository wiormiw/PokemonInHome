using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Application.Pokemon;

internal static class Collection
{
    /// <summary>One page of the Pokémon of a player, newest first.</summary>
    public static async Task<PagedResponse<PokemonResponse>> CollectionOfAsync(
        this DbContext db, PlayerId owner, int page, int pageSize, CancellationToken cancellationToken)
    {
        var owned = db.Set<OwnedPokemon>().Where(pokemon => pokemon.OwnerId == owner);
        var items = await owned
            .Join(db.Set<Player>(), pokemon => pokemon.OriginalTrainerId, player => player.Id, (pokemon, trainer) => new { Pokemon = pokemon, Trainer = trainer })
            .OrderByDescending(row => row.Pokemon.CaughtAt).ThenBy(row => row.Pokemon.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(row => new PokemonResponse(
                row.Pokemon.Id.Value, row.Pokemon.SpeciesId.Value, row.Pokemon.Nickname == null ? null : row.Pokemon.Nickname.Value, row.Pokemon.Level,
                new IvsResponse(row.Pokemon.Ivs.Hp, row.Pokemon.Ivs.Attack, row.Pokemon.Ivs.Defense,
                    row.Pokemon.Ivs.SpecialAttack, row.Pokemon.Ivs.SpecialDefense, row.Pokemon.Ivs.Speed),
                row.Trainer.Name.Value, row.Pokemon.CaughtAt))
            .ToListAsync(cancellationToken);
        return new PagedResponse<PokemonResponse>(items, page, pageSize, await owned.CountAsync(cancellationToken));
    }
}
