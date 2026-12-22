using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Sprites.GetSprite;

public sealed record GetSpriteQuery(string Name) : IQuery<byte[]>;
