namespace PokemonInHome.Application.Chats;

/// <summary>A friend or a group: one of the two is set.</summary>
public sealed record ChatTarget(string? TrainerName, Guid? GroupId);
