using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToTable("chat_messages");
        builder.Property(message => message.Id).ValueGeneratedNever();
        builder.Property(message => message.Text).HasMaxLength(ChatMessage.MaxLength);
        builder.HasOne<Player>().WithMany().HasForeignKey(message => message.SenderId);
        builder.HasOne<Player>().WithMany().HasForeignKey(message => message.RecipientId);
        builder.HasOne<ChatGroup>().WithMany().HasForeignKey(message => message.GroupId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<OwnedPokemon>().WithMany().HasForeignKey(message => message.PokemonId);
        builder.HasIndex(message => new { message.SenderId, message.RecipientId, message.Id });
        builder.HasIndex(message => new { message.GroupId, message.Id });
        // For the limit of messages in a minute.
        builder.HasIndex(message => new { message.SenderId, message.CreatedAt });
    }
}
