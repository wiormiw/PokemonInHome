using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Staff.RemoveStaff;

/// <summary>Nobody removes themself, so one admin is always left.</summary>
internal sealed class RemoveStaffHandler(IStaffAccounts accounts, ICurrentStaff staff, ILogger<RemoveStaffHandler> logger) : ICommandHandler<RemoveStaffCommand, Success>
{
    public async Task<Result<Success>> Handle(RemoveStaffCommand command, CancellationToken cancellationToken)
    {
        if (command.Id == staff.Id) return StaffErrors.Yourself;
        if (!await accounts.RemoveAsync(command.Id, cancellationToken)) return StaffErrors.NotFound;
        StaffLog.StaffRemoved(logger, staff.Id, command.Id);
        return Success.Value;
    }
}
