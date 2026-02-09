using NUnit.Framework;
using KnockOff;

namespace Rocks.Analysis.IntegrationTests.AbstractClassGenericPropertyTestTypes;

public abstract class AbstractClassGenericProperty<T>
{
	public abstract List<string> Values { get; }
	public abstract T Data { get; }
}

public abstract class AbstractClassGenericPropertyGetAndInit<T>
{
	public abstract List<string> Values { get; init; }
	public abstract T Data { get; init; }
}

[KnockOff<AbstractClassGenericProperty<int>>]
[KnockOff<AbstractClassGenericPropertyGetAndInit<int>>]
internal static partial class AbstractClassGenericPropertyTests
{
	[Test]
	public static void CreateUsingGenericType()
	{
		var returnValue = new List<string>();
		var stub = new Stubs.AbstractClassGenericProperty();
		stub.Strict();
		stub.Values.Get(returnValue);

		var mock = stub.Object;
		var value = mock.Values;

		Assert.That(value, Is.SameAs(returnValue));
	}

	[Test]
	public static void CreateUsingGenericTypeWithInit()
	{
		var returnValue = new List<string>();
		var stub = new Stubs.AbstractClassGenericPropertyGetAndInit();
		stub.Strict();
		stub.Values.Get(returnValue);

		var mock = stub.Object;
		var value = mock.Values;

		Assert.That(value, Is.SameAs(returnValue));
	}

	[Test]
	public static void MakeUsingGenericType()
	{
		var stub = new Stubs.AbstractClassGenericProperty();
		var mock = stub.Object;
		var value = mock.Values;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeUsingGenericTypeWithInit()
	{
		var stub = new Stubs.AbstractClassGenericPropertyGetAndInit();
		var mock = stub.Object;
		var value = mock.Values;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateUsingGenericTypeParameter()
	{
		var returnValue = 3;
		var stub = new Stubs.AbstractClassGenericProperty();
		stub.Strict();
		stub.Data.Get(returnValue);

		var mock = stub.Object;
		var value = mock.Data;

		Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	public static void CreateUsingGenericTypeParameterWithInit()
	{
		var returnValue = 3;
		var stub = new Stubs.AbstractClassGenericPropertyGetAndInit();
		stub.Strict();
		stub.Data.Get(returnValue);

		var mock = stub.Object;
		var value = mock.Data;

		Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	public static void MakeUsingGenericTypeParameter()
	{
		var stub = new Stubs.AbstractClassGenericProperty();
		var mock = stub.Object;
		var value = mock.Data;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeUsingGenericTypeParameterWithInit()
	{
		var stub = new Stubs.AbstractClassGenericPropertyGetAndInit();
		var mock = stub.Object;
		var value = mock.Data;

		Assert.That(value, Is.Default);
	}
}
