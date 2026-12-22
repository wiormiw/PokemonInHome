using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Chats;

/// <summary>A chat that the player may read and write: a friend, or a group with this player in it.</summary>
internal sealed record OpenChat(PlayerId? Friend, ChatGroup? Group);
