using MemoryPack.Formatters;
using MemoryPack.Internal;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

// Array and Array-like type formatters
// T[]
// T[] where T: unmnaged
// Memory
// ReadOnlyMemory
// ArraySegment
// ReadOnlySequence

namespace MemoryPack
{
    public static partial class MemoryPackFormatterProvider
    {
        static readonly Dictionary<Type, Type> ArrayLikeFormatters = new Dictionary<Type, Type>(4)
        {
            // If T[], choose UnmanagedArrayFormatter or DangerousUnmanagedTypeArrayFormatter or ArrayFormatter
            { typeof(ArraySegment<>), typeof(ArraySegmentFormatter<>) },
            { typeof(Memory<>), typeof(MemoryFormatter<>) },
            { typeof(ReadOnlyMemory<>), typeof(ReadOnlyMemoryFormatter<>) },
            { typeof(ReadOnlySequence<>), typeof(ReadOnlySequenceFormatter<>) },
        };
    }
}

namespace MemoryPack.Formatters
{
    [Preserve]
    public sealed class UnmanagedArrayFormatter<T> : MemoryPackFormatter<T[]>
            where T : unmanaged
    {
        [Preserve]
        #if NETSTANDARD2_1
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref T[]? value)
        #else
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T[]? value)
        #endif
        {
            writer.WriteUnmanagedArray(value);
        }

        [Preserve]
        #if NETSTANDARD2_1
        public override void Deserialize(ref MemoryPackReader reader, ref T[]? value)
        #else
        public override void Deserialize(ref MemoryPackReader reader, scoped ref T[]? value)
        #endif
        {
            reader.ReadUnmanagedArray<T>(ref value);
        }
    }

    [Preserve]
    public sealed class DangerousUnmanagedArrayFormatter<T> : MemoryPackFormatter<T[]>
    {
        [Preserve]
        #if NETSTANDARD2_1
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref T[]? value)
        #else
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T[]? value)
        #endif
        {
            writer.DangerousWriteUnmanagedArray(value);
        }

        [Preserve]
        #if NETSTANDARD2_1
        public override void Deserialize(ref MemoryPackReader reader, ref T[]? value)
        #else
        public override void Deserialize(ref MemoryPackReader reader, scoped ref T[]? value)
        #endif
        {
            reader.DangerousReadUnmanagedArray<T>(ref value);
        }
    }

    [Preserve]
    public sealed class ArrayFormatter<T> : MemoryPackFormatter<T?[]>
    {
        [Preserve]
        #if NETSTANDARD2_1
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref T?[]? value)
        #else
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T?[]? value)
        #endif
        {
            writer.WriteArray(value);
        }

        [Preserve]
        #if NETSTANDARD2_1
        public override void Deserialize(ref MemoryPackReader reader, ref T?[]? value)
        #else
        public override void Deserialize(ref MemoryPackReader reader, scoped ref T?[]? value)
        #endif
        {
            reader.ReadArray(ref value);
        }
    }

    [Preserve]
    public sealed class ArraySegmentFormatter<T> : MemoryPackFormatter<ArraySegment<T?>>
    {
        [Preserve]
        #if NETSTANDARD2_1
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ArraySegment<T?> value)
        #else
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ArraySegment<T?> value)
        #endif
        {
            writer.WriteSpan(value.AsMemory().Span);
        }

        [Preserve]
        #if NETSTANDARD2_1
        public override void Deserialize(ref MemoryPackReader reader, ref ArraySegment<T?> value)
        #else
        public override void Deserialize(ref MemoryPackReader reader, scoped ref ArraySegment<T?> value)
        #endif
        {
            var array = reader.ReadArray<T>();
            value = (array == null) ? default : (ArraySegment<T?>)array;
        }
    }

    [Preserve]
    public sealed class MemoryFormatter<T> : MemoryPackFormatter<Memory<T?>>
    {
        [Preserve]
        #if NETSTANDARD2_1
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Memory<T?> value)
        #else
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref Memory<T?> value)
        #endif
        {
            writer.WriteSpan(value.Span);
        }

        [Preserve]
        #if NETSTANDARD2_1
        public override void Deserialize(ref MemoryPackReader reader, ref Memory<T?> value)
        #else
        public override void Deserialize(ref MemoryPackReader reader, scoped ref Memory<T?> value)
        #endif
        {
            value = reader.ReadArray<T>();
        }
    }

    [Preserve]
    public sealed class ReadOnlyMemoryFormatter<T> : MemoryPackFormatter<ReadOnlyMemory<T?>>
    {
        [Preserve]
        #if NETSTANDARD2_1
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ReadOnlyMemory<T?> value)
        #else
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ReadOnlyMemory<T?> value)
        #endif
        {
            writer.WriteSpan(value.Span);
        }

        [Preserve]
        #if NETSTANDARD2_1
        public override void Deserialize(ref MemoryPackReader reader, ref ReadOnlyMemory<T?> value)
        #else
        public override void Deserialize(ref MemoryPackReader reader, scoped ref ReadOnlyMemory<T?> value)
        #endif
        {
            value = reader.ReadArray<T>();
        }
    }

    [Preserve]
    public sealed class ReadOnlySequenceFormatter<T> : MemoryPackFormatter<ReadOnlySequence<T?>>
    {
        [Preserve]
        #if NETSTANDARD2_1
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ReadOnlySequence<T?> value)
        #else
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ReadOnlySequence<T?> value)
        #endif
        {
            if (value.IsSingleSegment)
            {
                writer.WriteSpan(value.FirstSpan);
                return;
            }

            writer.WriteCollectionHeader(checked((int)value.Length));
            foreach (var memory in value)
            {
                writer.WriteSpanWithoutLengthHeader(memory.Span);
            }
        }

        [Preserve]
        #if NETSTANDARD2_1
        public override void Deserialize(ref MemoryPackReader reader, ref ReadOnlySequence<T?> value)
        #else
        public override void Deserialize(ref MemoryPackReader reader, scoped ref ReadOnlySequence<T?> value)
        #endif
        {
            var array = reader.ReadArray<T>();
            value = (array == null) ? default : new ReadOnlySequence<T?>(array);
        }
    }

    [Preserve]
    public sealed class MemoryPoolFormatter<T> : MemoryPackFormatter<Memory<T?>>
    {
        [Preserve]
        #if NETSTANDARD2_1
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Memory<T?> value)
        #else
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref Memory<T?> value)
        #endif
        {
            writer.WriteSpan(value.Span);
        }

        [Preserve]
        #if NETSTANDARD2_1
        public override void Deserialize(ref MemoryPackReader reader, ref Memory<T?> value)
        #else
        public override void Deserialize(ref MemoryPackReader reader, scoped ref Memory<T?> value)
        #endif
        {
            if (!reader.TryReadCollectionHeader(out var length))
            {
                value = null;
                return;
            }

            if (length == 0)
            {
                value = Memory<T?>.Empty;
                return;
            }

            var memory = ArrayPool<T?>.Shared.Rent(length).AsMemory(0, length);
            var span = memory.Span;
            reader.ReadSpanWithoutReadLengthHeader(length, ref span);
            value = memory;
        }
    }

    [Preserve]
    public sealed class ReadOnlyMemoryPoolFormatter<T> : MemoryPackFormatter<ReadOnlyMemory<T?>>
    {
        [Preserve]
        #if NETSTANDARD2_1
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ReadOnlyMemory<T?> value)
        #else
        public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ReadOnlyMemory<T?> value)
        #endif
        {
            writer.WriteSpan(value.Span);
        }

        [Preserve]
        #if NETSTANDARD2_1
        public override void Deserialize(ref MemoryPackReader reader, ref ReadOnlyMemory<T?> value)
        #else
        public override void Deserialize(ref MemoryPackReader reader, scoped ref ReadOnlyMemory<T?> value)
        #endif
        {
            if (!reader.TryReadCollectionHeader(out var length))
            {
                value = null;
                return;
            }

            if (length == 0)
            {
                value = Memory<T?>.Empty;
                return;
            }

            var memory = ArrayPool<T?>.Shared.Rent(length).AsMemory(0, length);
            var span = memory.Span;
            reader.ReadSpanWithoutReadLengthHeader(length, ref span);
            value = memory;
        }
    }
}
