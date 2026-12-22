namespace PokemonInHome.Domain.Staff;

/// <summary>Who may do what: first by role (<see cref="May"/>), then by what the request is about (<see cref="MaySuspendUntil"/>).</summary>
public static class StaffRules
{
    public static readonly TimeSpan LongestOfModerator = TimeSpan.FromDays(7);

    public static bool May(this StaffRole role, Permission permission) => role switch
    {
        StaffRole.Admin => true,
        StaffRole.Moderator => permission is Permission.HandleReports or Permission.SuspendPlayers,
        _ => false,
    };

    /// <summary>For a new suspension, and for the one that it replaces or ends: a moderator does not undo what only an admin can decide.</summary>
    public static bool MaySuspendUntil(this StaffRole role, DateTimeOffset until, DateTimeOffset now) =>
        role == StaffRole.Admin || until <= now + LongestOfModerator;
}
