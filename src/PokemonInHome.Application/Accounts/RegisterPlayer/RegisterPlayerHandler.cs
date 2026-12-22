using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.RegisterPlayer;

internal sealed class RegisterPlayerHandler(IAccounts accounts, DbContext db) : ICommandHandler<RegisterPlayerCommand, IdResponse>
{
    public async Task<Result<IdResponse>> Handle(RegisterPlayerCommand command, CancellationToken cancellationToken) =>
        TrainerName.Create(command.TrainerName) switch
        {
            TrainerName name => await Register(command, name, cancellationToken),
            Error error => error,
        };

    private async Task<Result<IdResponse>> Register(RegisterPlayerCommand command, TrainerName name, CancellationToken cancellationToken)
    {
        if (await db.Set<Player>().AnyAsync(player => player.NormalizedName == name.Normalized, cancellationToken)) return PlayerErrors.NameTaken(name);

        var id = PlayerId.New();
        if (await accounts.CreateAsync(id, command.Email, command.Password, cancellationToken) is Error refused) return refused;

        db.Add(Player.Register(id, name, command.Hometown));
        return new IdResponse(id.Value);
    }
}
