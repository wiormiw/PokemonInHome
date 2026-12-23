using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.ListPlayerPokemon;

/// <summary>Another player's collection, to choose a Pokémon for a trade.</summary>
internal sealed class ListPlayerPokemonHandler(DbContext db, SpeciesCatalog catalog) : IQueryHandler<ListPlayerPokemonQuery, PagedResponse<PokemonResponse>>
{
    public async Task<Result<PagedResponse<PokemonResponse>>> Handle(ListPlayerPokemonQuery query, CancellationToken cancellationToken)
    {
        if (await db.FindPlayerAsync(query.TrainerName, cancellationToken) is not { } player) return PlayerErrors.NotFound(query.TrainerName);
        var page = await db.CollectionOfAsync(catalog, player.Id, query.Search, query.Page, query.PageSize, cancellationToken);
        // The attacks are a secret until a battle.
        return page with { Items = [.. page.Items.Select(one => one with { Moves = null })] };
    }
}
