using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Cards.MakeCard;

/// <summary>The owner wants to show a Pokémon to the world. Before this, nobody outside can read it.</summary>
public sealed record MakeCardCommand(Guid PokemonId) : ICommand<CardCodeResponse>;
