using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.InviteToGroup;

public sealed record InviteToGroupCommand(Guid GroupId, string TrainerName) : ICommand<Success>;
