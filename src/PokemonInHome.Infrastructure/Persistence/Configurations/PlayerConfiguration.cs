using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.HasKey(player => player.Id);
        builder.Property(player => player.Id).ValueGeneratedNever();
        builder.Property(player => player.NormalizedName).HasMaxLength(TrainerName.MaxLength);
        builder.HasIndex(player => player.NormalizedName).IsUnique();
        builder.HasIndex(player => player.TrainerId).IsUnique();
        builder.Property(player => player.Hometown).HasConversion<string>().HasMaxLength(10);
        builder.Property(player => player.Region).HasConversion<string>().HasMaxLength(10);
        builder.PrimitiveCollection(player => player.OpenRegions).ElementType().HasConversion<string>();
    }
}
