using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class FighterConfiguration : IEntityTypeConfiguration<Fighter>
{
    public void Configure(EntityTypeBuilder<Fighter> builder)
    {
        builder.ToTable("battle_fighters");
        builder.HasKey(one => new { one.BattleId, one.IsChallenger, one.Slot });
        builder.Property(one => one.Slot).ValueGeneratedNever();
        builder.Property(one => one.Type1).HasConversion<string>().HasMaxLength(10);
        builder.Property(one => one.Type2).HasConversion<string>().HasMaxLength(10);
        builder.PrimitiveCollection(one => one.Moves).ElementType(move => move.HasConversion<string>());
        builder.HasOne<OwnedPokemon>().WithMany().HasForeignKey(one => one.PokemonId);
    }
}
