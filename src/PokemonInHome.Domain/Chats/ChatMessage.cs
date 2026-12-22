using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Chats;

/// <summary>One line to a friend or to a group: a text, a Pokémon, or both. It never changes.</summary>
public sealed class ChatMessage : AggregateRoot<ChatMessageId>
{
    public const int MaxLength = 300;
    public const int MaxPerMinute = 20;

    /// <summary>A chat shows this much. Older messages stay in the database.</summary>
    public static readonly TimeSpan Age = TimeSpan.FromDays(30);

    private ChatMessage() { }

    public PlayerId SenderId { get; private init; }

    /// <summary>The friend. Null in a group.</summary>
    public PlayerId? RecipientId { get; private init; }

    public ChatGroupId? GroupId { get; private init; }

    public string? Text { get; private init; }

    /// <summary>The sender owned it at that moment. The chat shows it as it is now, so nobody can fake it.</summary>
    public OwnedPokemonId? PokemonId { get; private init; }

    public static Result<ChatMessage> ToFriend(PlayerId sender, PlayerId friend, string? text, OwnedPokemonId? pokemon) =>
        Write(sender, friend, null, text, pokemon, [sender.Value, friend.Value]);

    public static Result<ChatMessage> ToGroup(PlayerId sender, ChatGroup group, string? text, OwnedPokemonId? pokemon) =>
        Write(sender, null, group.Id, text, pokemon, [.. group.Members.Select(member => member.Value)]);

    private static Result<ChatMessage> Write(PlayerId sender, PlayerId? friend, ChatGroupId? group, string? text, OwnedPokemonId? pokemon, Guid[] readers)
    {
        string? words = null;
        if (text is not null || pokemon is null)
        {
            var read = ChatText.Read(text, "text", MaxLength);
            if (read is Error error) return error;
            words = (string)read.Value!;
        }
        var message = new ChatMessage { Id = ChatMessageId.New(), SenderId = sender, RecipientId = friend, GroupId = group, Text = words, PokemonId = pokemon };
        message.Raise(new ChatChanged(readers));
        return message;
    }
}
