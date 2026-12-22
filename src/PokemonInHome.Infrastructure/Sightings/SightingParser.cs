using System.Collections.Frozen;
using System.Globalization;
using System.Text;

namespace PokemonInHome.Infrastructure.Sightings;

/// <summary>
/// Reads <c>species,latitude,longitude,seen_at</c>, for example <c>Pikachu,35.6586,139.7454,2026-12-22T08:00:00Z</c>.
/// It works on the bytes of the file and allocates nothing, because it runs for each of millions of lines.
/// </summary>
internal sealed class SightingParser(IEnumerable<KeyValuePair<string, short>> species)
{
    private const int LongestName = 32;
    private const string TimeFormat = "yyyy-MM-dd'T'HH:mm:ss'Z'";

    // The lookup takes a span, so a name does not become a string.
    private readonly FrozenDictionary<string, short>.AlternateLookup<ReadOnlySpan<char>> _species =
        species.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase).GetAlternateLookup<ReadOnlySpan<char>>();

    public bool TryParse(ReadOnlySpan<byte> line, out Sighting sighting)
    {
        sighting = default;
        var name = NextField(ref line);
        var latitude = NextField(ref line);
        var longitude = NextField(ref line);
        // The rest is the time. A fifth field makes it too long, so it is refused.
        if (name.Length > LongestName || line.Length != "2026-12-22T08:00:00Z".Length) return false;

        Span<char> text = stackalloc char[LongestName];
        if (!_species.TryGetValue(text[..Encoding.UTF8.GetChars(name, text)], out var id)
            || !double.TryParse(latitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var north) || north is not (>= -90 and <= 90)
            || !double.TryParse(longitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var east) || east is not (>= -180 and <= 180)
            || !DateTime.TryParseExact(text[..Encoding.UTF8.GetChars(line, text)], TimeFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var seenAt))
            return false;

        sighting = new Sighting(id, north, east, seenAt);
        return true;
    }

    private static ReadOnlySpan<byte> NextField(ref ReadOnlySpan<byte> line)
    {
        var comma = line.IndexOf((byte)',');
        var field = comma < 0 ? line : line[..comma];
        line = comma < 0 ? [] : line[(comma + 1)..];
        return field;
    }
}
