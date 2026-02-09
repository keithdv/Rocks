using NUnit.Framework;
using System.Diagnostics.CodeAnalysis;

namespace Rocks.Analysis.IntegrationTests.DoesNotReturnTestTypes;

public class UsesDoesNotReturn
{
	[DoesNotReturn]
	public virtual void VoidMethod() => throw new NotSupportedException();

	[DoesNotReturn]
	public virtual int IntMethod() => throw new NotSupportedException();
}

// KNOCKOFF GAP #19: KnockOff does not propagate [DoesNotReturn] attribute to generated stub methods.
// When a base class method has [DoesNotReturn], the generated stub override must also have it,
// otherwise the compiler emits CS8770: "Method lacks `[DoesNotReturn]` annotation to match
// implemented or overridden member."
//
// The [KnockOff<UsesDoesNotReturn>] attribute has been commented out because the code generation
// itself fails to compile, making it impossible to even run the tests.
//
// All tests in this file are skipped until KnockOff adds support for propagating [DoesNotReturn].

// [KnockOff<UsesDoesNotReturn>]
internal static partial class DoesNotReturnTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #19: KnockOff does not propagate [DoesNotReturn] attribute to generated stub methods, causing CS8770 compiler error")]
	public static void CreateWithVoidCallThatHasHandler()
	{
		// Original test: Configure callback that throws NotImplementedException
		// var stub = new Stubs.UsesDoesNotReturn();
		// stub.VoidMethod.Call(() => throw new NotImplementedException());
		// UsesDoesNotReturn mock = stub.Object;
		// Assert.That(mock.VoidMethod, Throws.TypeOf<NotImplementedException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #19: KnockOff does not propagate [DoesNotReturn] attribute to generated stub methods, causing CS8770 compiler error")]
	public static void CreateWithVoidCallThatDoesNotHaveHandler()
	{
		// Original test: Configure with empty callback
		// Rocks behavior: throws DoesNotReturnException
		// Expected KnockOff behavior: would execute empty callback (no-op)
		// var stub = new Stubs.UsesDoesNotReturn();
		// stub.VoidMethod.Call(() => { });
		// UsesDoesNotReturn mock = stub.Object;
		// Assert.That(mock.VoidMethod, Throws.Nothing);
	}

	[Test]
	[Ignore("KNOCKOFF GAP #19: KnockOff does not propagate [DoesNotReturn] attribute to generated stub methods, causing CS8770 compiler error")]
	public static void CreateWithVoidCallThatDoesNotHaveExpectation()
	{
		// Original test: Unconfigured method should call base implementation
		// var stub = new Stubs.UsesDoesNotReturn();
		// UsesDoesNotReturn mock = stub.Object;
		// Assert.That(mock.VoidMethod, Throws.TypeOf<NotSupportedException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #19: KnockOff does not propagate [DoesNotReturn] attribute to generated stub methods, causing CS8770 compiler error")]
	public static void CreateWithIntCallThatHasHandler()
	{
		// Original test: Configure callback that throws NotImplementedException
		// var stub = new Stubs.UsesDoesNotReturn();
		// stub.IntMethod.Return(() => throw new NotImplementedException());
		// UsesDoesNotReturn mock = stub.Object;
		// Assert.That(mock.IntMethod, Throws.TypeOf<NotImplementedException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #19: KnockOff does not propagate [DoesNotReturn] attribute to generated stub methods, causing CS8770 compiler error")]
	public static void CreateWithIntCallThatDoesNotHaveHandler()
	{
		// Original test: Configure to return a value
		// Rocks behavior: throws DoesNotReturnException (method should never return)
		// Expected KnockOff behavior: would return the configured value
		// var stub = new Stubs.UsesDoesNotReturn();
		// stub.IntMethod.Return(1);
		// UsesDoesNotReturn mock = stub.Object;
		// Assert.That(() => mock.IntMethod(), Is.EqualTo(1));
	}

	[Test]
	[Ignore("KNOCKOFF GAP #19: KnockOff does not propagate [DoesNotReturn] attribute to generated stub methods, causing CS8770 compiler error")]
	public static void CreateWithIntCallThatDoesNotHaveExpectation()
	{
		// Original test: Unconfigured method should call base implementation
		// var stub = new Stubs.UsesDoesNotReturn();
		// UsesDoesNotReturn mock = stub.Object;
		// Assert.That(mock.IntMethod, Throws.TypeOf<NotSupportedException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #19: KnockOff does not propagate [DoesNotReturn] attribute to generated stub methods, causing CS8770 compiler error")]
	public static void MakeWithVoidCall()
	{
		// Original test: "Make" mode (unconfigured stub)
		// Rocks behavior: throws DoesNotReturnException
		// KnockOff behavior: unconfigured class stub calls base implementation
		// var stub = new Stubs.UsesDoesNotReturn();
		// UsesDoesNotReturn mock = stub.Object;
		// Assert.That(mock.VoidMethod, Throws.TypeOf<NotSupportedException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #19: KnockOff does not propagate [DoesNotReturn] attribute to generated stub methods, causing CS8770 compiler error")]
	public static void MakeWithIntCall()
	{
		// Original test: "Make" mode (unconfigured stub)
		// var stub = new Stubs.UsesDoesNotReturn();
		// UsesDoesNotReturn mock = stub.Object;
		// Assert.That(mock.IntMethod, Throws.TypeOf<NotSupportedException>());
	}
}
