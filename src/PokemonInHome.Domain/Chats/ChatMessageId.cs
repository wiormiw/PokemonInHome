namespace PokemonInHome.Domain.Chats;

public readonly record struct ChatMessageId(Guid Value)
{
    public static ChatMessageId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
