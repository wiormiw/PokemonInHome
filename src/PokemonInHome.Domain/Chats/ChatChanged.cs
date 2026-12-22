using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Chats;

/// <summary>A message, an invite, or a member who came or went. These players read their chats again.</summary>
public sealed record ChatChanged(Guid[] PlayerIds) : IOutboxEvent;
