using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Trades.RejectTrade;

public sealed record RejectTradeCommand(Guid TradeId) : ICommand<Success>;
