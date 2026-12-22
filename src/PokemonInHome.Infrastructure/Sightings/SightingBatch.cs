using System.Buffers;

namespace PokemonInHome.Infrastructure.Sightings;

/// <summary>The rows of one transaction, in an array from the pool. Dispose gives the array back.</summary>
internal sealed class SightingBatch(int capacity) : IDisposable
{
    private readonly Sighting[] _rows = ArrayPool<Sighting>.Shared.Rent(capacity);
    private int _count;

    public ReadOnlyMemory<Sighting> Rows => _rows.AsMemory(0, _count);

    public int Rejected { get; private set; }

    /// <summary>The byte after the last line of the batch.</summary>
    public long End { get; set; }

    public bool IsLast { get; set; }

    /// <summary>Bad lines count too, so a file with only bad lines also saves its progress.</summary>
    public bool IsFull => _count + Rejected >= capacity;

    public void Add(Sighting row) => _rows[_count++] = row;

    public void Reject() => Rejected++;

    public void Dispose() => ArrayPool<Sighting>.Shared.Return(_rows);
}
