using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.ReportMessage;

/// <summary>Keeps the report for the people who run the game. It works after a block too, so the order does not matter.</summary>
internal sealed class ReportMessageHandler(DbContext db, ICurrentUser user, TimeProvider clock) : ICommandHandler<ReportMessageCommand, Success>
{
    public async Task<Result<Success>> Handle(ReportMessageCommand command, CancellationToken cancellationToken)
    {
        var id = new ChatMessageId(command.MessageId);
        var canRead = await db.Set<ChatMessage>().AnyAsync(message => message.Id == id && message.SenderId != user.Id
            && (message.RecipientId == user.Id || db.Set<ChatGroup>().Any(group => message.GroupId == group.Id && group.Members.Contains(user.Id))), cancellationToken);
        if (!canRead) return ChatErrors.MessageNotFound;
        if (!await db.Set<MessageReport>().AnyAsync(report => report.MessageId == id && report.ReporterId == user.Id, cancellationToken))
            db.Add(new MessageReport(id, user.Id, clock.GetUtcNow()));
        return Success.Value;
    }
}
