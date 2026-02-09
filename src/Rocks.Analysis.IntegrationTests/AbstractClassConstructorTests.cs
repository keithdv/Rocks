using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.AbstractClassConstructorTestTypes;

#pragma warning disable CA1012 // Abstract types should not have public constructors
internal abstract class AbstractClassConstructor
#pragma warning restore CA1012 // Abstract types should not have public constructors
{
	protected AbstractClassConstructor(string stringData) =>
		this.StringData = stringData;
	public AbstractClassConstructor(int intData) =>
		this.IntData = intData;

	public abstract int NoParameters();

	public int IntData { get; }
	public string? StringData { get; }
}

[KnockOff<AbstractClassConstructor>]
internal static partial class AbstractClassConstructorTests
{
	[Test]
	public static void CreateWithNoParametersAndPublicConstructor()
	{
		var stub = new Stubs.AbstractClassConstructor(3);
		stub.NoParameters.Return(0);

		AbstractClassConstructor mock = stub.Object;
		var value = mock.NoParameters();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(mock.IntData, Is.EqualTo(3));
			Assert.That(mock.StringData, Is.Null);
		}
	}

	[Test]
	public static void MakeWithNoParametersAndPublicConstructor()
	{
		var stub = new Stubs.AbstractClassConstructor(3);

		AbstractClassConstructor mock = stub.Object;
		var value = mock.NoParameters();

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithNoParametersAndProtectedConstructor()
	{
		var stub = new Stubs.AbstractClassConstructor("b");
		stub.NoParameters.Return(0);

		AbstractClassConstructor mock = stub.Object;
		var value = mock.NoParameters();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(mock.IntData, Is.Default);
			Assert.That(mock.StringData, Is.EqualTo("b"));
		}
	}

	[Test]
	public static void MakeWithNoParametersAndProtectedConstructor()
	{
		var stub = new Stubs.AbstractClassConstructor("b");

		AbstractClassConstructor mock = stub.Object;
		var value = mock.NoParameters();

		Assert.That(value, Is.Default);
	}
}