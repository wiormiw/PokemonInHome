using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class MessageReportConfiguration : IEntityTypeConfiguration<MessageReport>
{
    public void Configure(EntityTypeBuilder<MessageReport> builder)
    {
        builder.ToTable("message_reports");
        builder.HasKey(report => new { report.MessageId, report.ReporterId });
        builder.HasOne<ChatMessage>().WithMany().HasForeignKey(report => report.MessageId);
        builder.HasOne<Player>().WithMany().HasForeignKey(report => report.ReporterId);
    }
}
