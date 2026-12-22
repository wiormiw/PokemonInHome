using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Chats;

/// <summary>A small group of trainers. Each member can invite a friend, and nobody is in it before they say yes.</summary>
public sealed class ChatGroup : AggregateRoot<ChatGroupId>
{
    public const int MaxNameLength = 30;
    public const int MaxMembers = 20;
    public const int MaxPerPlayer = 20;

    private ChatGroup() { }

    public string Name { get; private init; } = null!;

    /// <summary>In the order in which they came. The first one can remove others. When the first one leaves, it is the next one.</summary>
    public IReadOnlyList<PlayerId> Members { get; private set; } = [];

    public IReadOnlyList<PlayerId> Invited { get; private set; } = [];

    public static Result<ChatGroup> Start(PlayerId by, string name)
    {
        var read = ChatText.Read(name, "name", MaxNameLength);
        return read is Error error ? error : new ChatGroup { Id = ChatGroupId.New(), Name = (string)read.Value!, Members = [by] };
    }

    public Result<Success> Invite(PlayerId by, PlayerId friend)
    {
        if (!Members.Contains(by)) return ChatErrors.GroupNotFound;
        if (Members.Contains(friend) || Invited.Contains(friend)) return ChatErrors.AlreadyInGroup;
        if (Members.Count + Invited.Count >= MaxMembers) return ChatErrors.GroupFull;
        Invited = [.. Invited, friend];
        return Changed();
    }

    public Result<Success> Join(PlayerId player)
    {
        if (!Invited.Contains(player)) return ChatErrors.GroupNotFound;
        Invited = [.. Invited.Where(one => one != player)];
        Members = [.. Members, player];
        return Changed();
    }

    /// <summary>Leaves the group, says no to an invite, or removes somebody else.</summary>
    public Result<Success> Remove(PlayerId by, PlayerId player)
    {
        if (!Members.Contains(by) && !Invited.Contains(by)) return ChatErrors.GroupNotFound;
        if (by != player && Members[0] != by) return ChatErrors.NotFirst;
        Changed(player);
        Members = [.. Members.Where(one => one != player)];
        Invited = [.. Invited.Where(one => one != player)];
        return Success.Value;
    }

    private Result<Success> Changed(params PlayerId[] gone)
    {
        Raise(new ChatChanged([.. Members.Concat(Invited).Concat(gone).Distinct().Select(one => one.Value)]));
        return Success.Value;
    }
}
