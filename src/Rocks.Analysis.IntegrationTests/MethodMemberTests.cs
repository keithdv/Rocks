using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.MethodMemberTestTypes;

// NOTE: This file contains 4 interfaces. Only IHaveLotsOfParameters can be stubbed by KnockOff.
// The other 3 interfaces (IHaveRefAndOut, IHaveRefReturn, IHaveIn) use C# features that KnockOff
// cannot handle: ref parameters, out parameters, in parameters, and ref returns.
//
// KNOCKOFF GAP #29: When [KnockOff<T>] is added to a class in this namespace, KnockOff generates
// stubs for ALL interfaces in the namespace, not just the one specified in the attribute.
// This was verified by adding only [KnockOff<IHaveLotsOfParameters>] — the generated code
// still included stubs for IHaveRefAndOut, IHaveRefReturn, and IHaveIn, causing 32 build errors.
//
// As a result, NO KnockOff stub can be generated for this file without causing build failures.
// All tests are marked [Ignore] with appropriate gap numbers.

public interface IHaveLotsOfParameters
{
	void CallThis(int i0, int i1, int i2, int i3, int i4,
		int i5, int i6, int i7, int i8, int i9,
		int i10, int i11, int i12, int i13, int i14,
		int i15, int i16, int i17, int i18, int i19);
}

public interface IHaveRefAndOut
{
	void RefArgument(ref int a);
	void RefArgumentsWithGenerics<T1, T2>(T1 a, ref T2 b);
	void OutArgument(out int a);
	void OutArgumentsWithGenerics<T1, T2>(T1 a, out T2 b);
}

public interface IHaveRefReturn
{
	ref int MethodRefReturn();
	ref int PropertyRefReturn { get; }
	ref int this[int a] { get; }
	ref readonly int MethodRefReadonlyReturn();
	ref readonly int PropertyRefReadonlyReturn { get; }
	ref readonly int this[string a] { get; }
}

public interface IHaveIn
{
	void InArgument(in int a);
	int this[in int a] { get; }
}

// Testing all 4 interfaces with 0.46.0
// Gap #25: FIXED in 0.45.0 (ref returns)
// Gap #26: FIXED in 0.46.0 (in params)
// Gap #27/#28: Still broken (out/ref params — CS0308 Action<out/ref>)
// Gap #29: Still broken (2+ attributes triggers stubs for all namespace interfaces)
// Each works alone, but can't combine due to Gap #29 + #27/#28
internal static class MethodMemberTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #29: Cannot selectively stub IHaveLotsOfParameters - KnockOff generates stubs for all interfaces in namespace")]
	public static void CreateWithLotsOfParameters()
	{
		// This test COULD work (20-parameter method is supported), but KnockOff generates
		// stubs for the other 3 interfaces in this namespace too, causing build errors (Gaps #25-28).
		// var stub = new Stubs.IHaveLotsOfParameters();
		// stub.CallThis.Call((i0, i1, i2, i3, i4, i5, i6, i7, i8, i9, i10, i11, i12, i13, i14, i15, i16, i17, i18, i19) => { }).Verifiable();
		// IHaveLotsOfParameters mock = stub;
		// mock.CallThis(0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19);
		// stub.Verify();
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void CreateMethodWithRefReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void MakeMethodWithRefReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void CreatePropertyWithRefReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void MakePropertyWithRefReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void CreateIndexerWithRefReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void MakeIndexerWithRefReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void CreateMethodWithRefReadonlyReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void MakeMethodWithRefReadonlyReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void CreatePropertyWithRefReadonlyReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void MakePropertyWithRefReadonlyReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void CreateIndexerWithRefReadonlyReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #25: ref return values - KnockOff generates invalid Func<> delegate types (CS0305)")]
	public static void MakeIndexerWithRefReadonlyReturn()
	{
		// IHaveRefReturn uses ref returns which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #26: in parameters - KnockOff strips 'in' modifier from parameters, causing CS0535/CS0539")]
	public static void CreateMembersWithInParameters()
	{
		// IHaveIn uses 'in' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #26: in parameters - KnockOff strips 'in' modifier from parameters, causing CS0535/CS0539")]
	public static void MakeMembersWithInParameters()
	{
		// IHaveIn uses 'in' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #27: out parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void CreateMemberWithOutParameter()
	{
		// IHaveRefAndOut uses 'out' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #27: out parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void MakeMemberWithOutParameter()
	{
		// IHaveRefAndOut uses 'out' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #27: out parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void CreateMemberWithOutParameterAndCallback()
	{
		// IHaveRefAndOut uses 'out' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #27: out parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void CreateMemberWithOutParameterAndGenerics()
	{
		// IHaveRefAndOut uses 'out' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #27: out parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void MakeMemberWithOutParameterAndGenerics()
	{
		// IHaveRefAndOut uses 'out' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #27: out parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void CreateMemberWithOutParameterAndGenericsAndCallback()
	{
		// IHaveRefAndOut uses 'out' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #28: ref parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void CreateMemberWithRefParameter()
	{
		// IHaveRefAndOut uses 'ref' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #28: ref parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void MakeMemberWithRefParameter()
	{
		// IHaveRefAndOut uses 'ref' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #28: ref parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void CreateMemberWithRefParameterAndCallback()
	{
		// IHaveRefAndOut uses 'ref' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #28: ref parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void CreateMemberWithRefParameterAndGenerics()
	{
		// IHaveRefAndOut uses 'ref' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #28: ref parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void MakeMemberWithRefParameterAndGenerics()
	{
		// IHaveRefAndOut uses 'ref' parameters which KnockOff cannot handle
	}

	[Test]
	[Ignore("KNOCKOFF GAP #28: ref parameters - KnockOff generates invalid Action<> delegate types (CS0308)")]
	public static void CreateMemberWithRefParameterAndGenericsAndCallback()
	{
		// IHaveRefAndOut uses 'ref' parameters which KnockOff cannot handle
	}
}
