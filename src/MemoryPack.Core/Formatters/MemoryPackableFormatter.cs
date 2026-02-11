using MemoryPack.Internal;
using System.Runtime.CompilerServices;

namespace MemoryPack.Formatters;

#if NET7_0_OR_GREATER

[Preserve]
public sealed class MemoryPackableFormatter<T> : MemoryPackFormatter<T>
    where T : IMemoryPackable<T>
{
    [Preserve]
    #if NETSTANDARD2_1
    public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref T? value)
    #else
    public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T? value)
    #endif
    {
        T.Serialize(ref writer, ref Unsafe.AsRef(in value));
    }

    [Preserve]
    #if NETSTANDARD2_1
    public override void Deserialize(ref MemoryPackReader reader, ref T? value)
    #else
    public override void Deserialize(ref MemoryPackReader reader, scoped ref T? value)
    #endif
    {
        T.Deserialize(ref reader, ref value);
    }
}

#endif
