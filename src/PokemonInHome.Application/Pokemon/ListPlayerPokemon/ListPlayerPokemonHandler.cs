using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.ListPlayerPokemon;

/// <summary>Another player's collection, to choose a Pokémon for a trade.</summary>
internal sealed class ListPlayerPokemonHandler(DbContext db) : IQueryHandler<ListPlayerPokemonQuery, PagedResponse<PokemonResponse>>
{
    public async Task<Result<PagedResponse<PokemonResponse>>> Handle(ListPlayerPokemonQuery query, CancellationToken cancellationToken) =>
        await db.FindPlayerAsync(query.TrainerName, cancellationToken) is { } player
            ? await db.CollectionOfAsync(player.Id, query.Page, query.PageSize, cancellationToken)
            : PlayerErrors.NotFound(query.TrainerName);
}
