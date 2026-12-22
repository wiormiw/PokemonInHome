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
        builder.Property(player => player.RowVersion).IsRowVersion();
        builder.Ignore(player => player.DomainEvents);
    }
}
