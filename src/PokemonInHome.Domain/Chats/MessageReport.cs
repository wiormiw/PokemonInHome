using PokemonInHome.Domain.Players;

namespace PokemonInHome.Domain.Chats;

/// <summary>Somebody says that a message is not all right. One for each reader and message.</summary>
public sealed class MessageReport(ChatMessageId messageId, PlayerId reporterId, DateTimeOffset at)
{
    public ChatMessageId MessageId { get; private init; } = messageId;

    public PlayerId ReporterId { get; private init; } = reporterId;

    public DateTimeOffset At { get; private init; } = at;
}
