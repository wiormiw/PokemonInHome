using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Friends.ListBlocks;

public sealed record ListBlocksQuery : IQuery<string[]>;
