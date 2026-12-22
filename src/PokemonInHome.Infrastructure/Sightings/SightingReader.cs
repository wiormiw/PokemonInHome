using System.Buffers;
using System.Threading.Channels;

namespace PokemonInHome.Infrastructure.Sightings;

/// <summary>Cuts a file into lines and the lines into batches. It holds one buffer, not the file.</summary>
internal static class SightingReader
{
    private const int DefaultBufferSize = 1 << 20;

    /// <summary>Writes the batches and closes the channel. The receiver disposes each batch. The last one can be empty.
    /// It starts at the byte <paramref name="from"/>, which must be the start of a line.</summary>
    public static async Task ReadAsync(
        Stream file, long from, SightingParser parser, int batchSize, ChannelWriter<SightingBatch> output,
        CancellationToken cancellationToken, int bufferSize = DefaultBufferSize)
    {
        var buffer = ArrayPool<byte>.Shared.Rent(bufferSize);
        var batch = new SightingBatch(batchSize);
        Exception? failure = null;
        try
        {
            file.Position = from;
            var position = from;
            var filled = 0;
            var skipping = false;
            while (true)
            {
                var read = await file.ReadAsync(buffer.AsMemory(filled), cancellationToken);
                filled += read;
                var start = 0;
                while (start < filled)
                {
                    var newline = buffer.AsSpan(start, filled - start).IndexOf((byte)'\n');
                    if (newline < 0 && read > 0) break;

                    var length = newline < 0 ? filled - start : newline;
                    if (skipping) skipping = false;
                    else Take(buffer.AsSpan(start, length), isFirst: position == 0);
                    start += newline < 0 ? length : length + 1;
                    position += newline < 0 ? length : length + 1;
                    if (!batch.IsFull) continue;

                    batch.End = position;
                    await output.WriteAsync(batch, cancellationToken);
                    batch = new SightingBatch(batchSize);
                }
                if (read == 0) break;

                if (start == 0 && filled == buffer.Length)
                {
                    // One line is longer than the buffer. It is one bad row: drop it until its end.
                    if (!skipping) batch.Reject();
                    skipping = true;
                    position += filled;
                    filled = 0;
                }
                else
                {
                    buffer.AsSpan(start, filled - start).CopyTo(buffer);
                    filled -= start;
                }
            }
            (batch.End, batch.IsLast) = (position, true);
            await output.WriteAsync(batch, cancellationToken);
            batch = null;
        }
        catch (Exception exception)
        {
            failure = exception;
        }
        finally
        {
            batch?.Dispose();
            ArrayPool<byte>.Shared.Return(buffer);
            output.Complete(failure);
        }

        void Take(ReadOnlySpan<byte> line, bool isFirst)
        {
            if (line is [.., (byte)'\r']) line = line[..^1];
            if (isFirst)
            {
                if (line.StartsWith("\uFEFF"u8)) line = line["\uFEFF"u8.Length..];
                if (line.StartsWith("species,"u8)) return;
            }
            if (line.IsEmpty) return;
            if (parser.TryParse(line, out var sighting)) batch.Add(sighting);
            else batch.Reject();
        }
    }
}
