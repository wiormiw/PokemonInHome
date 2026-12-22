using System.Buffers.Binary;

namespace PokemonInHome.Domain.Encounters;

public readonly record struct EncounterId(Guid Value)
{
    public static EncounterId New() => new(Guid.CreateVersion7());

    /// <summary>From 0 to 1, out of the random end of the number. It is one roll for each meeting, so asking again changes nothing.</summary>
    public double Luck => BinaryPrimitives.ReadUInt32BigEndian(Value.ToByteArray(bigEndian: true).AsSpan(12)) / (uint.MaxValue + 1.0);

    public override string ToString() => Value.ToString();
}
