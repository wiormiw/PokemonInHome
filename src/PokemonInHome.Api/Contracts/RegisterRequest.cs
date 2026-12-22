using PokemonInHome.Domain.Species;

namespace PokemonInHome.Api.Contracts;

public sealed record RegisterRequest
{
    public required string Email { get; init; }

    /// <summary>10-128 characters.</summary>
    public required string Password { get; init; }

    /// <summary>3-20 letters, digits or underscores. Other players see it.</summary>
    public required string TrainerName { get; init; }

    /// <summary>The region where the trainer starts.</summary>
    public required Region Hometown { get; init; }
}
