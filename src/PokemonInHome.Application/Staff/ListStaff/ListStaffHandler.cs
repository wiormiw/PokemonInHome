using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff.ListStaff;

internal sealed class ListStaffHandler(IStaffAccounts accounts) : IQueryHandler<ListStaffQuery, StaffResponse[]>
{
    public async Task<Result<StaffResponse[]>> Handle(ListStaffQuery query, CancellationToken cancellationToken) => await accounts.ListAsync(cancellationToken);
}
