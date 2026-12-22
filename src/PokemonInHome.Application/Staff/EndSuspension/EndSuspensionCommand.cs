using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff.EndSuspension;

public sealed record EndSuspensionCommand(Guid PlayerId) : ICommand<Success>;
