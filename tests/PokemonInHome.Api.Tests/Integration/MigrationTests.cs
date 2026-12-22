using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>A migration that changes rows runs here on a database that has some.</summary>
public sealed class MigrationTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Caught_pokemon_get_a_nature_and_a_running_battle_keeps_its_attacks()
    {
        using var client = factory.CreateApiClient();
        await using var scope = factory.Services.CreateAsyncScope();
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(factory.NewDatabase()).Options, scope.ServiceProvider);
        await db.GetService<IMigrator>().MigrateAsync("20261222132210_TrainerLook", Ct);
        // Only these two tables change, so the rows do not need their players and battles.
        await db.Database.ExecuteSqlRawAsync("""
            SET session_replication_role = replica;
            INSERT INTO owned_pokemon (id, original_trainer_id, species_id, level, caught_at, created_at, is_shiny, ivs_hp, ivs_attack, ivs_defense, ivs_special_attack, ivs_special_defense, ivs_speed)
            SELECT gen_random_uuid(), gen_random_uuid(), 25, 5, now(), now(), false, 1, 1, 1, 1, 1, 1 FROM generate_series(1, 200);
            INSERT INTO battle_fighters (battle_id, is_challenger, slot, pokemon_id, species_id, type1, type2, is_shiny, attack, defense, special_attack, special_defense, speed, max_hp, hp)
            SELECT gen_random_uuid(), true, 1, gen_random_uuid(), 25, 'Electric', type2, false, 1, 1, 1, 1, 1, 1, 1 FROM (VALUES (NULL), ('Flying')) AS types (type2);
            SET session_replication_role = DEFAULT;
            """, Ct);

        await db.Database.MigrateAsync(Ct);

        var natures = await db.Set<OwnedPokemon>().Select(one => one.Nature).ToListAsync(Ct);
        natures.Count.ShouldBe(200);
        natures.Distinct().Count().ShouldBeGreaterThan(15, "each one gets its own");
        (await db.Set<OwnedPokemon>().AllAsync(one => one.Moves == null, Ct)).ShouldBeTrue();
        foreach (var one in await db.Set<Fighter>().ToListAsync(Ct))
            (one.HealsLeft, one.IsSlowed, string.Join(' ', one.Moves)).ShouldBe((MoveRules.MaxHeals, false, string.Join(' ', MoveRules.FirstOf(one.Type2))));

        await db.Database.EnsureDeletedAsync(Ct);
    }
}
