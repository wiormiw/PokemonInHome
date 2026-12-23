using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff.ListReports;

/// <summary>The oldest first. Moderators read only words that somebody reported, and not the chat around them.</summary>
internal sealed class ListReportsHandler(DbContext db, IAccounts accounts) : IQueryHandler<ListReportsQuery, ReportResponse[]>
{
    // shortcut: the next ones come when these are closed, add paging when one moderator is not enough
    private const int Max = 50;

    public async Task<Result<ReportResponse[]>> Handle(ListReportsQuery query, CancellationToken cancellationToken)
    {
        var open = db.Set<MessageReport>().Where(report => report.ClosedAt == null);
        var messages = await (
            from message in db.Set<ChatMessage>()
            where open.Any(report => report.MessageId == message.Id)
            join sender in db.Set<Player>() on message.SenderId equals sender.Id
            join pokemon in db.Set<OwnedPokemon>() on message.PokemonId equals (OwnedPokemonId?)pokemon.Id into shown
            from pokemon in shown.DefaultIfEmpty()
            orderby message.Id
            select new { message.Id, message.SenderId, sender.Name, sender.TrainerId, sender.Look, sender.LeftAt, message.Text, pokemon.Nickname, message.CreatedAt }).Take(Max).ToListAsync(cancellationToken);
        var ids = messages.Select(message => message.Id).ToArray();
        var reporters = (await (
            from report in open
            where ids.Contains(report.MessageId)
            join player in db.Set<Player>() on report.ReporterId equals player.Id
            orderby report.At
            select new { report.MessageId, player.Name }).ToListAsync(cancellationToken)).ToLookup(one => one.MessageId, one => one.Name.Value);
        var senders = await accounts.ListAsync([.. messages.Select(message => message.SenderId).Distinct()], cancellationToken);
        return messages.Select(message => new ReportResponse(
            message.Id.Value, message.SenderId.Value, message.Name.Value, message.LeftAt is not null, message.Text, message.Nickname?.Value, message.CreatedAt,
            [.. reporters[message.Id]], senders.GetValueOrDefault(message.SenderId)?.Suspension?.Until,
            message.TrainerId.Value, message.Look)).ToArray();
    }
}
