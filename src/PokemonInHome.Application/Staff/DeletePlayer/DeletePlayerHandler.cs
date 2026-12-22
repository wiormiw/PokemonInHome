using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff.DeletePlayer;

/// <summary>For a player who cannot sign in any more and asks for it.</summary>
internal sealed class DeletePlayerHandler(PlayerEraser eraser, ICurrentStaff staff, ILogger<DeletePlayerHandler> logger) : ICommandHandler<DeletePlayerCommand, Success>
{
    public async Task<Result<Success>> Handle(DeletePlayerCommand command, CancellationToken cancellationToken)
    {
        var erased = await eraser.EraseAsync(new PlayerId(command.PlayerId), cancellationToken);
        if (erased is Success) StaffLog.PlayerDeleted(logger, staff.Id, command.PlayerId);
        return erased;
    }
}
