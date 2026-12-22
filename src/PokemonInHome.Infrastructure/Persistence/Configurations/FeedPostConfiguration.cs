using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Feed;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class FeedPostConfiguration : IEntityTypeConfiguration<FeedPost>
{
    public void Configure(EntityTypeBuilder<FeedPost> builder)
    {
        builder.ToTable("feed_posts");
        builder.Property(post => post.Id).ValueGeneratedNever();
        builder.Property(post => post.Kind).HasConversion<string>().HasMaxLength(20);
        builder.Property(post => post.Region).HasConversion<string>().HasMaxLength(10);
        builder.HasOne<Player>().WithMany().HasForeignKey(post => post.PlayerId);
        builder.HasOne<Player>().WithMany().HasForeignKey(post => post.OtherPlayerId);
        builder.HasIndex(post => new { post.PlayerId, post.CreatedAt });
        builder.HasIndex(post => new { post.OtherPlayerId, post.CreatedAt });
    }
}
