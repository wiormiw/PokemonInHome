using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.RemoveFromGroup;

/// <summary>With my own name: I leave, or I say no to an invite.</summary>
public sealed record RemoveFromGroupCommand(Guid GroupId, string TrainerName) : ICommand<Success>;
