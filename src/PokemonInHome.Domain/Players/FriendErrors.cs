using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Players;

/// <summary>All refusals about friends, in one place. The codes are public API: do not change them.</summary>
public static class FriendErrors
{
    public static ConflictError Needed => new("friend.needed", "You can do this only with a trainer that you know.");

    public static ConflictError AlreadyAsked => new("friend.already_asked", "You asked this trainer already. Wait for the answer.");

    public static ConflictError AlreadyFriends => new("friend.already_friends", "You know this trainer already.");

    public static ConflictError Blocked => new("friend.blocked", "You blocked this trainer. Take the block back first.");

    public static ConflictError TooMany => new("friend.too_many", $"You have {Friendship.MaxPerPlayer} friends and open questions. Remove one first.");

    public static NotFoundError NotFound(string name) => new("friend.not_found", $"You do not know a trainer '{name}'.");
}
