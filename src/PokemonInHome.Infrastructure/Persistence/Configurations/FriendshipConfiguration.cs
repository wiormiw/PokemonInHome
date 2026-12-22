using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class FriendshipConfiguration : IEntityTypeConfiguration<Friendship>
{
    public void Configure(EntityTypeBuilder<Friendship> builder)
    {
        builder.ToTable("friendships");
        builder.Property(friendship => friendship.Id).ValueGeneratedNever();
        builder.HasOne<Player>().WithMany().HasForeignKey(friendship => friendship.FirstId);
        builder.HasOne<Player>().WithMany().HasForeignKey(friendship => friendship.SecondId);
        // One row for a pair, also when both ask at the same moment.
        builder.HasIndex(friendship => new { friendship.FirstId, friendship.SecondId }).IsUnique();
    }
}
