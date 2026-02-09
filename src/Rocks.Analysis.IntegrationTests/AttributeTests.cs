#define NEVER

using KnockOff;
using NUnit.Framework;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Rocks.Analysis.IntegrationTests.AttributeTestTypes;

public abstract class UsingMemberNotNullWhen
{
	protected string? Connection { get; set; }

	[MemberNotNullWhen(true, nameof(Connection))]
	public virtual bool IsConnectionProvided => this.Connection is not null;
}

public interface ITense
{
	[UnscopedRef]
	ReadOnlySpan<nint> Lengths { get; }
}

public class NotNullIfNotCases
{
	[return: NotNullIfNotNull(nameof(node))]
	public virtual object? VisitMethod(object? node) => default;
}

public class ConventionDispatcher
{
	[Conditional("NEVER")]
	public virtual void AssertNoScope() { }
}

// KNOCKOFF GAP #16: ITense has ReadOnlySpan<nint> property return — ref structs cannot be
// used in KnockOff's tuple-based LastArgs tracking (CS9244).
// Only [KnockOff<ITense>] is excluded to avoid generator errors.

[KnockOff<UsingMemberNotNullWhen>]
[KnockOff<NotNullIfNotCases>]
[KnockOff<ConventionDispatcher>]
internal static partial class AttributeTests
{
	[Test]
	public static void CreateWithMemberNotNullWhen()
	{
		var stub = new Stubs.UsingMemberNotNullWhen();
		stub.IsConnectionProvided.Get(true);

		UsingMemberNotNullWhen mock = stub.Object;
		_ = mock.IsConnectionProvided;
	}

	[Test]
	public static void MakeWithMemberNotNullWhen()
	{
		var stub = new Stubs.UsingMemberNotNullWhen();
		UsingMemberNotNullWhen mock = stub.Object;
		_ = mock.IsConnectionProvided;
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: ITense has ReadOnlySpan<nint> property — ref structs in tuples cause CS9244")]
	public static void CreateWithUnscopedRef()
	{
		// Rocks: expectations.Setups.Lengths.Gets().ReturnValue(() => []);
		// KnockOff: Cannot add [KnockOff<ITense>] because ReadOnlySpan<nint> causes CS9244
		/*
		var stub = new Stubs.ITense();
		stub.Lengths.Get(() => []);
		ITense mock = stub;
		_ = mock.Lengths;
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #16: ITense has ReadOnlySpan<nint> property — ref structs in tuples cause CS9244")]
	public static void MakeWithUnscopedRef()
	{
		// Rocks: new ITenseMakeExpectations().Instance()
		// KnockOff: Cannot add [KnockOff<ITense>] because ReadOnlySpan<nint> causes CS9244
		/*
		ITense mock = new Stubs.ITense();
		_ = mock.Lengths;
		*/
	}

	[Test]
	public static void CreateWithNotNullIfNotNull()
	{
		var node = new object();
		var result = new object();

		var stub = new Stubs.NotNullIfNotCases();
		stub.VisitMethod.When(node).Return(result);

		NotNullIfNotCases mock = stub.Object;
		var mockResult = mock.VisitMethod(node);

		Assert.That(mockResult, Is.SameAs(result));
	}

	[Test]
	public static void CreateWithConditional()
	{
		var stub = new Stubs.ConventionDispatcher();
		stub.AssertNoScope.Call(() => { }).Verifiable();

		ConventionDispatcher mock = stub.Object;
		mock.AssertNoScope();

		stub.Verify();
	}
}
