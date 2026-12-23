using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Pokemon;

internal static class Collection
{
    public const int LongestSearch = 30;
    private const string Shiny = "shiny";

    /// <summary>The Pokémon of a player with these letters in the name or the nickname. The word shiny finds the ones with the rare colors.</summary>
    public static async Task<IQueryable<OwnedPokemon>> BoxOfAsync(this DbContext db, SpeciesCatalog catalog, PlayerId owner, string? search, CancellationToken cancellationToken)
    {
        var box = db.Set<OwnedPokemon>().Where(pokemon => pokemon.OwnerId == owner);
        var words = (search ?? "").ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Contains(Shiny)) box = box.Where(pokemon => pokemon.IsShiny);
        var name = string.Join(' ', words.Where(word => word != Shiny));
        if (name.Length == 0) return box;

        // The names come from the cache, so the database only compares numbers, and only in one box.
        var kinds = (await catalog.ListAsync(cancellationToken))
            .Where(one => one.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).Select(one => new SpeciesId(one.Id)).ToArray();
#pragma warning disable CA1304, CA1311, CA1862 // This is SQL: lower() of the database.
        return box.Where(pokemon => kinds.Contains(pokemon.SpeciesId) || (pokemon.Nickname != null && ((string)(object)pokemon.Nickname).ToLower().Contains(name)));
#pragma warning restore CA1304, CA1311, CA1862
    }

    /// <summary>One page of the Pokémon of a player, newest first.</summary>
    public static async Task<PagedResponse<PokemonResponse>> CollectionOfAsync(
        this DbContext db, SpeciesCatalog catalog, PlayerId owner, string? search, int page, int pageSize, CancellationToken cancellationToken) =>
        await db.PageOfAsync((await db.BoxOfAsync(catalog, owner, search, cancellationToken)).OrderByDescending(pokemon => pokemon.CaughtAt).ThenByDescending(pokemon => pokemon.Id),
            page, pageSize, cancellationToken);

    // shortcut: page numbers. The last page of a box of 50,000 takes 56 ms, of 500 it is 0.3 ms. Go on after the last one that was shown when boxes get that big.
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
