using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Trades.ListTrades;

public sealed record ListTradesQuery : IQuery<TradesResponse>;
