using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.RefStructTestTypes;

// KNOCKOFF GAP #16: All interfaces in this file use Span<T> (a ref struct) in parameters and/or
// return types. KnockOff's architecture uses tuples for LastArgs tracking, and ref structs cannot
// be used in tuples (CS9244). Adding [KnockOff<T>] for any of these interfaces causes build failure.

#pragma warning disable IDE0305

public interface IHaveInAndOutSpan
{
	Span<int> Foo(Span<int> values);
	Span<byte> Values { get; set; }
}

public interface IReturnSpan
{
	Span<int> GetRandomData();
	Span<byte> Values { get; }
}

public interface IHaveSpan
{
	void Foo(Span<int> values);
	void Bar<T>(Span<T> values);
}

public interface IHaveScoped
{
	Span<int> Foo(scoped Span<int> values);
}

internal static class RefStructTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> (ref struct) parameters/returns — KnockOff uses tuples for LastArgs tracking which cannot contain ref structs (CS9244)")]
	public static void CreateScoped()
	{
		// IHaveScoped: Span<int> Foo(scoped Span<int> values)
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void MakeScoped()
	{
		// IHaveScoped
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void CreateInAndOut()
	{
		// IHaveInAndOutSpan: Span<int> Foo(Span<int> values) + Span<byte> Values { get; set; }
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void MakeInAndOut()
	{
		// IHaveInAndOutSpan
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void CreateWithReturnValues()
	{
		// IReturnSpan: Span<int> GetRandomData() + Span<byte> Values { get; }
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void MakeWithReturnValues()
	{
		// IReturnSpan
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void CreateWithSpanOfInt()
	{
		// IHaveSpan: void Foo(Span<int> values)
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void MakeWithSpanOfInt()
	{
		// IHaveSpan
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void CreateWithSpanOfIntAndValidation()
	{
		// IHaveSpan: void Foo(Span<int> values) with validation
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void CreateWithSpanOfT()
	{
		// IHaveSpan: void Bar<T>(Span<T> values)
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void MakeWithSpanOfT()
	{
		// IHaveSpan
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: Span<T> ref struct")]
	public static void CreateWithSpanOfTAndValidation()
	{
		// IHaveSpan: void Bar<T>(Span<T> values) with validation
	}
}
