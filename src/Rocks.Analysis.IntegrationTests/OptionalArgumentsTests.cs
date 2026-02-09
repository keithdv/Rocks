using NUnit.Framework;
using KnockOff;

namespace Rocks.Analysis.IntegrationTests.OptionalArgumentsTestTypes;

#nullable disable
#pragma warning disable IDE0060 // Remove unused parameter
public class NeedNullableAnnotation
{
	public NeedNullableAnnotation(object initializationData = null) { }

	public virtual int IntReturn(object initializationData = null) =>
		initializationData is null ? 1 : 0;
	public virtual void VoidReturn(object initializationData = null) =>
		this.VoidReturnData = initializationData;
#nullable restore

	public object? VoidReturnData { get; private set; }
}

public interface IHaveOptionalArguments
{
	void Foo(int a, string b = "b", double c = 3.2);
	// int this[int a, string b = "b"] { get; set; }  // Blocked: Gap #3
}

public interface IHaveOptionalStructDefaultArgument
{
	void Foo(OptionalDefault value = default);
}

public struct OptionalDefault { }

[KnockOff<NeedNullableAnnotation>]
[KnockOff<IHaveOptionalArguments>]
[KnockOff<IHaveOptionalStructDefaultArgument>]
internal static partial class OptionalArgumentsTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #13: Constructor argument matching with optional parameters AND Gap #15: Optional constructor parameters not preserved")]
	public static void CreateForcedNullableAnnotation()
	{
		// Rocks: expectations.Instance(Arg.Is<object?>(null)) passes null to constructor
		// KnockOff issues:
		//   1. No equivalent for matching constructor args - can't specify which value to pass
		//   2. Generated constructor requires the parameter even though base has default: new Stubs.NeedNullableAnnotation(null) required
		//   3. Can't configure "only match when constructor received null"

		// var stub = new Stubs.NeedNullableAnnotation(null!);  // Gap #15: must pass arg
		// stub.IntReturn.When((object data) => data == null).Return(0);  // Nullability mismatch
		// stub.VoidReturn.When((object data) => data == null).Call((data) => { });

		// var mock = stub.Object;
		// _ = mock.IntReturn();
		// mock.VoidReturn();
	}

	[Test]
	[Ignore("KNOCKOFF GAP #15: Optional constructor parameters not preserved")]
	public static void MakeForcedNullableAnnotation()
	{
		// Rocks: new NeedNullableAnnotationMakeExpectations().Instance(Arg.Is<object?>(null))
		// KnockOff: Generated constructor requires the parameter even though base has default

		// var stub = new Stubs.NeedNullableAnnotation(null!);
		// var mock = stub.Object;
		// _ = mock.IntReturn();
		// mock.VoidReturn();
	}

	[Test]
	[Ignore("KNOCKOFF GAP #14: Arg.IsDefault<T>() argument matching - matching default value of optional parameter")]
	public static void CreateMembersWithOptionalDefaultStructArgument()
	{
		// Rocks: expectations.Setups.Foo(Arg.IsDefault<OptionalDefault>()) matches default(OptionalDefault)
		// KnockOff: No Arg.IsDefault<T>() equivalent - would need When(value => value.Equals(default(OptionalDefault)))
		// but this is awkward for value types and the intent is less clear

		var stub = new Stubs.IHaveOptionalStructDefaultArgument();
		// stub.Foo.When(value => value.Equals(default(OptionalDefault))).Call((val) => { });

		// IHaveOptionalStructDefaultArgument mock = stub;
		// mock.Foo();
	}

	[Test]
	[Ignore("KNOCKOFF GAP #3: Multi-parameter indexers")]
	public static void CreateMembersWithOptionalArgumentsSpecified()
	{
		// Rocks: expectations.Setups[1, "b"].Gets().ReturnValue(returnValue)
		// KnockOff: Multi-parameter indexers not supported

		// Original test used indexer with 2 parameters: int this[int a, string b = "b"]
		// This is blocked by Gap #3

		// var returnValue = 3;
		// var stub = new Stubs.IHaveOptionalArguments();
		// stub.Foo.When(1, "b", 3.2).Call((a, b, c) => { });
		// stub.Indexer.Backing[(1, "b")] = returnValue;

		// IHaveOptionalArguments mock = stub;
		// mock.Foo(1);
		// var value = mock[1];

		// Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	public static void MakeMembersWithOptionalArguments()
	{
		// Only testing the Foo method since indexer is blocked by Gap #3
		var stub = new Stubs.IHaveOptionalArguments();
		IHaveOptionalArguments mock = stub;

		Assert.That(() => mock.Foo(1), Throws.Nothing);
	}

	[Test]
	[Ignore("KNOCKOFF GAP #3: Multi-parameter indexers AND Gap #14: Arg.IsDefault<T>() argument matching")]
	public static void CreateMembersWithOptionalArgumentsNotSpecified()
	{
		// Rocks: Arg.IsDefault<string>() matches "b" (default value), Arg.IsDefault<double>() matches 3.2
		// Rocks: expectations.Setups[1, Arg.IsDefault<string>()].Gets() for indexer
		// KnockOff: Both gaps apply - multi-param indexer AND default value matching

		// var returnValue = 3;
		// var stub = new Stubs.IHaveOptionalArguments();
		// stub.Foo.When(...) - can't match defaults
		// stub.Indexer - can't use multi-param

		// IHaveOptionalArguments mock = stub;
		// mock.Foo(1);
		// var value = mock[1];

		// Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	[Ignore("KNOCKOFF GAP #3: Multi-parameter indexers")]
	public static void CreateMembersWithOptionalArgumentsNotSpecifiedUsingOverload()
	{
		// Rocks: expectations.Setups.Foo(1) - uses overload with just required param
		// Rocks: expectations.Setups[2].Gets() and [3].Sets(52) - indexer overload
		// KnockOff: Multi-parameter indexers not supported

		// var returnValue = 3;
		// var stub = new Stubs.IHaveOptionalArguments();
		// stub.Foo.When(1, "b", 3.2).Call((a, b, c) => { });  // Can handle Foo
		// stub.Indexer.Backing[(2, "b")] = returnValue;       // Can't handle indexer
		// stub.Indexer.Set(((int a, string b) key, int val) => { });

		// IHaveOptionalArguments mock = stub;
		// mock.Foo(1);
		// var value = mock[2];
		// mock[3] = 52;

		// Assert.That(value, Is.EqualTo(returnValue));
	}
}
