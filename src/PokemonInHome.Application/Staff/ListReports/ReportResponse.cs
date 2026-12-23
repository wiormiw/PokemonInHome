using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Staff.ListReports;

/// <summary>One message that somebody reported, with who wrote it. The nickname is of the Pokémon in the message.</summary>
public sealed record ReportResponse(
    Guid MessageId, Guid PlayerId, string TrainerName, bool HasLeft, string? Text, string? Nickname, DateTimeOffset At, string[] Reporters, DateTimeOffset? SuspendedUntil,
    int TrainerId, TrainerLook? Look);
