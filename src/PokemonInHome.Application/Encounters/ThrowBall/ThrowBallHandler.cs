using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Encounters.ThrowBall;

internal sealed class ThrowBallHandler(DbContext db, ICurrentUser user, SpeciesCatalog catalog, Random random, TimeProvider clock)
    : ICommandHandler<ThrowBallCommand, ThrowResponse>
{
    public async Task<Result<ThrowResponse>> Handle(ThrowBallCommand command, CancellationToken cancellationToken)
    {
        var id = new EncounterId(command.EncounterId);
        if (await db.Set<Encounter>().SingleOrDefaultAsync(one => one.Id == id && one.PlayerId == user.Id, cancellationToken) is not { } encounter)
            return EncounterErrors.NotFound(id);

        var species = (await catalog.ListAsync(cancellationToken)).First(one => one.Id == encounter.SpeciesId.Value);
        return encounter.Throw(species.CaptureRate, random, clock.GetUtcNow()) switch
        {
            ThrowOutcome outcome => new ThrowResponse(outcome.ToString(), encounter.CaughtPokemonId?.Value),
            Error error => error,
        };
    }
}
