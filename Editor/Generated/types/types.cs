// Copyright Epic Games, Inc. All Rights Reserved.

namespace LoreVcs.Types
{

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using LoreVcs.Types.Enums;
using LoreVcs.Types.Events;

public delegate void LoreCallback(LoreEventFFI loreEvent, ulong userContext);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal unsafe delegate void LoreInternalCallback(_LoreEvent* loreEvent, ulong userContext);

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreHash : IDisposable
{
    private const int dataSize = 32;
    private fixed byte data[dataSize];

    public LoreHash(byte[] input)
    {
        if (input == null)
        {
            Console.WriteLine("Input is null. Returning default.");
            return;
        }

        fixed (byte* src = input)
        fixed (byte* dst = data)
        {
            if (input.Length > dataSize)
            {
                Console.WriteLine("Input length bigger than expected. Truncating.");
                Buffer.MemoryCopy(src, dst, dataSize, dataSize);
                return;
            }

            if (input.Length < dataSize)
            {
                Console.WriteLine("Input length smaller than expected. Padding with default.");
            }
            Buffer.MemoryCopy(src, dst, dataSize, input.Length);
        }
    }

    public static implicit operator LoreHash(byte[] input)
    {
        return new LoreHash(input);
    }

    public byte[] Data
    {
        get
        {
            fixed (byte* buffer = data)
            {
                var buffer_view = new ReadOnlySpan<byte>(buffer, dataSize);
                return buffer_view.ToArray();
            }
        }
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreHashArray : IDisposable
{
    public LoreHash parent0;
    private LoreHash parent1;

    public LoreHash this[int index]
    {
        get
        {
            if (index == 0)
                return parent0;
            if (index == 1)
                return parent1;
            throw new IndexOutOfRangeException();
        }
        set
        {
            if (index == 0)
            {
                parent0 = value;
                return;
            }
            if (index == 1)
            {
                parent1 = value;
                return;
            }
            throw new IndexOutOfRangeException();
        }
    }

    public LoreHashArray(byte[][] input)
    {
        if (input != null && input.Length > 0)
            this[0] = new LoreHash(input[0]);
        if (input != null && input.Length > 1)
            this[1] = new LoreHash(input[1]);
    }

    public static implicit operator LoreHashArray(byte[][] input)
    {
        return new LoreHashArray(input);
    }

    public static byte[][] ToNative(LoreHashArray input)
    {
        var parent = new byte[2][];
        parent[0] = input[0].Data;
        parent[1] = input[1].Data;
        return parent;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreContext : IDisposable
{
    public const int dataSize = 16;
    public fixed byte data[dataSize];

    public LoreContext(byte[] input)
    {
        if (input == null)
        {
            Console.WriteLine("Input is null. Returning default.");
            return;
        }

        fixed (byte* src = input)
        fixed (byte* dst = data)
        {
            if (input.Length > dataSize)
            {
                Console.WriteLine("Input length bigger than expected. Truncating.");
                Buffer.MemoryCopy(src, dst, dataSize, dataSize);
                return;
            }

            if (input.Length < dataSize)
            {
                Console.WriteLine("Input length smaller than expected. Padding with default.");
            }
            Buffer.MemoryCopy(src, dst, dataSize, input.Length);
        }
    }

    public static implicit operator LoreContext(byte[] input)
    {
        return new LoreContext(input);
    }

    public byte[] Data
    {
        get
        {
            fixed (byte* buffer = data)
            {
                var buffer_view = new ReadOnlySpan<byte>(buffer, dataSize);
                return buffer_view.ToArray();
            }
        }
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LorePartition : IDisposable
{
    public const int dataSize = 16;
    public fixed byte data[dataSize];

    public LorePartition(byte[] input)
    {
        if (input == null)
        {
            Console.WriteLine("Input is null. Returning default.");
            return;
        }

        fixed (byte* src = input)
        fixed (byte* dst = data)
        {
            if (input.Length > dataSize)
            {
                Console.WriteLine("Input length bigger than expected. Truncating.");
                Buffer.MemoryCopy(src, dst, dataSize, dataSize);
                return;
            }

            if (input.Length < dataSize)
            {
                Console.WriteLine("Input length smaller than expected. Padding with default.");
            }
            Buffer.MemoryCopy(src, dst, dataSize, input.Length);
        }
    }

    public static implicit operator LorePartition(byte[] input)
    {
        return new LorePartition(input);
    }

    public byte[] Data
    {
        get
        {
            fixed (byte* buffer = data)
            {
                var buffer_view = new ReadOnlySpan<byte>(buffer, dataSize);
                return buffer_view.ToArray();
            }
        }
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchId : IDisposable
{
    public const int dataSize = 16;
    public fixed byte data[dataSize];

    public LoreBranchId(byte[] input)
    {
        if (input == null)
        {
            Console.WriteLine("Input is null. Returning default.");
            return;
        }

        fixed (byte* src = input)
        fixed (byte* dst = data)
        {
            if (input.Length > dataSize)
            {
                Console.WriteLine("Input length bigger than expected. Truncating.");
                Buffer.MemoryCopy(src, dst, dataSize, dataSize);
                return;
            }

            if (input.Length < dataSize)
            {
                Console.WriteLine("Input length smaller than expected. Padding with default.");
            }
            Buffer.MemoryCopy(src, dst, dataSize, input.Length);
        }
    }

    public static implicit operator LoreBranchId(byte[] input)
    {
        return new LoreBranchId(input);
    }

    public byte[] Data
    {
        get
        {
            fixed (byte* buffer = data)
            {
                var buffer_view = new ReadOnlySpan<byte>(buffer, dataSize);
                return buffer_view.ToArray();
            }
        }
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryId : IDisposable
{
    public const int dataSize = 16;
    public fixed byte data[dataSize];

    public LoreRepositoryId(byte[] input)
    {
        if (input == null)
        {
            Console.WriteLine("Input is null. Returning default.");
            return;
        }

        fixed (byte* src = input)
        fixed (byte* dst = data)
        {
            if (input.Length > dataSize)
            {
                Console.WriteLine("Input length bigger than expected. Truncating.");
                Buffer.MemoryCopy(src, dst, dataSize, dataSize);
                return;
            }

            if (input.Length < dataSize)
            {
                Console.WriteLine("Input length smaller than expected. Padding with default.");
            }
            Buffer.MemoryCopy(src, dst, dataSize, input.Length);
        }
    }

    public static implicit operator LoreRepositoryId(byte[] input)
    {
        return new LoreRepositoryId(input);
    }

    public byte[] Data
    {
        get
        {
            fixed (byte* buffer = data)
            {
                var buffer_view = new ReadOnlySpan<byte>(buffer, dataSize);
                return buffer_view.ToArray();
            }
        }
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreInstanceId : IDisposable
{
    public const int dataSize = 16;
    public fixed byte data[dataSize];

    public LoreInstanceId(byte[] input)
    {
        if (input == null)
        {
            Console.WriteLine("Input is null. Returning default.");
            return;
        }

        fixed (byte* src = input)
        fixed (byte* dst = data)
        {
            if (input.Length > dataSize)
            {
                Console.WriteLine("Input length bigger than expected. Truncating.");
                Buffer.MemoryCopy(src, dst, dataSize, dataSize);
                return;
            }

            if (input.Length < dataSize)
            {
                Console.WriteLine("Input length smaller than expected. Padding with default.");
            }
            Buffer.MemoryCopy(src, dst, dataSize, input.Length);
        }
    }

    public static implicit operator LoreInstanceId(byte[] input)
    {
        return new LoreInstanceId(input);
    }

    public byte[] Data
    {
        get
        {
            fixed (byte* buffer = data)
            {
                var buffer_view = new ReadOnlySpan<byte>(buffer, dataSize);
                return buffer_view.ToArray();
            }
        }
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreString : IDisposable
{
    IntPtr string_;
    nuint length;

    public LoreString(string input)
    {
        input = input ?? string.Empty;
        byte[] input_encoded = Encoding.UTF8.GetBytes(input);
        string_ = Marshal.AllocHGlobal(input_encoded.Length);
        Marshal.Copy(input_encoded, 0, string_, input_encoded.Length);
        length = (nuint)input_encoded.Length;
    }

    public static implicit operator LoreString(string input)
    {
        return new LoreString(input);
    }

    public static string ToNative(LoreString input)
    {
        if (input.string_ == IntPtr.Zero)
            return string.Empty;
        if (input.length == 0)
            return string.Empty;

        var buffer_view = new ReadOnlySpan<byte>((void*)input.string_, (int)input.length);
        return Encoding.UTF8.GetString(buffer_view);
    }

    public void Dispose()
    {
        if (string_ != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(string_);
            string_ = IntPtr.Zero;
            length = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBinary : IDisposable
{
    IntPtr payload;
    nuint length;

    public LoreBinary(byte[] input)
    {
        input = input ?? Array.Empty<byte>();
        payload = Marshal.AllocHGlobal(input.Length);
        Marshal.Copy(input, 0, payload, input.Length);
        length = (nuint)input.Length;
    }

    public static byte[] ToNative(LoreBinary input)
    {
        if (input.payload == IntPtr.Zero)
            return Array.Empty<byte>();
        if (input.length == 0)
            return Array.Empty<byte>();

        var buffer_view = new ReadOnlySpan<byte>((void*)input.payload, (int)input.length);
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (payload != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(payload);
            payload = IntPtr.Zero;
            length = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStore : IDisposable
{
    private ulong handle_id;

    public LoreStore(ulong input)
    {
        handle_id = input;
    }

    public static implicit operator LoreStore(ulong input)
    {
        return new LoreStore(input);
    }

    public ulong HandleId
    {
        get => handle_id;
    }

    public static readonly LoreStore Invalid = default;

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBytes : IDisposable
{
    IntPtr ptr;
    nuint len;

    public LoreBytes(byte[] input)
    {
        input = input ?? Array.Empty<byte>();
        ptr = Marshal.AllocHGlobal(input.Length);
        Marshal.Copy(input, 0, ptr, input.Length);
        len = (nuint)input.Length;
    }

    public static implicit operator LoreBytes(byte[] input)
    {
        return new LoreBytes(input);
    }

    public static byte[] ToNative(LoreBytes input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<byte>();
        if (input.len == 0)
            return Array.Empty<byte>();

        var buffer_view = new ReadOnlySpan<byte>((void*)input.ptr, (int)input.len);
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            len = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreTraceLocationArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreTraceLocationArray(LoreTraceLocation[] input)
    {
        input = input ?? Array.Empty<LoreTraceLocation>();
        nint element_size = Marshal.SizeOf<LoreTraceLocation>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreTraceLocation>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreTraceLocationArray(LoreTraceLocation[] input)
    {
        return new LoreTraceLocationArray(input);
    }

    public static LoreTraceLocation[] ToNative(LoreTraceLocationArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreTraceLocation>();
        if (input.count == 0)
            return Array.Empty<LoreTraceLocation>();

        var buffer_view = new ReadOnlySpan<LoreTraceLocation>((void*)input.ptr, (int)input.count);
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreTraceLocation>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreInstanceIdArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreInstanceIdArray(byte[][] input)
    {
        input = input ?? Array.Empty<byte[]>();
        nint element_size = Marshal.SizeOf<LoreInstanceId>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreInstanceId>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = new LoreInstanceId(input[i]);
        count = (nuint)input.Length;
    }

    public static implicit operator LoreInstanceIdArray(byte[][] input)
    {
        return new LoreInstanceIdArray(input);
    }

    public static byte[][] ToNative(LoreInstanceIdArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<byte[]>();
        if (input.count == 0)
            return Array.Empty<byte[]>();

        var buffer_view = new ReadOnlySpan<LoreInstanceId>((void*)input.ptr, (int)input.count);
        var result = new byte[buffer_view.Length][];
        for (int i = 0; i < buffer_view.Length; ++i)
            result[i] = buffer_view[i].Data;
        return result;
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreInstanceId>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStringArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStringArray(string[] input)
    {
        input = input ?? Array.Empty<string>();
        nint element_size = Marshal.SizeOf<LoreString>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreString>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = new LoreString(input[i]);
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStringArray(string[] input)
    {
        return new LoreStringArray(input);
    }

    public static string[] ToNative(LoreStringArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<string>();
        if (input.count == 0)
            return Array.Empty<string>();

        var buffer_view = new ReadOnlySpan<LoreString>((void*)input.ptr, (int)input.count);
        var result = new string[buffer_view.Length];
        for (int i = 0; i < buffer_view.Length; ++i)
            result[i] = LoreString.ToNative(buffer_view[i]);
        return result;
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreString>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchPointArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreBranchPointArray(LoreBranchPoint[] input)
    {
        input = input ?? Array.Empty<LoreBranchPoint>();
        nint element_size = Marshal.SizeOf<LoreBranchPoint>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreBranchPoint>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreBranchPointArray(LoreBranchPoint[] input)
    {
        return new LoreBranchPointArray(input);
    }

    public static LoreBranchPoint[] ToNative(LoreBranchPointArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreBranchPoint>();
        if (input.count == 0)
            return Array.Empty<LoreBranchPoint>();

        var buffer_view = new ReadOnlySpan<LoreBranchPoint>((void*)input.ptr, (int)input.count);
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreBranchPoint>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreUint8Array : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreUint8Array(bool[] input)
    {
        input = input ?? Array.Empty<bool>();
        nint element_size = Marshal.SizeOf<byte>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<byte>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i] ? (byte)1 : (byte)0;
        count = (nuint)input.Length;
    }

    public static implicit operator LoreUint8Array(bool[] input)
    {
        return new LoreUint8Array(input);
    }

    public static bool[] ToNative(LoreUint8Array input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<bool>();
        if (input.count == 0)
            return Array.Empty<bool>();

        var buffer_view = new ReadOnlySpan<byte>((void*)input.ptr, (int)input.count);
        var result = new bool[buffer_view.Length];
        for (int i = 0; i < buffer_view.Length; ++i)
            result[i] = buffer_view[i] != 0;
        return result;
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreMetadataTypeArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreMetadataTypeArray(LoreMetadataType[] input)
    {
        input = input ?? Array.Empty<LoreMetadataType>();
        nint element_size = Marshal.SizeOf<uint>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreMetadataType>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreMetadataTypeArray(LoreMetadataType[] input)
    {
        return new LoreMetadataTypeArray(input);
    }

    public static LoreMetadataType[] ToNative(LoreMetadataTypeArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreMetadataType>();
        if (input.count == 0)
            return Array.Empty<LoreMetadataType>();

        var buffer_view = new ReadOnlySpan<LoreMetadataType>((void*)input.ptr, (int)input.count);
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreUint32Array : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreUint32Array(uint[] input)
    {
        input = input ?? Array.Empty<uint>();
        nint element_size = Marshal.SizeOf<uint>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<uint>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreUint32Array(uint[] input)
    {
        return new LoreUint32Array(input);
    }

    public static uint[] ToNative(LoreUint32Array input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<uint>();
        if (input.count == 0)
            return Array.Empty<uint>();

        var buffer_view = new ReadOnlySpan<uint>((void*)input.ptr, (int)input.count);
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStoragePutItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStoragePutItemArray(LoreStoragePutItem[] input)
    {
        input = input ?? Array.Empty<LoreStoragePutItem>();
        nint element_size = Marshal.SizeOf<LoreStoragePutItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStoragePutItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStoragePutItemArray(LoreStoragePutItem[] input)
    {
        return new LoreStoragePutItemArray(input);
    }

    public static LoreStoragePutItem[] ToNative(LoreStoragePutItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStoragePutItem>();
        if (input.count == 0)
            return Array.Empty<LoreStoragePutItem>();

        var buffer_view = new ReadOnlySpan<LoreStoragePutItem>((void*)input.ptr, (int)input.count);
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStoragePutItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageGetItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStorageGetItemArray(LoreStorageGetItem[] input)
    {
        input = input ?? Array.Empty<LoreStorageGetItem>();
        nint element_size = Marshal.SizeOf<LoreStorageGetItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStorageGetItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStorageGetItemArray(LoreStorageGetItem[] input)
    {
        return new LoreStorageGetItemArray(input);
    }

    public static LoreStorageGetItem[] ToNative(LoreStorageGetItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStorageGetItem>();
        if (input.count == 0)
            return Array.Empty<LoreStorageGetItem>();

        var buffer_view = new ReadOnlySpan<LoreStorageGetItem>((void*)input.ptr, (int)input.count);
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStorageGetItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageGetMetadataItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStorageGetMetadataItemArray(LoreStorageGetMetadataItem[] input)
    {
        input = input ?? Array.Empty<LoreStorageGetMetadataItem>();
        nint element_size = Marshal.SizeOf<LoreStorageGetMetadataItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStorageGetMetadataItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStorageGetMetadataItemArray(
        LoreStorageGetMetadataItem[] input
    )
    {
        return new LoreStorageGetMetadataItemArray(input);
    }

    public static LoreStorageGetMetadataItem[] ToNative(LoreStorageGetMetadataItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStorageGetMetadataItem>();
        if (input.count == 0)
            return Array.Empty<LoreStorageGetMetadataItem>();

        var buffer_view = new ReadOnlySpan<LoreStorageGetMetadataItem>(
            (void*)input.ptr,
            (int)input.count
        );
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStorageGetMetadataItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageObliterateItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStorageObliterateItemArray(LoreStorageObliterateItem[] input)
    {
        input = input ?? Array.Empty<LoreStorageObliterateItem>();
        nint element_size = Marshal.SizeOf<LoreStorageObliterateItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStorageObliterateItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStorageObliterateItemArray(
        LoreStorageObliterateItem[] input
    )
    {
        return new LoreStorageObliterateItemArray(input);
    }

    public static LoreStorageObliterateItem[] ToNative(LoreStorageObliterateItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStorageObliterateItem>();
        if (input.count == 0)
            return Array.Empty<LoreStorageObliterateItem>();

        var buffer_view = new ReadOnlySpan<LoreStorageObliterateItem>(
            (void*)input.ptr,
            (int)input.count
        );
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStorageObliterateItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableLoadItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStorageMutableLoadItemArray(LoreStorageMutableLoadItem[] input)
    {
        input = input ?? Array.Empty<LoreStorageMutableLoadItem>();
        nint element_size = Marshal.SizeOf<LoreStorageMutableLoadItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStorageMutableLoadItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStorageMutableLoadItemArray(
        LoreStorageMutableLoadItem[] input
    )
    {
        return new LoreStorageMutableLoadItemArray(input);
    }

    public static LoreStorageMutableLoadItem[] ToNative(LoreStorageMutableLoadItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStorageMutableLoadItem>();
        if (input.count == 0)
            return Array.Empty<LoreStorageMutableLoadItem>();

        var buffer_view = new ReadOnlySpan<LoreStorageMutableLoadItem>(
            (void*)input.ptr,
            (int)input.count
        );
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStorageMutableLoadItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableStoreItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStorageMutableStoreItemArray(LoreStorageMutableStoreItem[] input)
    {
        input = input ?? Array.Empty<LoreStorageMutableStoreItem>();
        nint element_size = Marshal.SizeOf<LoreStorageMutableStoreItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStorageMutableStoreItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStorageMutableStoreItemArray(
        LoreStorageMutableStoreItem[] input
    )
    {
        return new LoreStorageMutableStoreItemArray(input);
    }

    public static LoreStorageMutableStoreItem[] ToNative(LoreStorageMutableStoreItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStorageMutableStoreItem>();
        if (input.count == 0)
            return Array.Empty<LoreStorageMutableStoreItem>();

        var buffer_view = new ReadOnlySpan<LoreStorageMutableStoreItem>(
            (void*)input.ptr,
            (int)input.count
        );
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStorageMutableStoreItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableCompareAndSwapItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStorageMutableCompareAndSwapItemArray(LoreStorageMutableCompareAndSwapItem[] input)
    {
        input = input ?? Array.Empty<LoreStorageMutableCompareAndSwapItem>();
        nint element_size = Marshal.SizeOf<LoreStorageMutableCompareAndSwapItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStorageMutableCompareAndSwapItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStorageMutableCompareAndSwapItemArray(
        LoreStorageMutableCompareAndSwapItem[] input
    )
    {
        return new LoreStorageMutableCompareAndSwapItemArray(input);
    }

    public static LoreStorageMutableCompareAndSwapItem[] ToNative(
        LoreStorageMutableCompareAndSwapItemArray input
    )
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStorageMutableCompareAndSwapItem>();
        if (input.count == 0)
            return Array.Empty<LoreStorageMutableCompareAndSwapItem>();

        var buffer_view = new ReadOnlySpan<LoreStorageMutableCompareAndSwapItem>(
            (void*)input.ptr,
            (int)input.count
        );
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStorageMutableCompareAndSwapItem>(
                (void*)ptr,
                (int)count
            );
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableListItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStorageMutableListItemArray(LoreStorageMutableListItem[] input)
    {
        input = input ?? Array.Empty<LoreStorageMutableListItem>();
        nint element_size = Marshal.SizeOf<LoreStorageMutableListItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStorageMutableListItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStorageMutableListItemArray(
        LoreStorageMutableListItem[] input
    )
    {
        return new LoreStorageMutableListItemArray(input);
    }

    public static LoreStorageMutableListItem[] ToNative(LoreStorageMutableListItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStorageMutableListItem>();
        if (input.count == 0)
            return Array.Empty<LoreStorageMutableListItem>();

        var buffer_view = new ReadOnlySpan<LoreStorageMutableListItem>(
            (void*)input.ptr,
            (int)input.count
        );
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStorageMutableListItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageCopyItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStorageCopyItemArray(LoreStorageCopyItem[] input)
    {
        input = input ?? Array.Empty<LoreStorageCopyItem>();
        nint element_size = Marshal.SizeOf<LoreStorageCopyItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStorageCopyItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStorageCopyItemArray(LoreStorageCopyItem[] input)
    {
        return new LoreStorageCopyItemArray(input);
    }

    public static LoreStorageCopyItem[] ToNative(LoreStorageCopyItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStorageCopyItem>();
        if (input.count == 0)
            return Array.Empty<LoreStorageCopyItem>();

        var buffer_view = new ReadOnlySpan<LoreStorageCopyItem>((void*)input.ptr, (int)input.count);
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStorageCopyItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStoragePutFileItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStoragePutFileItemArray(LoreStoragePutFileItem[] input)
    {
        input = input ?? Array.Empty<LoreStoragePutFileItem>();
        nint element_size = Marshal.SizeOf<LoreStoragePutFileItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStoragePutFileItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStoragePutFileItemArray(LoreStoragePutFileItem[] input)
    {
        return new LoreStoragePutFileItemArray(input);
    }

    public static LoreStoragePutFileItem[] ToNative(LoreStoragePutFileItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStoragePutFileItem>();
        if (input.count == 0)
            return Array.Empty<LoreStoragePutFileItem>();

        var buffer_view = new ReadOnlySpan<LoreStoragePutFileItem>(
            (void*)input.ptr,
            (int)input.count
        );
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStoragePutFileItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageGetFileItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStorageGetFileItemArray(LoreStorageGetFileItem[] input)
    {
        input = input ?? Array.Empty<LoreStorageGetFileItem>();
        nint element_size = Marshal.SizeOf<LoreStorageGetFileItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStorageGetFileItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStorageGetFileItemArray(LoreStorageGetFileItem[] input)
    {
        return new LoreStorageGetFileItemArray(input);
    }

    public static LoreStorageGetFileItem[] ToNative(LoreStorageGetFileItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStorageGetFileItem>();
        if (input.count == 0)
            return Array.Empty<LoreStorageGetFileItem>();

        var buffer_view = new ReadOnlySpan<LoreStorageGetFileItem>(
            (void*)input.ptr,
            (int)input.count
        );
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStorageGetFileItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageUploadItemArray : IDisposable
{
    IntPtr ptr;
    nuint count;

    public LoreStorageUploadItemArray(LoreStorageUploadItem[] input)
    {
        input = input ?? Array.Empty<LoreStorageUploadItem>();
        nint element_size = Marshal.SizeOf<LoreStorageUploadItem>();
        ptr = Marshal.AllocHGlobal(element_size * input.Length);
        var buffer_view = new Span<LoreStorageUploadItem>((void*)ptr, input.Length);
        for (int i = 0; i < input.Length; ++i)
            buffer_view[i] = input[i];
        count = (nuint)input.Length;
    }

    public static implicit operator LoreStorageUploadItemArray(LoreStorageUploadItem[] input)
    {
        return new LoreStorageUploadItemArray(input);
    }

    public static LoreStorageUploadItem[] ToNative(LoreStorageUploadItemArray input)
    {
        if (input.ptr == IntPtr.Zero)
            return Array.Empty<LoreStorageUploadItem>();
        if (input.count == 0)
            return Array.Empty<LoreStorageUploadItem>();

        var buffer_view = new ReadOnlySpan<LoreStorageUploadItem>(
            (void*)input.ptr,
            (int)input.count
        );
        return buffer_view.ToArray();
    }

    public void Dispose()
    {
        if (ptr != IntPtr.Zero)
        {
            var buffer_view = new Span<LoreStorageUploadItem>((void*)ptr, (int)count);
            for (int i = 0; i < buffer_view.Length; ++i)
                buffer_view[i].Dispose();

            Marshal.FreeHGlobal(ptr);
            ptr = IntPtr.Zero;
            count = 0;
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
internal struct _LoreEventCallbackConfig
{
    public ulong userContext;
    public LoreInternalCallback func;
}

public class LoreEventCallbackConfig
{
    public ulong UserContext { get; set; }
    public LoreCallback Func { get; set; } = (LoreEventFFI loreEvent, ulong userContext) => { };
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreTraceLocation : IDisposable
{
    private LoreString file;

    private uint line;

    private uint column;

    private LoreString context;

    /**
    * <summary>
    * The source file path.
    * </summary>
    */
    public string File
    {
        set
        {
            file.Dispose();
            file = value;
        }
        get => LoreString.ToNative(file);
    }

    /**
    * <summary>
    * The line number in the source file.
    * </summary>
    */
    public uint Line
    {
        set => line = value;
        get => line;
    }

    /**
    * <summary>
    * The column number in the source file.
    * </summary>
    */
    public uint Column
    {
        set => column = value;
        get => column;
    }

    /**
    * <summary>
    * The context describing the operation at this location, or an empty
* string when the location has none.
    * </summary>
    */
    public string Context
    {
        set
        {
            context.Dispose();
            context = value;
        }
        get => LoreString.ToNative(context);
    }

    public LoreTraceLocation Clone() => this;

    public void Dispose()
    {
        file.Dispose();
        context.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreErrorDetail : IDisposable
{
    private int error_code;

    private LoreString message;

    private LoreTraceLocationArray trace_locations;

    /**
    * <summary>
    * The error's error code. `0` on success; `-1` for an internal error.
    * </summary>
    */
    public int ErrorCode
    {
        set => error_code = value;
        get => error_code;
    }

    /**
    * <summary>
    * The error message, taken from the error's `Display` output. Empty on
* success.
    * </summary>
    */
    public string Message
    {
        set
        {
            message.Dispose();
            message = value;
        }
        get => LoreString.ToNative(message);
    }

    /**
    * <summary>
    * The captured trace, one location per trace entry. Empty when
* `track-locations` is off or the error carries no trace.
    * </summary>
    */
    public LoreTraceLocation[] TraceLocations
    {
        set
        {
            trace_locations.Dispose();
            trace_locations = value;
        }
        get => LoreTraceLocationArray.ToNative(trace_locations);
    }

    public LoreErrorDetail Clone() => this;

    public void Dispose()
    {
        message.Dispose();
        trace_locations.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreAddress : IDisposable
{
    private LoreHash hash;

    private LoreContext context;

    /**
    * <summary>
    * Content hash.
    * </summary>
    */
    public LoreHash Hash
    {
        set => hash = value;
        get => hash;
    }

    /**
    * <summary>
    * Context identifier paired with the hash.
    * </summary>
    */
    public LoreContext Context
    {
        set => context = value;
        get => context;
    }

    public LoreAddress Clone() => this;

    public void Dispose()
    {
        hash.Dispose();
        context.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchPoint : IDisposable
{
    private LoreBranchId branch;

    private LoreHash revision;

    /**
    * <summary>
    * The branch.
    * </summary>
    */
    public LoreBranchId Branch
    {
        set => branch = value;
        get => branch;
    }

    /**
    * <summary>
    * The revision on the branch.
    * </summary>
    */
    public LoreHash Revision
    {
        set => revision = value;
        get => revision;
    }

    public LoreBranchPoint Clone() => this;

    public void Dispose()
    {
        branch.Dispose();
        revision.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchDiffNodeData : IDisposable
{
    private LoreFileAction action;

    private LoreString path;

    private byte automerged;

    /**
    * <summary>
    * File action applied to the node.
    * </summary>
    */
    public LoreFileAction Action
    {
        set => action = value;
        get => action;
    }

    /**
    * <summary>
    * Path of the node.
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Set when the change was merged automatically.
    * </summary>
    */
    public bool Automerged
    {
        set => automerged = Convert.ToByte(value);
        get => Convert.ToBoolean(automerged);
    }

    public LoreBranchDiffNodeData Clone() => this;

    public void Dispose()
    {
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchSwitchData : IDisposable
{
    private LoreBranchId id;

    private LoreString name;

    private LoreHash latest_local;

    private LoreHash latest_remote;

    private LoreHash revision;

    private LoreBranchLocation location;

    /**
    * <summary>
    * Branch identifier.
    * </summary>
    */
    public LoreBranchId Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Branch name.
    * </summary>
    */
    public string Name
    {
        set
        {
            name.Dispose();
            name = value;
        }
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * Latest revision known locally for the branch.
    * </summary>
    */
    public LoreHash LatestLocal
    {
        set => latest_local = value;
        get => latest_local;
    }

    /**
    * <summary>
    * Latest revision known on the remote for the branch.
    * </summary>
    */
    public LoreHash LatestRemote
    {
        set => latest_remote = value;
        get => latest_remote;
    }

    /**
    * <summary>
    * Revision the branch is switched to.
    * </summary>
    */
    public LoreHash Revision
    {
        set => revision = value;
        get => revision;
    }

    /**
    * <summary>
    * Where the branch exists: local, remote, or both.
    * </summary>
    */
    public LoreBranchLocation Location
    {
        set => location = value;
        get => location;
    }

    public LoreBranchSwitchData Clone() => this;

    public void Dispose()
    {
        id.Dispose();
        name.Dispose();
        latest_local.Dispose();
        latest_remote.Dispose();
        revision.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileResetCountData : IDisposable
{
    private ulong directory_reset_count;

    private ulong directory_delete_count;

    private ulong file_reset_count;

    private ulong file_delete_count;

    /**
    * <summary>
    * Number of directories that were reset.
    * </summary>
    */
    public ulong DirectoryResetCount
    {
        set => directory_reset_count = value;
        get => directory_reset_count;
    }

    /**
    * <summary>
    * Number of directories that were deleted.
    * </summary>
    */
    public ulong DirectoryDeleteCount
    {
        set => directory_delete_count = value;
        get => directory_delete_count;
    }

    /**
    * <summary>
    * Number of files that were reset.
    * </summary>
    */
    public ulong FileResetCount
    {
        set => file_reset_count = value;
        get => file_reset_count;
    }

    /**
    * <summary>
    * Number of files that were deleted.
    * </summary>
    */
    public ulong FileDeleteCount
    {
        set => file_delete_count = value;
        get => file_delete_count;
    }

    public LoreFileResetCountData Clone() => this;

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileStageCountData : IDisposable
{
    private ulong directory_modify_count;

    private ulong directory_add_count;

    private ulong directory_delete_count;

    private ulong directory_move_count;

    private ulong file_modify_count;

    private ulong file_add_count;

    private ulong file_delete_count;

    private ulong file_move_count;

    private ulong total_count;

    /**
    * <summary>
    * Number of directories staged as modified.
    * </summary>
    */
    public ulong DirectoryModifyCount
    {
        set => directory_modify_count = value;
        get => directory_modify_count;
    }

    /**
    * <summary>
    * Number of directories staged as added.
    * </summary>
    */
    public ulong DirectoryAddCount
    {
        set => directory_add_count = value;
        get => directory_add_count;
    }

    /**
    * <summary>
    * Number of directories staged as deleted.
    * </summary>
    */
    public ulong DirectoryDeleteCount
    {
        set => directory_delete_count = value;
        get => directory_delete_count;
    }

    /**
    * <summary>
    * Number of directories staged as moved.
    * </summary>
    */
    public ulong DirectoryMoveCount
    {
        set => directory_move_count = value;
        get => directory_move_count;
    }

    /**
    * <summary>
    * Number of files staged as modified.
    * </summary>
    */
    public ulong FileModifyCount
    {
        set => file_modify_count = value;
        get => file_modify_count;
    }

    /**
    * <summary>
    * Number of files staged as added.
    * </summary>
    */
    public ulong FileAddCount
    {
        set => file_add_count = value;
        get => file_add_count;
    }

    /**
    * <summary>
    * Number of files staged as deleted.
    * </summary>
    */
    public ulong FileDeleteCount
    {
        set => file_delete_count = value;
        get => file_delete_count;
    }

    /**
    * <summary>
    * Number of files staged as moved.
    * </summary>
    */
    public ulong FileMoveCount
    {
        set => file_move_count = value;
        get => file_move_count;
    }

    /**
    * <summary>
    * Total number of items processed.
    * </summary>
    */
    public ulong TotalCount
    {
        set => total_count = value;
        get => total_count;
    }

    public LoreFileStageCountData Clone() => this;

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileUnstageCountData : IDisposable
{
    private ulong directory_unstaged_count;

    private ulong directory_discarded_count;

    private ulong file_unstaged_count;

    private ulong file_discarded_count;

    private ulong total_count;

    /**
    * <summary>
    * Number of directories that were unstaged.
    * </summary>
    */
    public ulong DirectoryUnstagedCount
    {
        set => directory_unstaged_count = value;
        get => directory_unstaged_count;
    }

    /**
    * <summary>
    * Number of directories that were discarded.
    * </summary>
    */
    public ulong DirectoryDiscardedCount
    {
        set => directory_discarded_count = value;
        get => directory_discarded_count;
    }

    /**
    * <summary>
    * Number of files that were unstaged.
    * </summary>
    */
    public ulong FileUnstagedCount
    {
        set => file_unstaged_count = value;
        get => file_unstaged_count;
    }

    /**
    * <summary>
    * Number of files that were discarded.
    * </summary>
    */
    public ulong FileDiscardedCount
    {
        set => file_discarded_count = value;
        get => file_discarded_count;
    }

    /**
    * <summary>
    * Total number of items processed.
    * </summary>
    */
    public ulong TotalCount
    {
        set => total_count = value;
        get => total_count;
    }

    public LoreFileUnstageCountData Clone() => this;

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFragment : IDisposable
{
    private uint flags;

    private uint size_payload;

    private ulong size_content;

    /**
    * <summary>
    * Flags
    * </summary>
    */
    public uint Flags
    {
        set => flags = value;
        get => flags;
    }

    /**
    * <summary>
    * Payload size
    * </summary>
    */
    public uint SizePayload
    {
        set => size_payload = value;
        get => size_payload;
    }

    /**
    * <summary>
    * Size of the uncompressed and reassembled content
    * </summary>
    */
    public ulong SizeContent
    {
        set => size_content = value;
        get => size_content;
    }

    public LoreFragment Clone() => this;

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryCloneCountData : IDisposable
{
    private ulong file_complete;

    private ulong file_retain;

    private ulong file_replace;

    private ulong file_count;

    private ulong file_inflight;

    private ulong fragment_inflight;

    private ulong bytes_transferred;

    private ulong bytes_total;

    private byte discovery_complete;

    /**
    * <summary>
    * Number of files finished.
    * </summary>
    */
    public ulong FileComplete
    {
        set => file_complete = value;
        get => file_complete;
    }

    /**
    * <summary>
    * Number of files kept as they already matched.
    * </summary>
    */
    public ulong FileRetain
    {
        set => file_retain = value;
        get => file_retain;
    }

    /**
    * <summary>
    * Number of files replaced.
    * </summary>
    */
    public ulong FileReplace
    {
        set => file_replace = value;
        get => file_replace;
    }

    /**
    * <summary>
    * Total number of files discovered to process.
    * </summary>
    */
    public ulong FileCount
    {
        set => file_count = value;
        get => file_count;
    }

    /**
    * <summary>
    * Number of files currently being processed.
    * </summary>
    */
    public ulong FileInflight
    {
        set => file_inflight = value;
        get => file_inflight;
    }

    /**
    * <summary>
    * Number of fragment fetches currently in flight.
    * </summary>
    */
    public ulong FragmentInflight
    {
        set => fragment_inflight = value;
        get => fragment_inflight;
    }

    /**
    * <summary>
    * Number of bytes transferred so far.
    * </summary>
    */
    public ulong BytesTransferred
    {
        set => bytes_transferred = value;
        get => bytes_transferred;
    }

    /**
    * <summary>
    * Total number of bytes to transfer.
    * </summary>
    */
    public ulong BytesTotal
    {
        set => bytes_total = value;
        get => bytes_total;
    }

    /**
    * <summary>
    * Non-zero once file discovery has finished.
    * </summary>
    */
    public bool DiscoveryComplete
    {
        set => discovery_complete = Convert.ToByte(value);
        get => Convert.ToBoolean(discovery_complete);
    }

    public LoreRepositoryCloneCountData Clone() => this;

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionCommitCountData : IDisposable
{
    private ulong directory_count;

    private ulong directory_total;

    private ulong file_count;

    private ulong file_total;

    private ulong directory_delete_count;

    private ulong file_modify_count;

    private ulong file_delete_count;

    private ulong bytes_transferred;

    private ulong bytes_total;

    private byte discovery_complete;

    /**
    * <summary>
    * Number of directories processed so far.
    * </summary>
    */
    public ulong DirectoryCount
    {
        set => directory_count = value;
        get => directory_count;
    }

    /**
    * <summary>
    * Total number of directories to process.
    * </summary>
    */
    public ulong DirectoryTotal
    {
        set => directory_total = value;
        get => directory_total;
    }

    /**
    * <summary>
    * Number of files processed so far.
    * </summary>
    */
    public ulong FileCount
    {
        set => file_count = value;
        get => file_count;
    }

    /**
    * <summary>
    * Total number of files to process.
    * </summary>
    */
    public ulong FileTotal
    {
        set => file_total = value;
        get => file_total;
    }

    /**
    * <summary>
    * Number of directories deleted.
    * </summary>
    */
    public ulong DirectoryDeleteCount
    {
        set => directory_delete_count = value;
        get => directory_delete_count;
    }

    /**
    * <summary>
    * Number of files modified.
    * </summary>
    */
    public ulong FileModifyCount
    {
        set => file_modify_count = value;
        get => file_modify_count;
    }

    /**
    * <summary>
    * Number of files deleted.
    * </summary>
    */
    public ulong FileDeleteCount
    {
        set => file_delete_count = value;
        get => file_delete_count;
    }

    /**
    * <summary>
    * Number of content bytes transferred so far.
    * </summary>
    */
    public ulong BytesTransferred
    {
        set => bytes_transferred = value;
        get => bytes_transferred;
    }

    /**
    * <summary>
    * Total number of content bytes to transfer.
    * </summary>
    */
    public ulong BytesTotal
    {
        set => bytes_total = value;
        get => bytes_total;
    }

    /**
    * <summary>
    * Set when file and directory discovery has finished.
    * </summary>
    */
    public bool DiscoveryComplete
    {
        set => discovery_complete = Convert.ToByte(value);
        get => Convert.ToBoolean(discovery_complete);
    }

    public LoreRevisionCommitCountData Clone() => this;

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageRemoteConfig : IDisposable
{
    private LoreString remote_url;

    /**
    * <summary>
    * gRPC endpoint of the peer storage service; authenticated with the open call's `globals.identity`
    * </summary>
    */
    public string RemoteUrl
    {
        set
        {
            remote_url.Dispose();
            remote_url = value;
        }
        get => LoreString.ToNative(remote_url);
    }

    public LoreStorageRemoteConfig Clone() => this;

    public void Dispose()
    {
        remote_url.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStoragePutItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreContext context;

    private LoreBytes data;

    private byte remote_write;

    private byte local_cache;

    private ulong fixed_size_chunk;

    /**
    * <summary>
    * Caller-chosen id echoed back in `PUT_ITEM_COMPLETE`
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Target partition; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Dedup tag stored alongside the content hash in the resulting address
    * </summary>
    */
    public LoreContext Context
    {
        set => context = value;
        get => context;
    }

    /**
    * <summary>
    * Borrowed view into caller memory; bytes must live until `Complete` fires
    * </summary>
    */
    public byte[] Data
    {
        set
        {
            data.Dispose();
            data = value;
        }
        get => LoreBytes.ToNative(data);
    }

    /**
    * <summary>
    * Opt into remote upload — honored on the remote path, ignored local-only
    * </summary>
    */
    public bool RemoteWrite
    {
        set => remote_write = Convert.ToByte(value);
        get => Convert.ToBoolean(remote_write);
    }

    /**
    * <summary>
    * Tag the fragment with `PayloadLocalCachePriority` so future remote reads always cache it locally
    * </summary>
    */
    public bool LocalCache
    {
        set => local_cache = Convert.ToByte(value);
        get => Convert.ToBoolean(local_cache);
    }

    /**
    * <summary>
    * Leaf fragment size cap for large buffers; `0` lets `write_content` choose. Ignored
* for buffers under `FRAGMENT_SIZE_THRESHOLD`
    * </summary>
    */
    public ulong FixedSizeChunk
    {
        set => fixed_size_chunk = value;
        get => fixed_size_chunk;
    }

    public LoreStoragePutItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
        context.Dispose();
        data.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageGetItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreAddress address;

    private byte streaming;

    private byte local_cache;

    /**
    * <summary>
    * Caller-chosen id echoed back in every event for this item
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Partition to read from; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Content address to read; `hash == Hash::default()` short-circuits to an empty buffer
    * </summary>
    */
    public LoreAddress Address
    {
        set => address = value;
        get => address;
    }

    /**
    * <summary>
    * Stream one `GET_DATA` per leaf fragment instead of a single reassembled buffer
    * </summary>
    */
    public bool Streaming
    {
        set => streaming = Convert.ToByte(value);
        get => Convert.ToBoolean(streaming);
    }

    /**
    * <summary>
    * Cache fetched bytes back to the local store even without the producer's
* `PayloadLocalCachePriority` hint
    * </summary>
    */
    public bool LocalCache
    {
        set => local_cache = Convert.ToByte(value);
        get => Convert.ToBoolean(local_cache);
    }

    public LoreStorageGetItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
        address.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageGetMetadataItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreAddress address;

    /**
    * <summary>
    * Caller-chosen id echoed back in `GET_METADATA_ITEM_COMPLETE`
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Partition to look up; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Content address to look up; `hash == Hash::default()` short-circuits to an empty fragment
    * </summary>
    */
    public LoreAddress Address
    {
        set => address = value;
        get => address;
    }

    public LoreStorageGetMetadataItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
        address.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageObliterateItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreAddress address;

    /**
    * <summary>
    * Caller-chosen id echoed back in `OBLITERATE_ITEM_COMPLETE`
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Partition to delete from; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Content address to delete; absence on a side is idempotent success for that side
    * </summary>
    */
    public LoreAddress Address
    {
        set => address = value;
        get => address;
    }

    public LoreStorageObliterateItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
        address.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableLoadItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreHash key;

    private LoreKeyType key_type;

    /**
    * <summary>
    * Caller-chosen id echoed back in `MUTABLE_LOAD_ITEM_COMPLETE`
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Partition (repository) to read from; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Key to read
    * </summary>
    */
    public LoreHash Key
    {
        set => key = value;
        get => key;
    }

    /**
    * <summary>
    * Kind of value the key refers to
    * </summary>
    */
    public LoreKeyType KeyType
    {
        set => key_type = value;
        get => key_type;
    }

    public LoreStorageMutableLoadItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
        key.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableStoreItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreHash key;

    private LoreHash value;

    private LoreKeyType key_type;

    /**
    * <summary>
    * Caller-chosen id echoed back in `MUTABLE_STORE_ITEM_COMPLETE`
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Partition (repository) to write to; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Key to write
    * </summary>
    */
    public LoreHash Key
    {
        set => key = value;
        get => key;
    }

    /**
    * <summary>
    * Value to store; the null value (`Hash::default()`) removes the key
    * </summary>
    */
    public LoreHash Value
    {
        set => value = value;
        get => value;
    }

    /**
    * <summary>
    * Kind of value the key refers to
    * </summary>
    */
    public LoreKeyType KeyType
    {
        set => key_type = value;
        get => key_type;
    }

    public LoreStorageMutableStoreItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
        key.Dispose();
        value.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableCompareAndSwapItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreHash key;

    private LoreHash expected;

    private LoreHash value;

    private LoreKeyType key_type;

    /**
    * <summary>
    * Caller-chosen id echoed back in `MUTABLE_COMPARE_AND_SWAP_ITEM_COMPLETE`
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Partition (repository) to act on; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Key to swap
    * </summary>
    */
    public LoreHash Key
    {
        set => key = value;
        get => key;
    }

    /**
    * <summary>
    * Value the key must currently hold for the swap to take effect (null matches an absent key)
    * </summary>
    */
    public LoreHash Expected
    {
        set => expected = value;
        get => expected;
    }

    /**
    * <summary>
    * Value to store when the swap takes effect; the null value removes the key
    * </summary>
    */
    public LoreHash Value
    {
        set => value = value;
        get => value;
    }

    /**
    * <summary>
    * Kind of value the key refers to
    * </summary>
    */
    public LoreKeyType KeyType
    {
        set => key_type = value;
        get => key_type;
    }

    public LoreStorageMutableCompareAndSwapItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
        key.Dispose();
        expected.Dispose();
        value.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableListItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreKeyType key_type;

    /**
    * <summary>
    * Caller-chosen id echoed back on every entry and the terminal event
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Partition (repository) to list; the zero/default partition lists every accessible partition
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Kind of value to list
    * </summary>
    */
    public LoreKeyType KeyType
    {
        set => key_type = value;
        get => key_type;
    }

    public LoreStorageMutableListItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageCopyItem : IDisposable
{
    private ulong id;

    private LorePartition source_partition;

    private LorePartition target_partition;

    private LoreAddress source_address;

    private LoreContext target_context;

    /**
    * <summary>
    * Caller-chosen id echoed back in `COPY_ITEM_COMPLETE`
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Source partition; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition SourcePartition
    {
        set => source_partition = value;
        get => source_partition;
    }

    /**
    * <summary>
    * Destination partition; zero/default rejects, as does an exact `(source_partition, source
* context)` match (no-op) — a different `target_context` enables in-partition duplication
    * </summary>
    */
    public LorePartition TargetPartition
    {
        set => target_partition = value;
        get => target_partition;
    }

    /**
    * <summary>
    * Source content address; its `hash` carries over to the destination address unchanged
    * </summary>
    */
    public LoreAddress SourceAddress
    {
        set => source_address = value;
        get => source_address;
    }

    /**
    * <summary>
    * Dedup tag for the destination address `(target_partition, source_address.hash,
* target_context)`; may match the source tag or re-tag the payload
    * </summary>
    */
    public LoreContext TargetContext
    {
        set => target_context = value;
        get => target_context;
    }

    public LoreStorageCopyItem Clone() => this;

    public void Dispose()
    {
        source_partition.Dispose();
        target_partition.Dispose();
        source_address.Dispose();
        target_context.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStoragePutFileItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreContext context;

    private LoreString path;

    private byte remote_write;

    private byte local_cache;

    private ulong fixed_size_chunk;

    /**
    * <summary>
    * Caller-chosen id echoed back in `PUT_ITEM_COMPLETE`
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Target partition; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Dedup tag stored alongside the content hash in the resulting address
    * </summary>
    */
    public LoreContext Context
    {
        set => context = value;
        get => context;
    }

    /**
    * <summary>
    * Source path; empty, missing, or non-file rejects with `INVALID_ARGUMENTS`; a zero-length
* file maps to the zero-hash address
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Opt into remote upload — honored on the remote path, ignored local-only
    * </summary>
    */
    public bool RemoteWrite
    {
        set => remote_write = Convert.ToByte(value);
        get => Convert.ToBoolean(remote_write);
    }

    /**
    * <summary>
    * Tag the resulting fragment with `PayloadLocalCachePriority` so future remote reads always cache it locally
    * </summary>
    */
    public bool LocalCache
    {
        set => local_cache = Convert.ToByte(value);
        get => Convert.ToBoolean(local_cache);
    }

    /**
    * <summary>
    * Leaf fragment size cap for large files; `0` lets `write_content` choose
    * </summary>
    */
    public ulong FixedSizeChunk
    {
        set => fixed_size_chunk = value;
        get => fixed_size_chunk;
    }

    public LoreStoragePutFileItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
        context.Dispose();
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageGetFileItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreAddress address;

    private LoreString path;

    private byte local_cache;

    /**
    * <summary>
    * Caller-chosen id echoed back in `GET_ITEM_COMPLETE`
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Partition to read from; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Content address to read; `hash == Hash::default()` truncates `path` to zero bytes
    * </summary>
    */
    public LoreAddress Address
    {
        set => address = value;
        get => address;
    }

    /**
    * <summary>
    * Destination path; empty rejects with `INVALID_ARGUMENTS`. Multi-fragment writes
* stage via `&lt;path&gt;.loretmp` then atomically rename
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Cache fetched fragments back to the local store, not just write them to `path`
    * </summary>
    */
    public bool LocalCache
    {
        set => local_cache = Convert.ToByte(value);
        get => Convert.ToBoolean(local_cache);
    }

    public LoreStorageGetFileItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
        address.Dispose();
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageUploadItem : IDisposable
{
    private ulong id;

    private LorePartition partition;

    private LoreAddress address;

    /**
    * <summary>
    * Caller-chosen id echoed back in `UPLOAD_ITEM_COMPLETE`
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Partition of the local content to push; the zero/default partition rejects with `INVALID_ARGUMENTS`
    * </summary>
    */
    public LorePartition Partition
    {
        set => partition = value;
        get => partition;
    }

    /**
    * <summary>
    * Local content address to push; `hash == Hash::default()` is no-op success with `already_durable=1`
    * </summary>
    */
    public LoreAddress Address
    {
        set => address = value;
        get => address;
    }

    public LoreStorageUploadItem Clone() => this;

    public void Dispose()
    {
        partition.Dispose();
        address.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLogConfig : IDisposable
{
    private byte file;

    private byte file_rolling;

    private LoreString file_path;

    private LoreString file_prefix;

    private LoreLogLevel level;

    private uint categories;

    private uint file_max_size;

    private uint file_max_count;

    /**
    * <summary>
    * Enable logging to a file (disabled by default)
    * </summary>
    */
    public bool File
    {
        set => file = Convert.ToByte(value);
        get => Convert.ToBoolean(file);
    }

    /**
    * <summary>
    * Enable daily rolling logfile
    * </summary>
    */
    public bool FileRolling
    {
        set => file_rolling = Convert.ToByte(value);
        get => Convert.ToBoolean(file_rolling);
    }

    /**
    * <summary>
    * Path to the log file
    * </summary>
    */
    public string FilePath
    {
        set
        {
            file_path.Dispose();
            file_path = value;
        }
        get => LoreString.ToNative(file_path);
    }

    /**
    * <summary>
    * Prefix for log files
    * </summary>
    */
    public string FilePrefix
    {
        set
        {
            file_prefix.Dispose();
            file_prefix = value;
        }
        get => LoreString.ToNative(file_prefix);
    }

    /**
    * <summary>
    * Minimum log level
    * </summary>
    */
    public LoreLogLevel Level
    {
        set => level = value;
        get => level;
    }

    /**
    * <summary>
    * Log categories bitflags (local, remote, transport)
    * </summary>
    */
    public uint Categories
    {
        set => categories = value;
        get => categories;
    }

    /**
    * <summary>
    * Maximum log file size
    * </summary>
    */
    public uint FileMaxSize
    {
        set => file_max_size = value;
        get => file_max_size;
    }

    /**
    * <summary>
    * Maximum log file count
    * </summary>
    */
    public uint FileMaxCount
    {
        set => file_max_count = value;
        get => file_max_count;
    }

    public LoreLogConfig Clone() => this;

    public void Dispose()
    {
        file_path.Dispose();
        file_prefix.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTree : IDisposable
{
    private ulong handle_id;

    /**
    * <summary>
    * Registry key; `0` is the reserved invalid/unregistered sentinel (zero-init = null handle)
    * </summary>
    */
    public ulong HandleId
    {
        set => handle_id = value;
        get => handle_id;
    }

    public LoreRevisionTree Clone() => this;

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeCommitOptions : IDisposable
{
    private byte remote_write;

    /**
    * <summary>
    * Also upload the new revision to remote (local-only by default)
    * </summary>
    */
    public bool RemoteWrite
    {
        set => remote_write = Convert.ToByte(value);
        get => Convert.ToBoolean(remote_write);
    }

    public LoreRevisionTreeCommitOptions Clone() => this;

    public void Dispose() { }
}

[StructLayout(LayoutKind.Explicit)]
public struct LoreMetadata
{
    [FieldOffset(0)]
    private LoreMetadataTag tag;

    [FieldOffset(8)]
    private LoreAddress address;

    [FieldOffset(8)]
    private byte boolean;

    [FieldOffset(8)]
    private LoreBinary binary;

    [FieldOffset(8)]
    private LoreContext context;

    [FieldOffset(8)]
    private LoreHash hash;

    [FieldOffset(8)]
    private ulong numeric;

    [FieldOffset(8)]
    private LoreString string_;

    public LoreMetadataTag Tag
    {
        get => tag;
    }

    public LoreAddress Address
    {
        get => address;
    }
    public bool Boolean
    {
        get => Convert.ToBoolean(boolean);
    }
    public byte[] Binary
    {
        get => LoreBinary.ToNative(binary);
    }
    public LoreContext Context
    {
        get => context;
    }
    public LoreHash Hash
    {
        get => hash;
    }
    public ulong Numeric
    {
        get => numeric;
    }
    public string String
    {
        get => LoreString.ToNative(string_);
    }

    public LoreMetadata Clone()
    {
        var result = this;

        // Deep-copy variants that hold unmanaged pointers (IntPtr)
        switch (tag)
        {
            case LoreMetadataTag.BINARY:
                Unsafe.As<ulong, LoreBinary>(
                    ref Unsafe.Add(ref Unsafe.As<LoreMetadata, ulong>(ref result), 1)
                ) = new LoreBinary(LoreBinary.ToNative(binary));
                break;
            case LoreMetadataTag.STRING:
                Unsafe.As<ulong, LoreString>(
                    ref Unsafe.Add(ref Unsafe.As<LoreMetadata, ulong>(ref result), 1)
                ) = new LoreString(LoreString.ToNative(string_));
                break;
        }

        return result;
    }
}
}
