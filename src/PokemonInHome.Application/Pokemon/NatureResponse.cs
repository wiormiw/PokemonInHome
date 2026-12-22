using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Application.Pokemon;

/// <summary>10% more of one stat and 10% less of another. Both are null for a nature that changes nothing.</summary>
public sealed record NatureResponse(string Name, string? More, string? Less)
{
    public static NatureResponse Of(Nature nature)
    {
        var change = NatureRules.ChangeOf(nature);
        return new NatureResponse(nature.ToString(), change?.More.ToString(), change?.Less.ToString());
    }
}
