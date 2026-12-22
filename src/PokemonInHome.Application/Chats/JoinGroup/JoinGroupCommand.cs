using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.JoinGroup;

public sealed record JoinGroupCommand(Guid GroupId) : ICommand<Success>;
