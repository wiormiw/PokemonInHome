using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.CancelTrade;

internal sealed class CancelTradeHandler(DbContext db, ICurrentUser user) : ICommandHandler<CancelTradeCommand, Success>
{
    public async Task<Result<Success>> Handle(CancelTradeCommand command, CancellationToken cancellationToken)
    {
        var id = new TradeOfferId(command.TradeId);
        return await db.FindTradeAsync(id, user.Id, cancellationToken) is { } trade ? trade.Cancel(user.Id) : TradeErrors.NotFound(id);
    }
}
