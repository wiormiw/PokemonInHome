using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.ListMyPokemon;

internal sealed class ListMyPokemonHandler(DbContext db, ICurrentUser user) : IQueryHandler<ListMyPokemonQuery, PagedResponse<PokemonResponse>>
{
    public async Task<Result<PagedResponse<PokemonResponse>>> Handle(ListMyPokemonQuery query, CancellationToken cancellationToken) =>
        await db.CollectionOfAsync(user.Id, query.Page, query.PageSize, cancellationToken);
}
