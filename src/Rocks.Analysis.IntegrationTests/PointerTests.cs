using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.PointerTestTypes;

// KNOCKOFF GAP #32: Pointer types (int*, delegate*<int, void>, T* where T : unmanaged) are
// completely unsupported. KnockOff's generated code has multiple issues:
// - CS0449: Conflicting constraints on generated stub methods
// - CS0214: Pointer usage in non-unsafe context (generated code missing 'unsafe')
// - CS0246: Type parameters ('T', 'CreateDelegate') scoped incorrectly
// - CS1527: Private types at namespace level in generated code
// Both [KnockOff<ISurface>] and [KnockOff<IHavePointers>] cause build failures.

public interface ISurface
{
	unsafe void Create<T>(T* allocator) where T : unmanaged;
}

public unsafe interface IHavePointers
{
	void DelegatePointerParameter(delegate*<int, void> value);
	delegate*<int, void> DelegatePointerReturn();
	void PointerParameter(int* value);
	int* PointerReturn();
}

internal static unsafe class PointerTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported — KnockOff generates invalid code for T* parameters (CS0449, CS0214, CS0246)")]
	public static void CreateWithPointerTypeParameters()
	{
		// ISurface uses T* where T : unmanaged
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void MakeWithPointerTypeParameters()
	{
		// ISurface uses T* where T : unmanaged
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported — KnockOff generates invalid code for int* parameters")]
	public static void CreateWithPointerParameterNoReturn()
	{
		// IHavePointers uses int*
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void MakeWithPointerParameterNoReturn()
	{
		// IHavePointers uses int*
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithPointerParameterNoReturnUsingImplicitConversion()
	{
		// IHavePointers uses int*
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithPointerParameterNoReturnExpectationsNotMet()
	{
		// IHavePointers uses int*
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithPointerParameterWithCallbackNoReturn()
	{
		// IHavePointers uses int*
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithPointerReturn()
	{
		// IHavePointers returns int*
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void MakeWithPointerReturn()
	{
		// IHavePointers returns int*
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithPointerReturnWithCallback()
	{
		// IHavePointers returns int*
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithPointerReturnWithResult()
	{
		// IHavePointers returns int*
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported — delegate*<int, void> parameters")]
	public static void CreateWithDelegatePointerParameterNoReturn()
	{
		// IHavePointers uses delegate*<int, void>
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithDelegatePointerParameterNoReturnExpectationsNotMet()
	{
		// IHavePointers uses delegate*<int, void>
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithDelegatePointerParameterWithCallbackNoReturn()
	{
		// IHavePointers uses delegate*<int, void>
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithDelegatePointerReturn()
	{
		// IHavePointers returns delegate*<int, void>
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithDelegatePointerReturnWithCallback()
	{
		// IHavePointers returns delegate*<int, void>
	}

	[Test]
	[Ignore("KNOCKOFF GAP #32: Pointer types unsupported")]
	public static void CreateWithDelegatePointerReturnWithResult()
	{
		// IHavePointers returns delegate*<int, void>
	}
}
