using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Pokemon.LearnMoves;

/// <summary>A battle that runs already keeps the attacks that it started with.</summary>
internal sealed class LearnMovesHandler(DbContext db, ICurrentUser user) : ICommandHandler<LearnMovesCommand, Success>
{
    public async Task<Result<Success>> Handle(LearnMovesCommand command, CancellationToken cancellationToken)
    {
        var id = new OwnedPokemonId(command.PokemonId);
        if (await db.Set<OwnedPokemon>().SingleOrDefaultAsync(one => one.Id == id && one.OwnerId == user.Id, cancellationToken) is not { } pokemon)
            return OwnedPokemonErrors.NotFound(id);

        return pokemon.Learn(command.Moves, await db.Set<PokemonSpecies>().SingleAsync(species => species.Id == pokemon.SpeciesId, cancellationToken));
    }
}
