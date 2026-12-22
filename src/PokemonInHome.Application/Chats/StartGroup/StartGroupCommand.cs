using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;

namespace PokemonInHome.Application.Chats.StartGroup;

public sealed record StartGroupCommand(string Name) : ICommand<IdResponse>;
