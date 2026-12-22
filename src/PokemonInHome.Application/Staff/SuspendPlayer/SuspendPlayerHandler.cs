using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Staff.SuspendPlayer;

/// <summary>A second suspension replaces the first one.</summary>
internal sealed class SuspendPlayerHandler(IAccounts accounts, ICurrentStaff staff, TimeProvider clock, ILogger<SuspendPlayerHandler> logger) : ICommandHandler<SuspendPlayerCommand, Success>
{
    public async Task<Result<Success>> Handle(SuspendPlayerCommand command, CancellationToken cancellationToken)
    {
        var (id, now) = (new PlayerId(command.PlayerId), clock.GetUtcNow());
        if (!(await accounts.ListAsync([id], cancellationToken)).TryGetValue(id, out var account)) return StaffErrors.PlayerNotFound;
        var until = command.Days is { } days ? now.AddDays(days) : DateTimeOffset.MaxValue;
        if (!staff.Role.MaySuspendUntil(until, now) || !staff.Role.MaySuspendUntil(account.Suspension?.Until ?? now, now)) return StaffErrors.TooLong;

        await accounts.SuspendAsync(id, new Suspension(until, command.Reason.Trim()), cancellationToken);
        StaffLog.Suspended(logger, staff.Id, id.Value, until);
        return Success.Value;
    }
}
