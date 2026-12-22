using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Players;

/// <summary>A person who plays. There is one player for each account, with the same id.</summary>
public sealed class Player : AggregateRoot<PlayerId>
{
    private Player() { }

    public TrainerName Name { get; private init; } = null!;

    /// <summary>For the unique index and the lookup by name.</summary>
    public string NormalizedName { get; private init; } = null!;

    public static Player Register(PlayerId id, TrainerName name) => new() { Id = id, Name = name, NormalizedName = name.Normalized };
}
