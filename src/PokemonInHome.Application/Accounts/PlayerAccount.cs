namespace PokemonInHome.Application.Accounts;

/// <summary>What the staff can need to know about the account of a player. The suspension can be over.</summary>
public sealed record PlayerAccount(string Email, Suspension? Suspension);
