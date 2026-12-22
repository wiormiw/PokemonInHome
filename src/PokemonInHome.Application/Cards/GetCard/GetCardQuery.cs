using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Cards.GetCard;

public sealed record GetCardQuery(string Code) : IQuery<CardResponse>;
