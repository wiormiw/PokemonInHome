using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Trades.AcceptTrade;

public sealed record AcceptTradeCommand(Guid TradeId) : ICommand<Success>;
