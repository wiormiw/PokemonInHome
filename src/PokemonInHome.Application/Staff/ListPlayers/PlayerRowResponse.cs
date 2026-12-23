using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Staff.ListPlayers;

/// <summary>The email is only for staff who can delete accounts. A suspension that is over is not here.</summary>
public sealed record PlayerRowResponse(
    Guid Id, string TrainerName, int TrainerId, Region Region, DateTimeOffset Since, bool IsOnline, string? Email, DateTimeOffset? SuspendedUntil, string? SuspensionReason,
    TrainerLook? Look);
