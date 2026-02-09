using NUnit.Framework;
using KnockOff;

namespace Rocks.Analysis.IntegrationTests.InterfaceMethodVoidTestTypes;

public interface IInterfaceMethodVoid
{
	void NoParameters();
	void OneParameter(int a);
	void MultipleParameters(int a, string b);
}

[KnockOff<IInterfaceMethodVoid>]
internal static partial class InterfaceMethodVoidTests
{
	[Test]
	public static void CreateWithNoParameters()
	{
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.NoParameters.Call(() => { }).Verifiable();

		IInterfaceMethodVoid mock = stub;
		mock.NoParameters();

		stub.Verify();
	}

	[Test]
	public static void MakeWithNoParameters()
	{
		var stub = new Stubs.IInterfaceMethodVoid();
		IInterfaceMethodVoid mock = stub;

		Assert.That(mock.NoParameters, Throws.Nothing);
	}

	[Test]
	public static void CreateWithNoParametersMultipleCalls()
	{
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.NoParameters.Call(() => { }).Verifiable(Called.Exactly(2));

		IInterfaceMethodVoid mock = stub;
		mock.NoParameters();
		mock.NoParameters();

		stub.Verify();
	}

	[Test]
	public static void CreateWithNoParametersMultipleCallsNotMet()
	{
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.NoParameters.Call(() => { }).Verifiable(Called.Exactly(2));

		IInterfaceMethodVoid mock = stub;
		mock.NoParameters();

		Assert.That(stub.Verify, Throws.TypeOf<KnockOff.VerificationException>());
	}

	[Test]
	public static void CreateWithNoParametersAndCallback()
	{
		var wasCallbackInvoked = false;

		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.NoParameters.Call(() => wasCallbackInvoked = true).Verifiable();

		IInterfaceMethodVoid mock = stub;
		mock.NoParameters();

		stub.Verify();
		Assert.That(wasCallbackInvoked, Is.True);
	}

	[Test]
	public static void CreateWithNoParametersNoExpectationSet()
	{
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);

		IInterfaceMethodVoid mock = stub;

		Assert.That(mock.NoParameters, Throws.TypeOf<StubException>());
	}

	[Test]
	public static void CreateWithNoParametersExpectationsNotMet()
	{
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.NoParameters.Call(() => { }).Verifiable();

		IInterfaceMethodVoid mock = stub;

		Assert.That(stub.Verify, Throws.TypeOf<KnockOff.VerificationException>());
	}

	[Test]
	public static void CreateWithOneParameter()
	{
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.OneParameter.When(3).Call((a) => { }).Verifiable();

		IInterfaceMethodVoid mock = stub;
		mock.OneParameter(3);

		stub.Verify();
	}

	[Test]
	public static void MakeWithOneParameter()
	{
		var stub = new Stubs.IInterfaceMethodVoid();
		IInterfaceMethodVoid mock = stub;

		Assert.That(() => mock.OneParameter(3), Throws.Nothing);
	}

	[Test]
	public static void CreateWithOneParameterWithCallback()
	{
		var aValue = 0;
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.OneParameter.When(3).Call(a => aValue = a).Verifiable();

		IInterfaceMethodVoid mock = stub;
		mock.OneParameter(3);

		stub.Verify();
		Assert.That(aValue, Is.EqualTo(3));
	}

	[Test]
	public static void CreateWithOneParameterArgExpectationNotMet()
	{
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.OneParameter.When(3).Call((a) => { }).Verifiable();

		IInterfaceMethodVoid mock = stub;

		Assert.That(() => mock.OneParameter(1), Throws.TypeOf<StubException>());
	}

	[Test]
	public static void CreateWithMultipleParameters()
	{
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.MultipleParameters.When(3, "b").Call((a, b) => { }).Verifiable();

		IInterfaceMethodVoid mock = stub;
		mock.MultipleParameters(3, "b");

		stub.Verify();
	}

	[Test]
	public static void MakeWithMultipleParameters()
	{
		var stub = new Stubs.IInterfaceMethodVoid();
		IInterfaceMethodVoid mock = stub;

		Assert.That(() => mock.MultipleParameters(3, "b"), Throws.Nothing);
	}

	[Test]
	public static void CreateWithMultipleParametersWithCallback()
	{
		var aValue = 0;
		var bValue = string.Empty;
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.MultipleParameters.When(3, "b").Call((a, b) => (aValue, bValue) = (a, b)).Verifiable();

		IInterfaceMethodVoid mock = stub;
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
		var stub = new Stubs.IInterfaceMethodVoid(strict: true);
		stub.MultipleParameters.When(3, "b").Call((a, b) => { }).Verifiable();

		IInterfaceMethodVoid mock = stub;

		Assert.That(() => mock.MultipleParameters(3, "a"), Throws.TypeOf<StubException>());
	}
}
