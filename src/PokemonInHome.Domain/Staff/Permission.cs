namespace PokemonInHome.Domain.Staff;

/// <summary>One thing that a role allows. Endpoints ask for a permission and never for a role, so a new role changes only <see cref="StaffRules"/>.</summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix",
    Justification = "The rule keeps the name for the permission classes of the old .NET Framework.")]
public enum Permission
{
    HandleReports,
    SuspendPlayers,

    /// <summary>Also shows the emails, because a player who lost their account asks with an email.</summary>
    DeletePlayers,
    ManageStaff,
}
