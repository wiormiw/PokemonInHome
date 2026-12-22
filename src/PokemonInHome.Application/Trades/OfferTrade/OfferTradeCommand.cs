using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;

namespace PokemonInHome.Application.Trades.OfferTrade;

public sealed record OfferTradeCommand(Guid OfferedPokemonId, Guid RequestedPokemonId) : ICommand<IdResponse>;
