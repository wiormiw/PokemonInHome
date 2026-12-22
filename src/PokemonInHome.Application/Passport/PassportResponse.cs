using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Passport;

/// <summary>CanOpenRegion: the trainer can travel to one more region.</summary>
public sealed record PassportResponse(
    int TrainerId, string TrainerName, Region Hometown, Region Region, IReadOnlyList<Region> OpenRegions, bool CanOpenRegion);
