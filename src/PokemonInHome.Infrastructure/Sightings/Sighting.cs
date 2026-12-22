namespace PokemonInHome.Infrastructure.Sightings;

/// <summary>One line of a file. A struct, so a batch of 50,000 is one array and not 50,000 objects.</summary>
internal readonly record struct Sighting(short SpeciesId, double Latitude, double Longitude, DateTime SeenAt);
