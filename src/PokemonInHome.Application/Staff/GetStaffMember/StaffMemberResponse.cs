using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Staff.GetStaffMember;

/// <summary>The screens show only what the permissions allow. The API checks each request anyway.</summary>
public sealed record StaffMemberResponse(string Email, StaffRole Role, Permission[] Permissions);
