using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Battles;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.ListMyPokemon;

internal sealed class ListMyPokemonHandler(DbContext db, ICurrentUser user, SpeciesCatalog catalog) : IQueryHandler<ListMyPokemonQuery, PagedResponse<PokemonResponse>>
{
    public async Task<Result<PagedResponse<PokemonResponse>>> Handle(ListMyPokemonQuery query, CancellationToken cancellationToken) =>
        query.ForBattle
            ? await db.PageOfAsync(ForBattle(await db.BoxOfAsync(catalog, user.Id, query.Search, cancellationToken)), query.Page, query.PageSize, cancellationToken)
            : await db.CollectionOfAsync(catalog, user.Id, query.Search, query.Page, query.PageSize, cancellationToken);

    /// <summary>The last team first, then the ones that fight most often, then the newest.</summary>
    // shortcut: it counts the battles for the whole box, keep a number on the Pokémon when a box has many thousands
    private IOrderedQueryable<OwnedPokemon> ForBattle(IQueryable<OwnedPokemon> box)
    {
        var (last, fought) = (db.LastTeamOf(user.Id), db.FightersOf(user.Id));
        return box
            .OrderBy(pokemon => last.Where(one => one.PokemonId == pokemon.Id).Select(one => (int?)one.Slot).FirstOrDefault() ?? int.MaxValue)
            .ThenByDescending(pokemon => fought.Count(one => one.PokemonId == pokemon.Id))
            .ThenByDescending(pokemon => pokemon.CaughtAt).ThenByDescending(pokemon => pokemon.Id);
    }
}
