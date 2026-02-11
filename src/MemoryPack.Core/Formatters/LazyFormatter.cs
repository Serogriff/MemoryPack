using MemoryPack.Internal;

namespace MemoryPack.Formatters;

[Preserve]
public sealed class LazyFormatter<T> : MemoryPackFormatter<Lazy<T?>>
{
    [Preserve]
    #if NETSTANDARD2_1
    public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Lazy<T?>? value)
    #else
    public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref Lazy<T?>? value)
    #endif
    {
        if (value == null)
        {
            writer.WriteNullObjectHeader();
            return;
        }

        writer.WriteObjectHeader(1);
        writer.WriteValue(value.Value);
    }

    [Preserve]
    #if NETSTANDARD2_1
    public override void Deserialize(ref MemoryPackReader reader, ref Lazy<T?>? value)
    #else
    public override void Deserialize(ref MemoryPackReader reader, scoped ref Lazy<T?>? value)
    #endif
    {
        if (!reader.TryReadObjectHeader(out var count))
        {
            value = null;
            return;
        }

        if (count != 1) MemoryPackSerializationException.ThrowInvalidPropertyCount(1, count);

        var v = reader.ReadValue<T>();
        value = new Lazy<T?>(v);
    }
}
