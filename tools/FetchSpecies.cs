// Makes the species seed file from PokeAPI. It ran one time; run it again only to change the data:
//   dotnet run tools/FetchSpecies.cs src/PokemonInHome.Infrastructure/Persistence/Seed/species.json
// The game never calls PokeAPI.
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

using var http = new HttpClient { BaseAddress = new Uri("https://pokeapi.co/api/v2/") };
http.DefaultRequestHeaders.UserAgent.ParseAdd("species-seed/1.0");
var options = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
var lines = new string[386];

await Parallel.ForAsync(1, lines.Length + 1, new ParallelOptions { MaxDegreeOfParallelism = 6 }, async (id, _) =>
{
    var pokemon = await Get($"pokemon/{id}");
    var species = await Get($"pokemon-species/{id}");
    var types = pokemon["types"]!.AsArray().OrderBy(type => (int)type!["slot"]!).Select(type => Pascal((string)type!["type"]!["name"]!)).ToList();
    var stats = pokemon["stats"]!.AsArray().ToDictionary(stat => (string)stat!["stat"]!["name"]!, stat => (int)stat!["base_stat"]!);
    lines[id - 1] = new JsonObject
    {
        ["id"] = id,
        ["name"] = (string)species["names"]!.AsArray().Single(name => (string)name!["language"]!["name"]! == "en")!["name"]!,
        ["type1"] = types[0],
        ["type2"] = types.ElementAtOrDefault(1),
        ["hp"] = stats["hp"],
        ["attack"] = stats["attack"],
        ["defense"] = stats["defense"],
        ["specialAttack"] = stats["special-attack"],
        ["specialDefense"] = stats["special-defense"],
        ["speed"] = stats["speed"],
        ["captureRate"] = (int)species["capture_rate"]!,
        // No place: a legendary Pokémon can appear anywhere. PokeAPI has habitats only up to 386.
        ["place"] = (bool)species["is_legendary"]! || (bool)species["is_mythical"]! ? null : PlaceOf((string)species["habitat"]!["name"]!),
    }.ToJsonString(options);
});

await File.WriteAllTextAsync(args[0], $"[\n  {string.Join(",\n  ", lines)}\n]\n");
Console.WriteLine($"{lines.Length} species");

async Task<JsonNode> Get(string path) => JsonNode.Parse(await http.GetStringAsync(path))!;

static string PlaceOf(string habitat) => habitat switch
{
    "grassland" => "Meadow",
    "forest" => "Forest",
    "waters-edge" => "Shore",
    "sea" => "Sea",
    "mountain" or "rough-terrain" => "Mountain",
    // Only Unown is rare and not legendary. It lives in ruins.
    "cave" or "rare" => "Cave",
    "urban" => "Town",
    _ => throw new InvalidOperationException($"No place for the habitat {habitat}"),
};

static string Pascal(string name) => char.ToUpperInvariant(name[0]) + name[1..];
