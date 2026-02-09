using NUnit.Framework;
using KnockOff;

namespace Rocks.Analysis.IntegrationTests.ClassGenericPropertyTestTypes;

public class ClassGenericProperty<T>
{
	public virtual List<string> Values => default!;
	public virtual T Data => default!;
}

public class ClassGenericPropertyGetAndInit<T>
{
	public virtual List<string> Values { get => default!; init { } }
	public virtual T Data { get => default!; init { } }
}

[KnockOff<ClassGenericProperty<int>>]
[KnockOff<ClassGenericPropertyGetAndInit<int>>]
internal static partial class ClassGenericPropertyTests
{
	[Test]
	public static void CreateUsingGenericType()
	{
		var returnValue = new List<string>();
		var stub = new Stubs.ClassGenericProperty();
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
		var stub = new Stubs.ClassGenericPropertyGetAndInit();
		stub.Strict();
		stub.Values.Get(returnValue);

		var mock = stub.Object;
		var value = mock.Values;

		Assert.That(value, Is.SameAs(returnValue));
	}

	[Test]
	public static void MakeUsingGenericType()
	{
		var stub = new Stubs.ClassGenericProperty();
		var mock = stub.Object;
		var value = mock.Values;

		Assert.That(value, Is.SameAs(default(List<string>)));
	}

	[Test]
	public static void MakeUsingGenericTypeWithInit()
	{
		var stub = new Stubs.ClassGenericPropertyGetAndInit();
		var mock = stub.Object;
		var value = mock.Values;

		Assert.That(value, Is.SameAs(default(List<string>)));
	}

	[Test]
	public static void CreateUsingGenericTypeParameter()
	{
		var returnValue = 3;
		var stub = new Stubs.ClassGenericProperty();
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
		var stub = new Stubs.ClassGenericPropertyGetAndInit();
		stub.Strict();
		stub.Data.Get(returnValue);

		var mock = stub.Object;
		var value = mock.Data;

		Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	public static void MakeUsingGenericTypeParameter()
	{
		var stub = new Stubs.ClassGenericProperty();
		var mock = stub.Object;
		var value = mock.Data;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeUsingGenericTypeParameterWithInit()
	{
		var stub = new Stubs.ClassGenericPropertyGetAndInit();
		var mock = stub.Object;
		var value = mock.Data;

		Assert.That(value, Is.Default);
	}
}
