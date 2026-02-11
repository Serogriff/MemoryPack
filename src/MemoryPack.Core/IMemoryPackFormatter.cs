using MemoryPack.Internal;
using System.Buffers;

namespace MemoryPack;

[Preserve]
public interface IMemoryPackFormatter
{
    [Preserve]
    #if NETSTANDARD2_1
    void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref object? value)
    #else
    void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref object? value)
    #endif
#if NET7_0_OR_GREATER
        where TBufferWriter : IBufferWriter<byte>;
#else
        where TBufferWriter : class, IBufferWriter<byte>;
#endif
    [Preserve]
    #if NETSTANDARD2_1
    void Deserialize(ref MemoryPackReader reader, ref object? value);
    #else
    void Deserialize(ref MemoryPackReader reader, scoped ref object? value);
    #endif
}

[Preserve]
public interface IMemoryPackFormatter<T>
{
    [Preserve]
    #if NETSTANDARD2_1
    void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref T? value)
    #else
    void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T? value)
    #endif
#if NET7_0_OR_GREATER
        where TBufferWriter : IBufferWriter<byte>;
#else
        where TBufferWriter : class, IBufferWriter<byte>;
#endif
    [Preserve]
    #if NETSTANDARD2_1
    void Deserialize(ref MemoryPackReader reader, ref T? value);
    #else
    void Deserialize(ref MemoryPackReader reader, scoped ref T? value);
    #endif
}

[Preserve]
public abstract class MemoryPackFormatter<T> : IMemoryPackFormatter<T>, IMemoryPackFormatter
{
    [Preserve]
    #if NETSTANDARD2_1
    public abstract void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref T? value)
    #else
    public abstract void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T? value)
    #endif
#if NET7_0_OR_GREATER
        where TBufferWriter : IBufferWriter<byte>;
#else
        where TBufferWriter : class, IBufferWriter<byte>;
#endif
    [Preserve]
    #if NETSTANDARD2_1
    public abstract void Deserialize(ref MemoryPackReader reader, ref T? value);
    #else
    public abstract void Deserialize(ref MemoryPackReader reader, scoped ref T? value);
    #endif

    [Preserve]
    #if NETSTANDARD2_1
    void IMemoryPackFormatter.Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref object? value)
    #else
    void IMemoryPackFormatter.Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref object? value)
    #endif
    {
        var v = (value == null)
            ? default(T?)
            : (T?)value;
        Serialize(ref writer, ref v);
    }

    [Preserve]
    #if NETSTANDARD2_1
    void IMemoryPackFormatter.Deserialize(ref MemoryPackReader reader, ref object? value)
    #else
    void IMemoryPackFormatter.Deserialize(ref MemoryPackReader reader, scoped ref object? value)
    #endif
    {
        var v = (value == null)
            ? default(T?)
            : (T?)value;
        Deserialize(ref reader, ref v);
        value = v;
    }
}
