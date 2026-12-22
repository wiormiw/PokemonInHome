using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Trades.CancelTrade;

public sealed record CancelTradeCommand(Guid TradeId) : ICommand<Success>;
