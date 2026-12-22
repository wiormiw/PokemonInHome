using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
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
        var all = await catalog.ListAsync(cancellationToken);
        var candidates = command.Place is { } place
            ? all.Where(one => one.Region == region && one.Place == place).ToArray()
            : await legends.NearAsync(user.Id, region, cancellationToken);
        if (candidates is []) return EncounterErrors.NoLegend;

        var species = SpeciesPicker.Pick(candidates, command.Place is null ? 0 : await PatienceAsync(candidates, now, cancellationToken), random);
        var level = command.Place is { } home && PlaceLevels.Of(home) is var (min, max) ? random.Next(min, max + 1) : EncounterRules.LegendLevel;
        var encounter = Encounter.Start(user.Id, new SpeciesId(species.Id), level, Ivs.Roll(random), now, random.NextDouble() < EncounterRules.ShinyChance, NatureRules.Roll(random));
        db.Add(encounter);
        var inBox = await db.Set<OwnedPokemon>().CountAsync(one => one.OwnerId == user.Id && one.SpeciesId == encounter.SpeciesId, cancellationToken);
        return new EncounterResponse(encounter.Id.Value, species.Id, level, encounter.ExpiresAt, encounter.IsShiny, inBox);
    }

    /// <summary>How many meetings in a row were in this place, since the last rare one. Nothing is saved for it.</summary>
    private async Task<int> PatienceAsync(SpeciesResponse[] here, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var windowStart = now - EncounterRules.PatienceWindow;
        var last = await db.Set<Encounter>()
            .Where(encounter => encounter.PlayerId == user.Id && encounter.StartedAt > windowStart)
            .OrderByDescending(encounter => encounter.StartedAt)
            .Select(encounter => encounter.SpeciesId)
            .Take(EncounterRules.MaxPatience)
            .ToListAsync(cancellationToken);
        return last.TakeWhile(id => here.Any(one => one.Id == id.Value && one.CaptureRate > EncounterRules.RareCaptureRate)).Count();
    }
}
