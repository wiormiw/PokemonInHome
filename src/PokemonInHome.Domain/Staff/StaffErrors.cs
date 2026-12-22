using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Staff;

/// <summary>All refusals about the staff, in one place. The codes are public API: do not change them.</summary>
public static class StaffErrors
{
    public static ForbiddenError TooLong =>
        new("staff.too_long", $"A moderator suspends for {StaffRules.LongestOfModerator.Days} days at most, and does not change longer suspensions. Ask an admin.");

    public static ConflictError Yourself => new("staff.yourself", "You cannot remove your own account. Another admin can.");

    public static NotFoundError PlayerNotFound => new("player.not_found", "There is no such player.");

    public static NotFoundError NotFound => new("staff.not_found", "There is no such account in the staff.");

    public static NotFoundError ReportNotFound => new("report.not_found", "There is no open report about this message.");
}
