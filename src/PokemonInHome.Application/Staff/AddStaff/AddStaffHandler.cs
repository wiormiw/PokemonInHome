using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff.AddStaff;

internal sealed class AddStaffHandler(IStaffAccounts accounts, ICurrentStaff staff, ILogger<AddStaffHandler> logger) : ICommandHandler<AddStaffCommand, IdResponse>
{
    public async Task<Result<IdResponse>> Handle(AddStaffCommand command, CancellationToken cancellationToken)
    {
        var added = await accounts.AddAsync(command.Email, command.Password, command.Role, cancellationToken);
        if (added is IdResponse { Id: var id }) StaffLog.StaffAdded(logger, staff.Id, id, command.Role);
        return added;
    }
}
