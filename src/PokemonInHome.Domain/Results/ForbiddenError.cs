namespace PokemonInHome.Domain.Results;

/// <summary>The API knows the caller, but they may not do this.</summary>
public sealed record ForbiddenError(string Code, string Message) : Error(Code, Message);
