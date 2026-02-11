using MemoryPack.Internal;
using System.Buffers;

namespace MemoryPack.Formatters;

[Preserve]
public sealed class TimeZoneInfoFormatter : MemoryPackFormatter<TimeZoneInfo>
{
    [Preserve]
    #if NETSTANDARD2_1
    public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TimeZoneInfo? value)
    #else
    public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref TimeZoneInfo? value)
    #endif
    {
        writer.WriteString(value?.ToSerializedString());
    }

    [Preserve]
    #if NETSTANDARD2_1
    public override void Deserialize(ref MemoryPackReader reader, ref TimeZoneInfo? value)
    #else
    public override void Deserialize(ref MemoryPackReader reader, scoped ref TimeZoneInfo? value)
    #endif
    {
        var source = reader.ReadString();
        if (source == null)
        {
            value = null;
            return;
        }

        value = TimeZoneInfo.FromSerializedString(source);
    }
}
