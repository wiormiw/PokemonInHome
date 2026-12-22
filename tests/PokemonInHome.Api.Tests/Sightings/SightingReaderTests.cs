using System.Text;
using System.Threading.Channels;
using PokemonInHome.Infrastructure.Sightings;

namespace PokemonInHome.Api.Tests.Sightings;

public sealed class SightingReaderTests
{
    private const string Good = "Pikachu,1.5,-2.5,2026-12-22T08:00:00Z";
    private static readonly SightingParser Parser = new([new("Pikachu", 25), new("Farfetch'd", 83)]);

    private static async Task<(int Rows, int Rejected, long End)> Read(string text, long from = 0, int buffer = 64)
    {
        var channel = Channel.CreateUnbounded<SightingBatch>();
        await SightingReader.ReadAsync(new MemoryStream(Encoding.UTF8.GetBytes(text)) { Position = from }, from, Parser, 3, channel.Writer, TestContext.Current.CancellationToken, buffer);
        var (rows, rejected, end) = (0, 0, 0L);
        await foreach (var batch in channel.Reader.ReadAllAsync(TestContext.Current.CancellationToken))
        {
            using (batch) (rows, rejected, end) = (rows + batch.Rows.Length, rejected + batch.Rejected, batch.End);
        }
        return (rows, rejected, end);
    }

    [Theory]
    [InlineData("", 0, 0)]
    [InlineData(Good, 1, 0)]
    [InlineData(Good + "\n", 1, 0)]
    [InlineData("\uFEFFspecies,latitude,longitude,seen_at\r\n" + Good + "\r\n\r\n", 1, 0)]
    [InlineData(Good + "\n" + Good + "\n" + Good + "\n" + Good, 4, 0)]
    [InlineData("Pikachu,NaN,1,2026-12-22T08:00:00Z\nPikachu,1,181,2026-12-22T08:00:00Z\nPikachu,1,1,2026-02-30T08:00:00Z\nPikachu,1,1,2026-12-22T08:00:00Z,x", 0, 4)]
    public async Task Reads_lines_of_all_shapes(string text, int rows, int rejected) =>
        (await Read(text)).ShouldBe((rows, rejected, Encoding.UTF8.GetByteCount(text)));

    [Fact]
    public async Task A_line_longer_than_the_buffer_is_one_bad_row_and_the_next_is_fine()
    {
        var text = Good + "\n" + new string('x', 100_000) + "\n" + Good;

        (await Read(text)).ShouldBe((2, 1, text.Length));
    }

    [Fact]
    public async Task Continues_from_a_position() => (await Read(Good + "\n" + Good + "\n", from: Good.Length + 1)).Rows.ShouldBe(1);

    [Fact]
    public void Parsing_a_line_allocates_nothing()
    {
        var line = Encoding.UTF8.GetBytes(Good);
        var parsed = Parser.TryParse(line, out _) ? 1 : 0;
        var before = GC.GetAllocatedBytesForCurrentThread();

        for (var i = 0; i < 1000; i++) parsed += Parser.TryParse(line, out _) ? 1 : 0;

        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        parsed.ShouldBe(1001);
        allocated.ShouldBe(0, "it runs for each of millions of lines");
    }

    [Fact]
    public void Parses_the_values()
    {
        Parser.TryParse("farfetch'd,1.5,-2.5,2026-12-22T08:00:01Z"u8, out var sighting).ShouldBeTrue();
        sighting.ShouldBe(new Sighting(83, 1.5, -2.5, new DateTime(2026, 12, 22, 8, 0, 1, DateTimeKind.Utc)));
    }
}
