using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Species.ListSpecies;

internal sealed class ListSpeciesHandler(SpeciesCatalog catalog) : IQueryHandler<ListSpeciesQuery, SpeciesResponse[]>
{
    public async Task<Result<SpeciesResponse[]>> Handle(ListSpeciesQuery query, CancellationToken cancellationToken) =>
        await catalog.ListAsync(cancellationToken);
}
