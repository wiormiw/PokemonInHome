using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Staff.EndSuspension;

internal sealed class EndSuspensionHandler(IAccounts accounts, ICurrentStaff staff, TimeProvider clock, ILogger<EndSuspensionHandler> logger) : ICommandHandler<EndSuspensionCommand, Success>
{
    public async Task<Result<Success>> Handle(EndSuspensionCommand command, CancellationToken cancellationToken)
    {
        var (id, now) = (new PlayerId(command.PlayerId), clock.GetUtcNow());
        if (!(await accounts.ListAsync([id], cancellationToken)).TryGetValue(id, out var account)) return StaffErrors.PlayerNotFound;
        if (!staff.Role.MaySuspendUntil(account.Suspension?.Until ?? now, now)) return StaffErrors.TooLong;

        await accounts.SuspendAsync(id, null, cancellationToken);
        StaffLog.SuspensionEnded(logger, staff.Id, id.Value);
        return Success.Value;
    }
}
