using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class BattleConfiguration : IEntityTypeConfiguration<Battle>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    public void Configure(EntityTypeBuilder<Battle> builder)
    {
        builder.ToTable("battles");
        builder.Property(battle => battle.Id).ValueGeneratedNever();
        builder.Property(battle => battle.State).HasConversion<string>().HasMaxLength(10);
        builder.Property(battle => battle.ChallengerAction).HasConversion<string>().HasMaxLength(10);
        builder.Property(battle => battle.OpponentAction).HasConversion<string>().HasMaxLength(10);
        // The client reads it as one piece, and nobody searches in it.
        builder.Property(battle => battle.LastTurn).HasColumnType("jsonb").HasConversion(
            events => JsonSerializer.Serialize(events, Json),
            json => JsonSerializer.Deserialize<List<TurnEvent>>(json, Json)!,
            // A turn replaces the list and never changes it.
            new ValueComparer<IReadOnlyList<TurnEvent>>((one, other) => ReferenceEquals(one, other), events => events.Count, events => events));
        builder.HasMany(battle => battle.Fighters).WithOne().HasForeignKey(one => one.BattleId);
        builder.HasOne<Player>().WithMany().HasForeignKey(battle => battle.ChallengerId);
        builder.HasOne<Player>().WithMany().HasForeignKey(battle => battle.OpponentId);
        builder.HasIndex(battle => new { battle.ChallengerId, battle.CreatedAt });
        builder.HasIndex(battle => new { battle.OpponentId, battle.CreatedAt });
        // One open challenge for each player, also after a double tap.
        builder.HasIndex(battle => battle.ChallengerId, "ix_battles_one_challenge").IsUnique().HasFilter("state = 'Pending'");
        // The referee asks for late battles every second.
        builder.HasIndex(battle => battle.Deadline).HasFilter("state IN ('Pending', 'Active')");
    }
}
