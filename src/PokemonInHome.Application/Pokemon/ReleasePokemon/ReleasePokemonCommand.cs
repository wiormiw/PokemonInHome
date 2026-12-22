using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.ReleasePokemon;

public sealed record ReleasePokemonCommand(Guid PokemonId) : ICommand<Success>;
