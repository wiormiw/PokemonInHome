using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.RenamePokemon;

/// <summary>Null or empty removes the nickname.</summary>
public sealed record RenamePokemonCommand(Guid PokemonId, string? Nickname) : ICommand<Success>;
