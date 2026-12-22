namespace PokemonInHome.Domain.Chats;

public readonly record struct ChatGroupId(Guid Value)
{
    public static ChatGroupId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
