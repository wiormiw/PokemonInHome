using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class PlayerConnectionConfiguration : IEntityTypeConfiguration<PlayerConnection>
{
    public void Configure(EntityTypeBuilder<PlayerConnection> builder)
    {
        builder.ToTable("player_connections");
        builder.Property(connection => connection.Id).HasMaxLength(100);
        builder.HasOne<Player>().WithMany().HasForeignKey(connection => connection.PlayerId);
    }
}
