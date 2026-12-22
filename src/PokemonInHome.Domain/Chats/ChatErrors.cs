using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Chats;

/// <summary>All refusals about chats, in one place. The codes are public API: do not change them.</summary>
public static class ChatErrors
{
    public static NotFoundError GroupNotFound => new("chat.group_not_found", "There is no such group, or you are not in it.");

    public static NotFoundError MessageNotFound => new("chat.message_not_found", "There is no such message for you.");

    public static ConflictError TooFast => new("chat.too_fast", $"You wrote {ChatMessage.MaxPerMinute} messages in a minute. Take a breath.");

    public static ConflictError GroupFull => new("chat.group_full", $"A group has at most {ChatGroup.MaxMembers} trainers, with the invited ones.");

    public static ConflictError TooManyGroups => new("chat.too_many_groups", $"You are in {ChatGroup.MaxPerPlayer} groups. Leave one first.");

    public static ConflictError AlreadyInGroup => new("chat.already_in_group", "This trainer is in the group or invited already.");

    public static ConflictError NotFirst => new("chat.not_first", "Only the first trainer of a group can remove somebody else.");
}
