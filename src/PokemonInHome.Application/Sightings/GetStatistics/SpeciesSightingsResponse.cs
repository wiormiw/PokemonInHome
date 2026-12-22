namespace PokemonInHome.Application.Sightings.GetStatistics;

/// <summary>The rarity is Common, Uncommon, Rare, VeryRare or Unseen.</summary>
public sealed record SpeciesSightingsResponse(int SpeciesId, long Count, string Rarity);
