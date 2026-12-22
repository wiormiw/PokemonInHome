using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Encounters.StartEncounter;

internal sealed class StartEncounterHandler(DbContext db, ICurrentUser user, SpeciesCatalog catalog, Random random, TimeProvider clock)
    : ICommandHandler<StartEncounterCommand, EncounterResponse>
{
    public async Task<Result<EncounterResponse>> Handle(StartEncounterCommand command, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var cooldownStart = now - EncounterRules.Cooldown;
        if (await db.Set<Encounter>().AnyAsync(encounter => encounter.PlayerId == user.Id && encounter.StartedAt > cooldownStart, cancellationToken))
            return EncounterErrors.TooSoon;

        var species = SpeciesPicker.Pick(await catalog.ListAsync(cancellationToken), random);
        var level = random.Next(EncounterRules.MinLevel, EncounterRules.MaxLevel + 1);
        var encounter = Encounter.Start(user.Id, new SpeciesId(species.Id), level, Ivs.Roll(random), now);
        db.Add(encounter);
        return new EncounterResponse(encounter.Id.Value, species.Id, level, encounter.ExpiresAt);
    }
}
