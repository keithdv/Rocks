using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.ArgTestTypes;

public interface IHaveArgument
{
	void Foo(int a);
	void Bar(int a = 3);
	string this[int a] { get; set; }
}

[KnockOff<IHaveArgument>]
internal static partial class ArgTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #6: Rocks-specific null arg validation — expectations.Setups[null!] throws, not applicable to KnockOff")]
	public static void DeclareArgumentFromIndexerWithNull()
	{
		// Rocks: Assert.That(() => expectations.Setups[null!], Throws.TypeOf<ArgumentNullException>());
		// KnockOff doesn't wrap args in this way — no equivalent test.
	}

	[Test]
	[Ignore("KNOCKOFF GAP #6: Rocks-specific null arg validation — expectations.Setups.Foo(null!) throws, not applicable to KnockOff")]
	public static void DeclareArgumentFromMethodWithNull()
	{
		// Rocks: Assert.That(() => expectations.Setups.Foo(null!), Throws.TypeOf<ArgumentNullException>());
		// KnockOff doesn't wrap args in this way — no equivalent test.
	}

	[Test]
	public static void DeclareArgumentWithValue()
	{
		var stub = new Stubs.IHaveArgument();
		stub.Strict = true;
		stub.Foo.When(3).Call((a) => { });

		IHaveArgument mock = stub;
		mock.Foo(3);

		stub.Foo.Verify(Called.Once);
	}

	[Test]
	public static void DeclareArgumentWithIs()
	{
		var stub = new Stubs.IHaveArgument();
		stub.Strict = true;
		stub.Foo.When(3).Call((a) => { });

		IHaveArgument mock = stub;
		mock.Foo(3);

		stub.Foo.Verify(Called.Once);
	}

	[Test]
	public static void DeclareArgumentWithAny()
	{
		var stub = new Stubs.IHaveArgument();
		stub.Strict = true;
		stub.Foo.Call((a) => { });

		IHaveArgument mock = stub;
		mock.Foo(3);

		stub.Foo.Verify(Called.Once);
	}

	[Test]
	public static void DeclareArgumentWithValidate()
	{
		var stub = new Stubs.IHaveArgument();
		stub.Strict = true;
		stub.Foo.When(_ => _ is > 20 and < 30).Call((a) => { });

		IHaveArgument mock = stub;
		mock.Foo(25);

		stub.Foo.Verify(Called.Once);
	}

	[Test]
	public static void DeclareArgumentWithDefault()
	{
		var stub = new Stubs.IHaveArgument();
		stub.Strict = true;
		stub.Bar.When(3).Call((a) => { });

		IHaveArgument mock = stub;
		mock.Bar(3);

		stub.Bar.Verify(Called.Once);
	}
}