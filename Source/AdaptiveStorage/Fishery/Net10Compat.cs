// RimWorld 1.7 temporary fork: stand-ins for Mono/.NET Framework internals that
// the rest of the code reaches through the publicizer on 1.4-1.6. On the .NET 10
// runtime used by RimWorld 1.7 those members are either absent from the reference
// assemblies or do not exist at all, so they are provided here under the same
// names. Nothing in this file is compiled for 1.4-1.6.

#if V1_7
using System.Reflection.Emit;
using System.Runtime.InteropServices;

internal static class Net10ListAccessor<T>
{
	[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_items")]
	internal static extern ref T[] Items(List<T> list);

	[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_size")]
	internal static extern ref int Size(List<T> list);

	[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_version")]
	internal static extern ref int Version(List<T> list);
}

internal static class Net10CompatExtensions
{
	extension<T>(List<T> list)
	{
		internal ref T[] _items
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => ref Net10ListAccessor<T>.Items(list);
		}

		internal ref int _size
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => ref Net10ListAccessor<T>.Size(list);
		}

		internal ref int _version
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => ref Net10ListAccessor<T>.Version(list);
		}
	}

	extension(string text)
	{
		internal ref char _firstChar
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => ref Unsafe.AsRef(in text.GetPinnableReference());
		}
	}

	extension(Label instance)
	{
		internal int label
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => instance.Id;
		}
	}

	extension(Array)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static T UnsafeLoad<T>(T[] array, int index)
			=> Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(array), index);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void UnsafeStore<T>(T[] array, int index, T value)
			=> Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(array), index) = value;
	}
}

internal static class JitHelpers
{
	// Zero-extends by the enum's real size: reading an int out of a byte-sized
	// enum would pick up neighbouring stack bytes.
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static int UnsafeEnumCast<T>(T value) where T : struct
		=> Unsafe.SizeOf<T>() switch
		{
			1 => Unsafe.As<T, byte>(ref value),
			2 => Unsafe.As<T, ushort>(ref value),
			_ => Unsafe.As<T, int>(ref value)
		};

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static long UnsafeEnumCastLong<T>(T value) where T : struct
		=> Unsafe.SizeOf<T>() == 8 ? Unsafe.As<T, long>(ref value) : (uint)UnsafeEnumCast(value);
}
#endif
