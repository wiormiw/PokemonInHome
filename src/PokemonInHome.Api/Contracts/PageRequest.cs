namespace PokemonInHome.Api.Contracts;

/// <summary>The query string of a paged list. Constructor defaults make each value optional.</summary>
/// <param name="Page">The page number, from 1.</param>
/// <param name="PageSize">Items on one page, 1-100.</param>
public sealed record PageRequest(int Page = 1, int PageSize = 20);
