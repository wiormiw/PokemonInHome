using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Staff.GetStaffMember;

internal sealed class GetStaffMemberHandler(IStaffAccounts accounts, ICurrentStaff staff) : IQueryHandler<GetStaffMemberQuery, StaffMemberResponse>
{
    public async Task<Result<StaffMemberResponse>> Handle(GetStaffMemberQuery query, CancellationToken cancellationToken) =>
        (await accounts.ListAsync(cancellationToken)).SingleOrDefault(one => one.Id == staff.Id) is { } me
            ? new StaffMemberResponse(me.Email, me.Role, [.. Enum.GetValues<Permission>().Where(one => me.Role.May(one))])
            : StaffErrors.NotFound;
}
