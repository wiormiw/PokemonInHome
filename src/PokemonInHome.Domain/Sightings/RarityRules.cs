namespace PokemonInHome.Domain.Sightings;

public static class RarityRules
{
    /// <summary>Compares the species with an equal share for all. Common: at least that share. Uncommon: a quarter of it. Rare: a twentieth.</summary>
    public static Rarity Of(long count, long total, int speciesCount) => count == 0 ? Rarity.Unseen : ((double)count * speciesCount / total) switch
    {
        >= 1 => Rarity.Common,
        >= 0.25 => Rarity.Uncommon,
        >= 0.05 => Rarity.Rare,
        _ => Rarity.VeryRare,
    };
}
