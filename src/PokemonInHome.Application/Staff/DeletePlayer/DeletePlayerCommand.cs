using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff.DeletePlayer;

public sealed record DeletePlayerCommand(Guid PlayerId) : ICommand<Success>;
