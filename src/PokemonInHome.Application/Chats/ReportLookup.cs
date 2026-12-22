using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Chats;

namespace PokemonInHome.Application.Chats;

internal static class ReportLookup
{
    /// <summary>Such a group stays when nobody is left: nobody can delete a reported message by leaving.</summary>
    public static Task<bool> HasReportsAsync(this DbContext db, ChatGroupId group, CancellationToken cancellationToken) => db.Set<MessageReport>()
        .AnyAsync(report => db.Set<ChatMessage>().Any(message => message.Id == report.MessageId && message.GroupId == group), cancellationToken);
}
