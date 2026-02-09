using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.InterfaceMethodReturnTestTypes;

public interface IInterfaceMethodReturn
{
	int NoParameters();
	int OneParameter(int a);
	int MultipleParameters(int a, string b);
}

[KnockOff<IInterfaceMethodReturn>]
internal static partial class InterfaceMethodReturnTests
{
	[Test]
	public static void CreateWithNoParameters()
	{
		var stub = new Stubs.IInterfaceMethodReturn(strict: true);
		stub.NoParameters.Return(default(int));

		IInterfaceMethodReturn mock = stub;
		var value = mock.NoParameters();

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeWithNoParameters()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		IInterfaceMethodReturn mock = stub;
		var value = mock.NoParameters();

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithNoParametersWithReturn()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.NoParameters.Return(3);

		IInterfaceMethodReturn mock = stub;
		var value = mock.NoParameters();

		Assert.That(value, Is.EqualTo(3));
	}

	[Test]
	public static void MakeWithNoParametersWithReturn()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		IInterfaceMethodReturn mock = stub;
		var value = mock.NoParameters();

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithNoParametersMultipleCalls()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.NoParameters.Return(default(int));

		IInterfaceMethodReturn mock = stub;
		mock.NoParameters();
		mock.NoParameters();

		stub.NoParameters.Verify(Called.Exactly(2));
	}

	[Test]
	public static void CreateWithNoParametersMultipleCallsNotMet()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.NoParameters.Return(default(int)).Verifiable(Called.Exactly(2));

		IInterfaceMethodReturn mock = stub;
		mock.NoParameters();

		Assert.That(stub.Verify, Throws.TypeOf<KnockOff.VerificationException>());
	}

	[Test]
	public static void CreateWithNoParametersAndCallback()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.NoParameters.Return(() => 3);

		IInterfaceMethodReturn mock = stub;
		var value = mock.NoParameters();

		Assert.That(value, Is.EqualTo(3));
	}

	[Test]
	public static void CreateWithNoParametersNoExpectationSet()
	{
		var stub = new Stubs.IInterfaceMethodReturn(strict: true);

		IInterfaceMethodReturn chunk = stub;

		Assert.That(chunk.NoParameters, Throws.TypeOf<StubException>());
	}

	[Test]
	public static void CreateWithNoParametersExpectationsNotMet()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.NoParameters.Return(default(int)).Verifiable();

		IInterfaceMethodReturn _ = stub;

		Assert.That(stub.Verify, Throws.TypeOf<KnockOff.VerificationException>());
	}

	[Test]
	public static void CreateWithOneParameter()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.OneParameter.When(3).Return(default(int));

		IInterfaceMethodReturn mock = stub;
		var value = mock.OneParameter(3);

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeWithOneParameter()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		IInterfaceMethodReturn mock = stub;
		var value = mock.OneParameter(3);

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithOneParameterWithReturn()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.OneParameter.When(3).Return(3);

		IInterfaceMethodReturn mock = stub;
		var value = mock.OneParameter(3);

		Assert.That(value, Is.EqualTo(3));
	}

	[Test]
	public static void MakeWithOneParameterWithReturn()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		IInterfaceMethodReturn mock = stub;
		var value = mock.OneParameter(3);

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithOneParameterWithCallback()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.OneParameter.Return(_ => 3);

		IInterfaceMethodReturn mock = stub;
		var value = mock.OneParameter(3);

		Assert.That(value, Is.EqualTo(3));
	}

	[Test]
	public static void CreateWithOneParameterArgExpectationNotMet()
	{
		var stub = new Stubs.IInterfaceMethodReturn(strict: true);
		stub.OneParameter.When(3).Return(default(int));

		IInterfaceMethodReturn mock = stub;

		Assert.That(() => mock.OneParameter(1), Throws.TypeOf<StubException>());
	}

	[Test]
	public static void CreateWithMultipleParameters()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.MultipleParameters.When(3, "b").Return(default(int));

		IInterfaceMethodReturn mock = stub;
		var value = mock.MultipleParameters(3, "b");

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeWithMultipleParameters()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		IInterfaceMethodReturn mock = stub;
		var value = mock.MultipleParameters(3, "b");

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithMultipleParametersWithReturn()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.MultipleParameters.When(3, "b").Return(3);

		IInterfaceMethodReturn mock = stub;
		var value = mock.MultipleParameters(3, "b");

		Assert.That(value, Is.EqualTo(3));
	}

	[Test]
	public static void MakeWithMultipleParametersWithReturn()
	{
		var stub = new Stubs.IInterfaceMethodReturn();
		IInterfaceMethodReturn mock = stub;
		var value = mock.MultipleParameters(3, "b");

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithMultipleParametersWithCallback()
	{
		var aValue = 0;
		var bValue = string.Empty;
		var stub = new Stubs.IInterfaceMethodReturn();
		stub.MultipleParameters.Return((a, b) =>
		{
			(aValue, bValue) = (a, b);
			return 3;
		});

		IInterfaceMethodReturn mock = stub;
		var value = mock.MultipleParameters(3, "b");

		using (Assert.EnterMultipleScope())
		{
			Assert.That(aValue, Is.EqualTo(3));
			Assert.That(bValue, Is.EqualTo("b"));
			Assert.That(value, Is.EqualTo(3));
		}
	}

	[Test]
	public static void CreateWithMultipleParametersArgExpectationNotMet()
	{
		var stub = new Stubs.IInterfaceMethodReturn(strict: true);
		stub.MultipleParameters.When(3, "b").Return(default(int));

		IInterfaceMethodReturn mock = stub;

		Assert.That(() => mock.MultipleParameters(3, "a"), Throws.TypeOf<StubException>());
	}
}
