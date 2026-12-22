namespace PokemonInHome.Application.Accounts;

/// <summary>Only the player sees this.</summary>
public sealed record AccountResponse(string Email, bool IsConfirmed);
