using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Encounters.GetActiveEncounter;

internal sealed class GetActiveEncounterHandler(DbContext db, ICurrentUser user, TimeProvider clock)
    : IQueryHandler<GetActiveEncounterQuery, EncounterResponse>
{
    public async Task<Result<EncounterResponse>> Handle(GetActiveEncounterQuery query, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        return await db.Set<Encounter>()
            .Where(encounter => encounter.PlayerId == user.Id && encounter.State == EncounterState.Active && encounter.ExpiresAt > now)
            .Select(encounter => new EncounterResponse(encounter.Id.Value, encounter.SpeciesId.Value, encounter.Level, encounter.ExpiresAt, encounter.IsShiny,
                db.Set<OwnedPokemon>().Count(one => one.OwnerId == user.Id && one.SpeciesId == encounter.SpeciesId)))
            .SingleOrDefaultAsync(cancellationToken) is { } response ? response : EncounterErrors.NoneActive;
    }
}
