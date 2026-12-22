using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Encounters.StartEncounter;

internal sealed class StartEncounterHandler(DbContext db, ICurrentUser user, SpeciesCatalog catalog, LegendWatch legends, Random random, TimeProvider clock)
    : ICommandHandler<StartEncounterCommand, EncounterResponse>
{
    public async Task<Result<EncounterResponse>> Handle(StartEncounterCommand command, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var cooldownStart = now - EncounterRules.Cooldown;
        if (await db.Set<Encounter>().AnyAsync(encounter => encounter.PlayerId == user.Id && encounter.StartedAt > cooldownStart, cancellationToken))
            return EncounterErrors.TooSoon;

        var region = await db.Set<Player>().Where(player => player.Id == user.Id).Select(player => player.Region).SingleAsync(cancellationToken);
        var candidates = command.Place is { } place
            ? (await catalog.ListAsync(cancellationToken)).Where(one => one.Region == region && one.Place == place).ToArray()
            : await legends.NearAsync(user.Id, region, cancellationToken);
        if (candidates is []) return EncounterErrors.NoLegend;

        var species = SpeciesPicker.Pick(candidates, random);
        var level = command.Place is { } home && PlaceLevels.Of(home) is var (min, max) ? random.Next(min, max + 1) : EncounterRules.LegendLevel;
        var encounter = Encounter.Start(user.Id, new SpeciesId(species.Id), level, Ivs.Roll(random), now, random.NextDouble() < EncounterRules.ShinyChance);
        db.Add(encounter);
        return new EncounterResponse(encounter.Id.Value, species.Id, level, encounter.ExpiresAt, encounter.IsShiny);
    }
}
