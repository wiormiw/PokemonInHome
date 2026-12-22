using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Staff.GetStaffMember;

public sealed record GetStaffMemberQuery : IQuery<StaffMemberResponse>;
