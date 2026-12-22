using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Application.Pokemon;

internal static class Collection
{
    /// <summary>One page of the Pokémon of a player, newest first.</summary>
    public static Task<PagedResponse<PokemonResponse>> CollectionOfAsync(
        this DbContext db, PlayerId owner, int page, int pageSize, CancellationToken cancellationToken) =>
        db.PageOfAsync(db.Set<OwnedPokemon>().Where(pokemon => pokemon.OwnerId == owner).OrderByDescending(pokemon => pokemon.CaughtAt).ThenByDescending(pokemon => pokemon.Id),
            page, pageSize, cancellationToken);

    public static async Task<PagedResponse<PokemonResponse>> PageOfAsync(
        this DbContext db, IOrderedQueryable<OwnedPokemon> owned, int page, int pageSize, CancellationToken cancellationToken)
    {
        var items = await owned
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(pokemon => new PokemonResponse(
                pokemon.Id.Value, pokemon.SpeciesId.Value, pokemon.Nickname == null ? null : pokemon.Nickname.Value, pokemon.Level,
                new IvsResponse(pokemon.Ivs.Hp, pokemon.Ivs.Attack, pokemon.Ivs.Defense, pokemon.Ivs.SpecialAttack, pokemon.Ivs.SpecialDefense, pokemon.Ivs.Speed),
                // Only for the rows of the page: a late page of a large collection does not look up the names before it.
                db.Set<Player>().Where(player => player.Id == pokemon.OriginalTrainerId).Select(player => player.Name.Value).First(),
                pokemon.CaughtAt, pokemon.IsShiny, NatureResponse.Of(pokemon.Nature), pokemon.Moves))
            .ToListAsync(cancellationToken);
        return new PagedResponse<PokemonResponse>(items, page, pageSize, await owned.CountAsync(cancellationToken));
    }
}
