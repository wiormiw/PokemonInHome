using System.Text.Json;
using System.Text.Json.Serialization;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Infrastructure.Persistence.Seed;

/// <summary>Reads species.json, which tools/FetchSpecies.cs made.</summary>
internal static class SpeciesSeed
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    public static IEnumerable<PokemonSpecies> Load()
    {
        using var file = typeof(SpeciesSeed).Assembly.GetManifestResourceStream("species.json")!;
        return JsonSerializer.Deserialize<Row[]>(file, Json)!.Select(row => new PokemonSpecies(
            new SpeciesId(row.Id), row.Name, row.Type1, row.Type2,
            row.Hp, row.Attack, row.Defense, row.SpecialAttack, row.SpecialDefense, row.Speed, row.CaptureRate, row.Place));
    }

    private sealed record Row(
        int Id, string Name, PokemonType Type1, PokemonType? Type2,
        int Hp, int Attack, int Defense, int SpecialAttack, int SpecialDefense, int Speed, int CaptureRate, Place? Place);
}
