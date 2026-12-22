namespace PokemonInHome.Application.Accounts;

/// <summary>The player cannot sign in until then. <see cref="DateTimeOffset.MaxValue"/> means for ever.</summary>
public sealed record Suspension(DateTimeOffset Until, string Reason);
