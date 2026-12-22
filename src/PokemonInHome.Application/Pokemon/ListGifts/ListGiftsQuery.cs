using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Pokemon.ListGifts;

public sealed record ListGiftsQuery : IQuery<GiftResponse[]>;
