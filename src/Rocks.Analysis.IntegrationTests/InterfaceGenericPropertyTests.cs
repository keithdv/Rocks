using NUnit.Framework;
using KnockOff;

namespace Rocks.Analysis.IntegrationTests.InterfaceGenericPropertyTestTypes;

public interface IInterfaceGenericProperty<T>
{
	List<string> Values { get; }
	T Data { get; }
}

public interface IInterfaceGenericPropertyGetAndInit<T>
{
	List<string> Values { get; init; }
	T Data { get; init; }
}

[KnockOff<IInterfaceGenericProperty<int>>]
[KnockOff<IInterfaceGenericPropertyGetAndInit<int>>]
internal static partial class InterfaceGenericPropertyTests
{
	[Test]
	public static void CreateUsingGenericType()
	{
		var returnValue = new List<string>();
		var stub = new Stubs.IInterfaceGenericProperty();
		stub.Values.Get(returnValue);

		IInterfaceGenericProperty<int> mock = stub;
		var value = mock.Values;

		Assert.That(value, Is.SameAs(returnValue));
	}

	[Test]
	public static void CreateUsingGenericTypeWithInit()
	{
		var returnValue = new List<string>();
		var stub = new Stubs.IInterfaceGenericPropertyGetAndInit();
		stub.Values.Get(returnValue);

		IInterfaceGenericPropertyGetAndInit<int> mock = stub;
		var value = mock.Values;

		Assert.That(value, Is.SameAs(returnValue));
	}

	[Test]
	public static void MakeUsingGenericType()
	{
		var stub = new Stubs.IInterfaceGenericProperty();
		IInterfaceGenericProperty<int> mock = stub;
		var value = mock.Values;

		Assert.That(value, Is.SameAs(default(List<string>)));
	}

	[Test]
	public static void MakeUsingGenericTypeWithInit()
	{
		var stub = new Stubs.IInterfaceGenericPropertyGetAndInit();
		IInterfaceGenericPropertyGetAndInit<int> mock = stub;
		var value = mock.Values;

		Assert.That(value, Is.SameAs(default(List<string>)));
	}

	[Test]
	public static void CreateUsingGenericTypeParameter()
	{
		var returnValue = 3;
		var stub = new Stubs.IInterfaceGenericProperty();
		stub.Data.Get(returnValue);

		IInterfaceGenericProperty<int> mock = stub;
		var value = mock.Data;

		Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	public static void CreateUsingGenericTypeParameterWithInit()
	{
		var returnValue = 3;
		var stub = new Stubs.IInterfaceGenericPropertyGetAndInit();
		stub.Data.Get(returnValue);

		IInterfaceGenericPropertyGetAndInit<int> mock = stub;
		var value = mock.Data;

		Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	public static void MakeUsingGenericTypeParameter()
	{
		var stub = new Stubs.IInterfaceGenericProperty();
		IInterfaceGenericProperty<int> mock = stub;
		var value = mock.Data;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeUsingGenericTypeParameterWithInit()
	{
		var stub = new Stubs.IInterfaceGenericPropertyGetAndInit();
		IInterfaceGenericPropertyGetAndInit<int> mock = stub;
		var value = mock.Data;

		Assert.That(value, Is.Default);
	}
}