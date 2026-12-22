using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Staff.CloseReport;

/// <summary>Closes all open reports about one message.</summary>
internal sealed class CloseReportHandler(DbContext db, ICurrentStaff staff, TimeProvider clock) : ICommandHandler<CloseReportCommand, Success>
{
    public async Task<Result<Success>> Handle(CloseReportCommand command, CancellationToken cancellationToken)
    {
        var id = new ChatMessageId(command.MessageId);
        var reports = await db.Set<MessageReport>().Where(report => report.MessageId == id && report.ClosedAt == null).ToListAsync(cancellationToken);
        if (reports is []) return StaffErrors.ReportNotFound;
        reports.ForEach(report => report.Close(staff.Id, clock.GetUtcNow()));
        // These words stayed only for the report.
        if (await db.Set<ChatMessage>().SingleOrDefaultAsync(message => message.Id == id
            && db.Set<Player>().Any(player => player.Id == message.SenderId && player.LeftAt != null), cancellationToken) is { } message) db.Remove(message);
        return Success.Value;
    }
}
