using System.Globalization;
using MemoryPack.Internal;

namespace MemoryPack.Formatters;

[Preserve]
public sealed class CultureInfoFormatter : MemoryPackFormatter<CultureInfo>
{
    // treat as a string(Name).

    [Preserve]
    #if NETSTANDARD2_1
    public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultureInfo? value)
    #else
    public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref CultureInfo? value)
    #endif
    {
        writer.WriteString(value?.Name);
    }

    [Preserve]
    #if NETSTANDARD2_1
    public override void Deserialize(ref MemoryPackReader reader, ref CultureInfo? value)
    #else
    public override void Deserialize(ref MemoryPackReader reader, scoped ref CultureInfo? value)
    #endif
    {
        var str = reader.ReadString();
        if (str == null)
        {
            value = null;
        }
        else
        {
            value = CultureInfo.GetCultureInfo(str);
        }
    }
}