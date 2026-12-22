using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.RejectTrade;

internal sealed class RejectTradeHandler(DbContext db, ICurrentUser user) : ICommandHandler<RejectTradeCommand, Success>
{
    public async Task<Result<Success>> Handle(RejectTradeCommand command, CancellationToken cancellationToken)
    {
        var id = new TradeOfferId(command.TradeId);
        return await db.FindTradeAsync(id, user.Id, cancellationToken) is { } trade ? trade.Reject(user.Id) : TradeErrors.NotFound(id);
    }
}
