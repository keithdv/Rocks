using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.RockContextTestTypes;

public interface IContextural
{
	void DoStuff();
	void DoOtherStuff();
}

[KnockOff<IContextural>]
internal static partial class RockContextTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #22: No RockContext auto-verify — Rocks uses 'using var context = new RockContext()' to auto-verify all mocks on disposal. KnockOff has no equivalent scope-based verification.")]
	public static void CauseExpectationAndVerificationExceptions()
	{
		// Rocks: mock.DoStuff() throws ExpectationException because DoStuff was not set up.
		// The context disposal then throws VerificationException for DoOtherStuff (set up but never called).
		// KnockOff: In strict mode, calling unconfigured DoStuff throws StubException. But there's no
		// auto-verification context to also flag DoOtherStuff as unfulfilled.
		/*
		var stub = new Stubs.IContextural();
		stub.Strict = true;
		stub.DoOtherStuff.Call(() => { }).Verifiable();

		IContextural mock = stub;
		Assert.That(() =>
		{
			mock.DoStuff(); // Should throw StubException (unconfigured in strict mode)
		}, Throws.TypeOf<KnockOff.StubException>());
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #22: No RockContext auto-verify — KnockOff has no scope-based verification that throws on disposal")]
	public static void CausesVerificationException()
	{
		// Rocks: DoStuff and DoOtherStuff are set up. Only DoStuff is called.
		// Context disposal throws VerificationException because DoOtherStuff was never called.
		// KnockOff: Must manually call stub.Verify() which throws VerificationException.
		/*
		var stub = new Stubs.IContextural();
		stub.Strict = true;
		stub.DoStuff.Call(() => { }).Verifiable();
		stub.DoOtherStuff.Call(() => { }).Verifiable();

		IContextural mock = stub;
		mock.DoStuff();
		// DoOtherStuff never called
		Assert.That(() => stub.Verify(), Throws.TypeOf<KnockOff.VerificationException>());
		*/
	}

	[Test]
	public static void CallbackCausesException()
	{
		var stub = new Stubs.IContextural();
		stub.Strict = true;
		stub.DoStuff.Call(() => throw new NotImplementedException());

		IContextural mock = stub;
		Assert.That(() => mock.DoStuff(), Throws.TypeOf<NotImplementedException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #22: No RockContext auto-verify — test relies on RockContext disposal catching callback exception AND verification failure together")]
	public static void CallbackCausesExceptionAndVerificationFails()
	{
		// Rocks: DoStuff callback throws NotImplementedException. DoOtherStuff is set up but never called.
		// Context disposal sees both the callback exception AND the verification failure, wraps in VerificationException.
		// KnockOff: Can reproduce callback exception but no auto-verification on scope exit.
		/*
		var stub = new Stubs.IContextural();
		stub.Strict = true;
		stub.DoStuff.Call(() => throw new NotImplementedException());
		stub.DoOtherStuff.Call(() => { }).Verifiable();

		IContextural mock = stub;
		Assert.That(() =>
		{
			mock.DoStuff();
		}, Throws.TypeOf<NotImplementedException>());
		// No auto-verify on scope exit in KnockOff
		*/
	}
}
