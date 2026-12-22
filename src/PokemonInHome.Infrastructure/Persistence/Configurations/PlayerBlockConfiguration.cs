using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class PlayerBlockConfiguration : IEntityTypeConfiguration<PlayerBlock>
{
    public void Configure(EntityTypeBuilder<PlayerBlock> builder)
    {
        builder.ToTable("player_blocks");
        builder.HasKey(block => new { block.PlayerId, block.BlockedId });
        builder.HasOne<Player>().WithMany().HasForeignKey(block => block.PlayerId);
        builder.HasOne<Player>().WithMany().HasForeignKey(block => block.BlockedId);
    }
}
