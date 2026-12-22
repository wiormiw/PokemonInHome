namespace PokemonInHome.Application.Common;

/// <summary>A command that makes something returns only its id. Read it with the query endpoint (CQRS).</summary>
public sealed record IdResponse(Guid Id);
