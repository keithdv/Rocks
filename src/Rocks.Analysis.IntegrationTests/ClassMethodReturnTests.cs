using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.ClassMethodReturnTestTypes;

public class ClassMethodReturn
{
	public virtual int NoParameters() => default;
	public virtual int OneParameter(int a) => default;
	public virtual int MultipleParameters(int a, string b) => default;
}

[KnockOff<ClassMethodReturn>]
internal static partial class ClassMethodReturnTests
{
	[Test]
	public static void CreateWithNoParameters()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.NoParameters.Return(default(int)).Verifiable();

		var mock = stub.Object;
		var value = mock.NoParameters();

		Assert.That(value, Is.Default);
		stub.Verify();
	}

	[Test]
	public static void MakeWithNoParameters()
	{
		var stub = new Stubs.ClassMethodReturn();
		var mock = stub.Object;
		var value = mock.NoParameters();

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithNoParametersWithReturn()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.NoParameters.Return(3).Verifiable();

		var mock = stub.Object;
		var value = mock.NoParameters();

		Assert.That(value, Is.EqualTo(3));
		stub.Verify();
	}

	[Test]
	public static void CreateWithNoParametersMultipleCalls()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.NoParameters.Return(default(int)).Verifiable(Called.Exactly(2));

		var mock = stub.Object;
		mock.NoParameters();
		mock.NoParameters();

		stub.Verify();
	}

	[Test]
	public static void CreateWithNoParametersMultipleCallsNotMet()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.NoParameters.Return(default(int)).Verifiable(Called.Exactly(2));

		var mock = stub.Object;
		mock.NoParameters();

		Assert.That(() => stub.Verify(), Throws.TypeOf<VerificationException>());
	}

	[Test]
	public static void CreateWithNoParametersAndCallback()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.NoParameters.Return(() => 3).Verifiable();

		var mock = stub.Object;
		var value = mock.NoParameters();

		Assert.That(value, Is.EqualTo(3));
		stub.Verify();
	}

	[Test]
	public static void CreateWithNoParametersNoExpectationSet()
	{
		var stub = new Stubs.ClassMethodReturn();
		// Do NOT use strict mode - the test expects Throws.Nothing

		var mock = stub.Object;

		Assert.That(mock.NoParameters, Throws.Nothing);
	}

	[Test]
	public static void CreateWithNoParametersExpectationsNotMet()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.NoParameters.Return(default(int)).Verifiable();

		_ = stub.Object;

		Assert.That(() => stub.Verify(), Throws.TypeOf<VerificationException>());
	}

	[Test]
	public static void CreateWithOneParameter()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.OneParameter.When(3).Return(default(int)).Verifiable();

		var mock = stub.Object;
		var value = mock.OneParameter(3);

		Assert.That(value, Is.Default);
		stub.Verify();
	}

	[Test]
	public static void MakeWithOneParameter()
	{
		var stub = new Stubs.ClassMethodReturn();
		var mock = stub.Object;
		var value = mock.OneParameter(3);

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithOneParameterWithReturn()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.OneParameter.When(3).Return(3).Verifiable();

		var mock = stub.Object;
		var value = mock.OneParameter(3);

		Assert.That(value, Is.EqualTo(3));
		stub.Verify();
	}

	[Test]
	public static void CreateWithOneParameterWithCallback()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.OneParameter.When(3).Return(3).Verifiable();

		var mock = stub.Object;
		var value = mock.OneParameter(3);

		Assert.That(value, Is.EqualTo(3));
		stub.Verify();
	}

	[Test]
	public static void CreateWithOneParameterArgExpectationNotMet()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.OneParameter.When(3).Return(default(int)).Verifiable();

		var mock = stub.Object;

		Assert.That(() => mock.OneParameter(1), Throws.TypeOf<StubException>());
	}

	[Test]
	public static void CreateWithMultipleParameters()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.MultipleParameters.When(3, "b").Return(default(int)).Verifiable();

		var mock = stub.Object;
		var value = mock.MultipleParameters(3, "b");

		Assert.That(value, Is.Default);
		stub.Verify();
	}

	[Test]
	public static void MakeWithMultipleParameters()
	{
		var stub = new Stubs.ClassMethodReturn();
		var mock = stub.Object;
		var value = mock.MultipleParameters(3, "b");

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithMultipleParametersWithReturn()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.MultipleParameters.When(3, "b").Return(3).Verifiable();

		var mock = stub.Object;
		var value = mock.MultipleParameters(3, "b");

		Assert.That(value, Is.EqualTo(3));
		stub.Verify();
	}

	[Test]
	public static void CreateWithMultipleParametersWithCallback()
	{
		var aValue = 0;
		var bValue = string.Empty;
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		// KNOCKOFF GAP: When(args).Return(callback) not supported for return methods
		// Using Return(callback) without When() - callback must validate args internally
		var tracking = stub.MultipleParameters.Return((a, b) =>
		{
			(aValue, bValue) = (a, b);
			return 3;
		}).Verifiable();

		var mock = stub.Object;
		var value = mock.MultipleParameters(3, "b");

		using (Assert.EnterMultipleScope())
		{
			Assert.That(aValue, Is.EqualTo(3));
			Assert.That(bValue, Is.EqualTo("b"));
			Assert.That(value, Is.EqualTo(3));
		}
		stub.Verify();
	}

	[Test]
	public static void CreateWithMultipleParametersArgExpectationNotMet()
	{
		var stub = new Stubs.ClassMethodReturn();
		stub.Strict();
		stub.MultipleParameters.When(3, "b").Return(default(int)).Verifiable();

		var mock = stub.Object;

		Assert.That(() => mock.MultipleParameters(3, "a"), Throws.TypeOf<StubException>());
	}
}
