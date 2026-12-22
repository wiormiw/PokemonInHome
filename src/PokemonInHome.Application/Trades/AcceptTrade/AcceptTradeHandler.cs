using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.AcceptTrade;

internal sealed class AcceptTradeHandler(DbContext db, ICurrentUser user) : ICommandHandler<AcceptTradeCommand, Success>
{
    public async Task<Result<Success>> Handle(AcceptTradeCommand command, CancellationToken cancellationToken)
    {
        var id = new TradeOfferId(command.TradeId);
        return await db.FindTradeAsync(id, user.Id, cancellationToken) is { } trade ? trade.Accept(user.Id) : TradeErrors.NotFound(id);
    }
}
