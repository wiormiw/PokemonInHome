using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff.SuspendPlayer;

/// <summary>No days: for ever. The player reads the reason.</summary>
public sealed record SuspendPlayerCommand(Guid PlayerId, int? Days, string Reason) : ICommand<Success>;
