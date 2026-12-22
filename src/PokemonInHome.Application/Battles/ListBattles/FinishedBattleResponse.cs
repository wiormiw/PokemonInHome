namespace PokemonInHome.Application.Battles.ListBattles;

/// <summary>Without a winner it is a draw. Only a finished battle shows the teams, because an open challenge keeps them secret.</summary>
public sealed record FinishedBattleResponse(
    Guid Id, string Challenger, string Opponent, string? Winner, DateTimeOffset CreatedAt,
    IReadOnlyList<TeamMemberResponse> ChallengerTeam, IReadOnlyList<TeamMemberResponse> OpponentTeam);
