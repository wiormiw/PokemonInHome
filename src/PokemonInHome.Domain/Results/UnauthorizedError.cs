namespace PokemonInHome.Domain.Results;

/// <summary>The caller did not prove who they are.</summary>
public sealed record UnauthorizedError(string Code, string Message) : Error(Code, Message);
