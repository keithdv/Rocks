using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.ParamsTestTypes;

// TODO: when this issue is worked on,
// add a "params ReadOnlySpan<string>" -
// https://github.com/JasonBock/Rocks/issues/170

// KNOCKOFF GAP #16: KnockOff cannot generate stubs for interfaces with ref struct parameters
// Original interface had: void ParamsFoo(int a, params ReadOnlySpan<string> b);
// This causes CS9244: ref structs cannot be used in tuple types like (int, ReadOnlySpan<string>)
// KnockOff's architecture uses tuples for LastArgs tracking, which is incompatible with ref structs.

// KNOCKOFF GAP #17: KnockOff indexer generation fails for multi-parameter indexers with params arrays
// Original interface had: int this[int a, params string[] b] { get; }
// This causes CS0535: IndexerGetBuilderImpl does not implement ThenGet(Func<(int a, string[] b), int>)
// The generated code is missing required interface method implementations.
public interface IHaveParams
{
	void Foo(int a, params string[] b);
	// int this[int a, params string[] b] { get; } // REMOVED - causes compilation failure
	// void ParamsFoo(int a, params ReadOnlySpan<string> b); // REMOVED - causes compilation failure
}

[KnockOff<IHaveParams>]
internal static partial class ParamsTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #16: params ReadOnlySpan<T> parameters - KnockOff cannot stub methods with ref struct parameters because tuples cannot contain ref structs (CS9244)")]
	public static void CreateMembersWithReadOnlySpanParamsArgumentsSpecified()
	{
		// Rocks: expectations.Setups.ParamsFoo(1, new RefStructArgument<ReadOnlySpan<string>>(_ => _.Length == 2 && _[0] == "b" && _[1] == "c"));
		// KnockOff: Cannot use (int, ReadOnlySpan<string>) in tuples for LastArgs tracking
		// The interface member is commented out to allow compilation of other tests
		/*
		var stub = new Stubs.IHaveParams();
		stub.Strict = true;
		stub.ParamsFoo.When((int a, ReadOnlySpan<string> b) => a == 1 && b.Length == 2 && b[0] == "b" && b[1] == "c").Call((a, b) => { });

		IHaveParams mock = stub;
		mock.ParamsFoo(1, "b", "c");

		stub.ParamsFoo.Verify(Called.Once);
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: params ReadOnlySpan<T> parameters")]
	public static void CreateMembersWithReadOnlySpanParamsNoVerification()
	{
		// Rocks: expectations.Setups.ParamsFoo(1, new());
		// KnockOff: Interface member removed due to ref struct limitation
		/*
		var stub = new Stubs.IHaveParams();
		stub.Strict = true;
		stub.ParamsFoo.Call((a, b) => { });

		IHaveParams mock = stub;
		mock.ParamsFoo(1, "b", "c");

		stub.ParamsFoo.Verify(Called.Once);
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: params ReadOnlySpan<T> parameters")]
	public static void MakeMembersWithReadOnlySpanParamsArgumentsSpecified()
	{
		// Rocks: var mock = new IHaveParamsMakeExpectations().Instance();
		// KnockOff: Interface member removed due to ref struct limitation
		/*
		var stub = new Stubs.IHaveParams();
		IHaveParams mock = stub;
		mock.ParamsFoo(1, "b", "c");
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #17: Multi-parameter indexers with params arrays - KnockOff fails to generate required interface methods (CS0535: missing ThenGet implementation)")]
	public static void CreateMembersWithParamsArgumentsSpecified()
	{
		// Rocks: expectations.Setups[1, new[] { "b" }].Gets().ReturnValue(returnValue);
		// KnockOff: Indexer with params array causes incomplete code generation
		/*
		var returnValue = 3;
		var stub = new Stubs.IHaveParams();
		stub.Strict = true;

		stub.Foo.When((int a, string[] b) => a == 1 && b.Length == 1 && b[0] == "b").Call((a, b) => { });
		stub.Indexer.Get((a, b) => (a == 1 && b.Length == 1 && b[0] == "b") ? returnValue : 0);

		IHaveParams mock = stub;
		mock.Foo(1, "b");
		var value = mock[1, "b"];

		Assert.That(value, Is.EqualTo(returnValue));
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #17: Multi-parameter indexers with params arrays")]
	public static void MakeMembersWithParamsArgumentsSpecified()
	{
		// Rocks: var mock = new IHaveParamsMakeExpectations().Instance();
		// KnockOff: Indexer removed due to generation bug
		/*
		var stub = new Stubs.IHaveParams();
		IHaveParams mock = stub;
		var value = mock[1, "b"];

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
			Assert.That(() => mock.Foo(1, "b"), Throws.Nothing);
		}
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #17: Multi-parameter indexers with params arrays")]
	public static void CreateMembersWithParamsArgumentsNotSpecified()
	{
		// Rocks: expectations.Setups[1, Array.Empty<string>()].Gets().ReturnValue(returnValue);
		// KnockOff: Indexer removed due to generation bug
		/*
		var returnValue = 3;
		var stub = new Stubs.IHaveParams();
		stub.Strict = true;

		stub.Foo.When((int a, string[] b) => a == 1 && b.Length == 0).Call((a, b) => { });
		stub.Indexer.Get((a, b) => (a == 1 && b.Length == 0) ? returnValue : 0);

		IHaveParams mock = stub;
		mock.Foo(1);
		var value = mock[1];

		Assert.That(value, Is.EqualTo(returnValue));
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #17: Multi-parameter indexers with params arrays")]
	public static void MakeMembersWithParamsArgumentsNotSpecified()
	{
		// Rocks: var mock = new IHaveParamsMakeExpectations().Instance();
		// KnockOff: Indexer removed due to generation bug
		/*
		var stub = new Stubs.IHaveParams();
		IHaveParams mock = stub;
		var value = mock[1];

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
			Assert.That(() => mock.Foo(1), Throws.Nothing);
		}
		*/
	}

	// The only test we can run - params arrays work fine in regular methods
	[Test]
	public static void ParamsArraysWorkInRegularMethods()
	{
		var stub = new Stubs.IHaveParams();
		stub.Strict = true;

		// Params arrays are passed as arrays in callbacks
		stub.Foo.When((int a, string[] b) => a == 1 && b.Length == 1 && b[0] == "test").Call((a, b) => { });

		IHaveParams mock = stub;
		mock.Foo(1, "test");

		stub.Foo.Verify(Called.Once);
	}
}
