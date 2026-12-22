using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.GiftPokemon;

public sealed record GiftPokemonCommand(Guid PokemonId, string TrainerName) : ICommand<Success>;
