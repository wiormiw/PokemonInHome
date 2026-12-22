using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Infrastructure.Persistence.Conventions;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class ChatGroupConfiguration : IEntityTypeConfiguration<ChatGroup>
{
    public void Configure(EntityTypeBuilder<ChatGroup> builder)
    {
        builder.ToTable("chat_groups");
        builder.Property(group => group.Id).ValueGeneratedNever();
        builder.Property(group => group.Name).HasMaxLength(ChatGroup.MaxNameLength);
        builder.PrimitiveCollection(group => group.Members).ElementType().HasConversion<ValueObjectConverters.PlayerIdConverter>();
        builder.PrimitiveCollection(group => group.Invited).ElementType().HasConversion<ValueObjectConverters.PlayerIdConverter>();
        builder.HasIndex(group => group.Members).HasMethod("gin");
        builder.HasIndex(group => group.Invited).HasMethod("gin");
    }
}
