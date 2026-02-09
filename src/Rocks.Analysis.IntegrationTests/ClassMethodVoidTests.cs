using NUnit.Framework;
using KnockOff;

namespace Rocks.Analysis.IntegrationTests.ClassMethodVoidTestTypes;

public class MethodVoidTests
{
	public virtual void NoParameters() { }
	public virtual void OneParameter(int a) { }
	public virtual void MultipleParameters(int a, string b) { }
}

[KnockOff<MethodVoidTests>]
internal static partial class ClassMethodVoidTests
{
	[Test]
	public static void CreateWithNoParameters()
	{
		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.NoParameters.Call(() => { }).Verifiable();

		var mock = stub.Object;
		mock.NoParameters();

		stub.Verify();
	}

	[Test]
	public static void MakeWithNoParameters()
	{
		var stub = new Stubs.MethodVoidTests();
		var mock = stub.Object;

		Assert.That(mock.NoParameters, Throws.Nothing);
	}

	[Test]
	public static void CreateWithNoParametersMultipleCalls()
	{
		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.NoParameters.Call(() => { }).Verifiable(Called.Exactly(2));

		var mock = stub.Object;
		mock.NoParameters();
		mock.NoParameters();

		stub.Verify();
	}

	[Test]
	public static void CreateWithNoParametersMultipleCallsNotMet()
	{
		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.NoParameters.Call(() => { }).Verifiable(Called.Exactly(2));

		var mock = stub.Object;
		mock.NoParameters();

		Assert.That(stub.Verify, Throws.TypeOf<KnockOff.VerificationException>());
	}

	[Test]
	public static void CreateWithNoParametersAndCallback()
	{
		var wasCallbackInvoked = false;

		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.NoParameters.Call(() => wasCallbackInvoked = true).Verifiable();

		var mock = stub.Object;
		mock.NoParameters();

		stub.Verify();
		Assert.That(wasCallbackInvoked, Is.True);
	}

	[Test]
	public static void CreateWithNoParametersNoExpectationSet()
	{
		var stub = new Stubs.MethodVoidTests();
		// Don't use strict mode - we want to call base implementation for unconfigured virtual methods

		var mock = stub.Object;

		// Virtual methods call base implementation when not configured (loose mode)
		Assert.That(mock.NoParameters, Throws.Nothing);
	}

	[Test]
	public static void CreateWithNoParametersExpectationsNotMet()
	{
		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.NoParameters.Call(() => { }).Verifiable();

		var mock = stub.Object;

		Assert.That(stub.Verify, Throws.TypeOf<KnockOff.VerificationException>());
	}

	[Test]
	public static void CreateWithOneParameter()
	{
		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.OneParameter.When(3).Call((a) => { }).Verifiable();

		var mock = stub.Object;
		mock.OneParameter(3);

		stub.Verify();
	}

	[Test]
	public static void MakeWithOneParameter()
	{
		var stub = new Stubs.MethodVoidTests();
		var mock = stub.Object;

		Assert.That(() => mock.OneParameter(3), Throws.Nothing);
	}

	[Test]
	public static void CreateWithOneParameterWithCallback()
	{
		var aValue = 0;
		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.OneParameter.When(3).Call(a => aValue = a).Verifiable();

		var mock = stub.Object;
		mock.OneParameter(3);

		stub.Verify();
		Assert.That(aValue, Is.EqualTo(3));
	}

	[Test]
	public static void CreateWithOneParameterArgExpectationNotMet()
	{
		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.OneParameter.When(3).Call((a) => { }).Verifiable();

		var mock = stub.Object;

		Assert.That(() => mock.OneParameter(1), Throws.TypeOf<StubException>());
	}

	[Test]
	public static void CreateWithMultipleParameters()
	{
		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.MultipleParameters.When(3, "b").Call((a, b) => { }).Verifiable();

		var mock = stub.Object;
		mock.MultipleParameters(3, "b");

		stub.Verify();
	}

	[Test]
	public static void MakeWithMultipleParameters()
	{
		var stub = new Stubs.MethodVoidTests();
		var mock = stub.Object;

		Assert.That(() => mock.MultipleParameters(3, "b"), Throws.Nothing);
	}

	[Test]
	public static void CreateWithMultipleParametersWithCallback()
	{
		var aValue = 0;
		var bValue = string.Empty;
		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.MultipleParameters.When(3, "b").Call((a, b) => (aValue, bValue) = (a, b)).Verifiable();

		var mock = stub.Object;
		mock.MultipleParameters(3, "b");

		stub.Verify();
		using (Assert.EnterMultipleScope())
		{
			Assert.That(aValue, Is.EqualTo(3));
			Assert.That(bValue, Is.EqualTo("b"));
		}
	}

	[Test]
	public static void CreateWithMultipleParametersArgExpectationNotMet()
	{
		var stub = new Stubs.MethodVoidTests();
		stub.Strict();
		stub.MultipleParameters.When(3, "b").Call((a, b) => { }).Verifiable();

		var mock = stub.Object;

		Assert.That(() => mock.MultipleParameters(3, "a"), Throws.TypeOf<StubException>());
	}
}
