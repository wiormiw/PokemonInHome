using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokedex.GetPokedex;

internal sealed class GetPokedexHandler(PokedexCache pokedex, ICurrentUser user) : IQueryHandler<GetPokedexQuery, PokedexResponse>
{
    public async Task<Result<PokedexResponse>> Handle(GetPokedexQuery query, CancellationToken cancellationToken) =>
        await pokedex.GetAsync(user.Id, cancellationToken);
}
