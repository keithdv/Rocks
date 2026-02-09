using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.InterfaceGenericMethodTestTypes;

public interface IInterfaceGenericMethod<T>
{
	void Foo(List<string> values);
	void Quux(T value);
	void Bar<TParam>(TParam value);
	List<string> FooReturn();
	T QuuxReturn();
	TReturn BarReturn<TReturn>();
	TData? NullableValues<TData>(TData? data);
}

public interface IRequest<T>
	where T : class
{
	Task<T> Send(Guid requestId, object values);
	Task Send(Guid requestId, T message);
}

[KnockOff<IInterfaceGenericMethod<int>>]
internal static partial class InterfaceGenericMethodTests
{
	[Test]
	public static void CreateUsingGenericType()
	{
		var stub = new Stubs.IInterfaceGenericMethod(strict: true);
		stub.Foo.Call((values) => { }).Verifiable();

		IInterfaceGenericMethod<int> mock = stub;
		mock.Foo([]);

		stub.Verify();
	}

	[Test]
	public static void MakeUsingGenericType()
	{
		var stub = new Stubs.IInterfaceGenericMethod();
		IInterfaceGenericMethod<int> mock = stub;

		Assert.That(() => mock.Foo([]), Throws.Nothing);
	}

	[Test]
	public static void CreateWithGenericTypeParameter()
	{
		var stub = new Stubs.IInterfaceGenericMethod(strict: true);
		stub.Quux.Call((value) => { }).Verifiable();

		IInterfaceGenericMethod<int> mock = stub;
		mock.Quux(3);

		stub.Verify();
	}

	[Test]
	public static void MakeWithGenericTypeParameter()
	{
		var stub = new Stubs.IInterfaceGenericMethod();
		IInterfaceGenericMethod<int> mock = stub;

		Assert.That(() => mock.Quux(3), Throws.Nothing);
	}

	[Test]
	public static void CreateWithGenericParameterType()
	{
		var stub = new Stubs.IInterfaceGenericMethod(strict: true);
		stub.Bar.Of<int>().Call((value) => { }).Verifiable();

		IInterfaceGenericMethod<int> mock = stub;
		mock.Bar(3);

		stub.Verify();
	}

	[Test]
	public static void MakeWithGenericParameterType()
	{
		var stub = new Stubs.IInterfaceGenericMethod();
		IInterfaceGenericMethod<int> mock = stub;

		Assert.That(() => mock.Bar(3), Throws.Nothing);
	}

	[Test]
	public static void CreateWithGenericParameterTypeThatDoesNotMatch()
	{
		var stub = new Stubs.IInterfaceGenericMethod(strict: true);
		stub.Bar.Of<int>().Call((value) => { });

		IInterfaceGenericMethod<int> mock = stub;

		// Strict mode: Bar<string> is unconfigured (only int is configured), should throw
		Assert.That(() => mock.Bar("3"), Throws.TypeOf<KnockOff.StubException>());
	}

	[Test]
	public static void CreateUsingGenericTypeAsReturn()
	{
		var returnValue = new List<string>();
		var stub = new Stubs.IInterfaceGenericMethod(strict: true);
		stub.FooReturn.Return(returnValue).Verifiable();

		IInterfaceGenericMethod<int> mock = stub;
		var value = mock.FooReturn();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.SameAs(returnValue));
			stub.Verify();
		}
	}

	[Test]
	public static void MakeUsingGenericTypeAsReturn()
	{
		var stub = new Stubs.IInterfaceGenericMethod();
		IInterfaceGenericMethod<int> mock = stub;
		var value = mock.FooReturn();

		Assert.That(value, Is.SameAs(default(List<string>)));
	}

	[Test]
	public static void CreateWithGenericTypeParameterAsReturn()
	{
		var returnValue = 3;
		var stub = new Stubs.IInterfaceGenericMethod(strict: true);
		stub.QuuxReturn.Return(returnValue).Verifiable();

		IInterfaceGenericMethod<int> mock = stub;
		var value = mock.QuuxReturn();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.EqualTo(returnValue));
			stub.Verify();
		}
	}

	[Test]
	public static void MakeWithGenericTypeParameterAsReturn()
	{
		var stub = new Stubs.IInterfaceGenericMethod();
		IInterfaceGenericMethod<int> mock = stub;
		var value = mock.QuuxReturn();

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithGenericParameterTypeAsReturn()
	{
		var returnValue = 3;
		var stub = new Stubs.IInterfaceGenericMethod(strict: true);
		stub.BarReturn.Of<int>().Return(() => returnValue).Verifiable();

		IInterfaceGenericMethod<int> mock = stub;
		var value = mock.BarReturn<int>();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.EqualTo(returnValue));
			stub.Verify();
		}
	}

	[Test]
	public static void MakeWithGenericParameterTypeAsReturn()
	{
		var stub = new Stubs.IInterfaceGenericMethod();
		IInterfaceGenericMethod<int> mock = stub;
		var value = mock.BarReturn<int>();

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithGenericParameterTypeAsReturnThatDoesNotMatch()
	{
		var returnValue = 3;
		var stub = new Stubs.IInterfaceGenericMethod(strict: true);
		stub.BarReturn.Of<int>().Return(() => returnValue);

		IInterfaceGenericMethod<int> mock = stub;

		// Strict mode: BarReturn<string> is unconfigured (only int is configured), should throw
		Assert.That(mock.BarReturn<string>, Throws.TypeOf<KnockOff.StubException>());
	}

	[Test]
	public static void CreateWithNullableGenericParameterTypes()
	{
		var returnValue = "c";
		var stub = new Stubs.IInterfaceGenericMethod(strict: true);
		stub.NullableValues.Of<string>().Return((data) => returnValue).Verifiable();

		IInterfaceGenericMethod<int> mock = stub;
		var value = mock.NullableValues("b");

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.EqualTo(returnValue));
			stub.Verify();
		}
	}

	[Test]
	public static void MakeWithNullableGenericParameterTypes()
	{
		var stub = new Stubs.IInterfaceGenericMethod();
		IInterfaceGenericMethod<int> mock = stub;
		var value = mock.NullableValues("b");

		Assert.That(value, Is.Null);
	}
}
