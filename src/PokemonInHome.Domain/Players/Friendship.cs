using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Players;

/// <summary>Two trainers who know each other, or a question from one of them. Only friends trade, give and fight.</summary>
public sealed class Friendship : AggregateRoot<FriendshipId>
{
    /// <summary>Friends and own questions together. It also limits how many trainers get one feed message.</summary>
    public const int MaxPerPlayer = 100;

    private Friendship() { }

    /// <summary>The smaller id of the two, so a pair has one row whoever asks first.</summary>
    public PlayerId FirstId { get; private init; }

    public PlayerId SecondId { get; private init; }

    public PlayerId AskedById { get; private init; }

    /// <summary>Null: the other trainer did not answer.</summary>
    public DateTimeOffset? AcceptedAt { get; private set; }

    public static Result<Friendship> Ask(PlayerId by, PlayerId other)
    {
        if (by == other) return ValidationError.For("trainerName", "You know yourself already.");
        var (first, second) = PairOf(by, other);
        var friendship = new Friendship { Id = FriendshipId.New(), FirstId = first, SecondId = second, AskedById = by };
        friendship.Changed();
        return friendship;
    }

    public Result<Success> Accept(PlayerId by, DateTimeOffset now)
    {
        if (AcceptedAt is not null) return FriendErrors.AlreadyFriends;
        if (by == AskedById) return FriendErrors.AlreadyAsked;
        AcceptedAt = now;
        Changed();
        return Success.Value;
    }

    /// <summary>Call it before the friendship is deleted, so both trainers hear about it.</summary>
    public void End() => Changed();

    public static (PlayerId First, PlayerId Second) PairOf(PlayerId one, PlayerId other) =>
        one.Value.CompareTo(other.Value) < 0 ? (one, other) : (other, one);

    private void Changed() => Raise(new FriendshipChanged(FirstId.Value, SecondId.Value));
}
