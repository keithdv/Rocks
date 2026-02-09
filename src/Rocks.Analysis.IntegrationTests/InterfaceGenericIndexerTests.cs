using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.InterfaceGenericIndexerTestTypes;

public interface IInterfaceGenericIndexer<T>
{
	List<string> this[int a] { get; }
	int this[int a, T b] { get; }
	T this[string a] { get; }
}

public interface IInterfaceGenericIndexerGetAndInit<T>
{
	List<string> this[int a] { get; init; }
	int this[int a, T b] { get; init; }
	T this[string a] { get; init; }
}

[KnockOff<IInterfaceGenericIndexer<int>>]
internal static partial class InterfaceGenericIndexerGetterTests
{
	[Test]
	public static void CreateUsingGenericType()
	{
		var returnValue = new List<string>();
		var stub = new Stubs.IInterfaceGenericIndexer();
		stub.Indexer.OfInt32.Get((a) => returnValue).Verifiable();

		IInterfaceGenericIndexer<int> mock = stub;
		var value = mock[4];

		stub.Verify();
		Assert.That(value, Is.SameAs(returnValue));
	}

	[Test]
	public static void MakeUsingGenericType()
	{
		var stub = new Stubs.IInterfaceGenericIndexer();
		IInterfaceGenericIndexer<int> mock = stub;
		var value = mock[4];

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateUsingGenericTypeParameter()
	{
		var returnValue = 3;
		var stub = new Stubs.IInterfaceGenericIndexer();
		stub.Indexer.OfInt32_Int32.Get((args) => returnValue).Verifiable();

		IInterfaceGenericIndexer<int> mock = stub;
		var value = mock[4, 5];

		stub.Verify();
		Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	public static void MakeUsingGenericTypeParameter()
	{
		var stub = new Stubs.IInterfaceGenericIndexer();
		IInterfaceGenericIndexer<int> mock = stub;
		var value = mock[4, 5];

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateUsingGenericTypeParameterAsReturn()
	{
		var returnValue = 3;
		var stub = new Stubs.IInterfaceGenericIndexer();
		stub.Indexer.OfString.Get((a) => returnValue).Verifiable();

		IInterfaceGenericIndexer<int> mock = stub;
		var value = mock["b"];

		stub.Verify();
		Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	public static void MakeUsingGenericTypeParameterAsReturn()
	{
		var stub = new Stubs.IInterfaceGenericIndexer();
		IInterfaceGenericIndexer<int> mock = stub;
		var value = mock["b"];

		Assert.That(value, Is.Default);
	}
}

[KnockOff<IInterfaceGenericIndexerGetAndInit<int>>]
internal static partial class InterfaceGenericIndexerGetAndInitTests
{
	[Test]
	public static void CreateUsingGenericTypeWithInit()
	{
		var returnValue = new List<string>();
		var stub = new Stubs.IInterfaceGenericIndexerGetAndInit();
		stub.Indexer.OfInt32.Get((a) => returnValue).Verifiable();

		IInterfaceGenericIndexerGetAndInit<int> mock = stub;
		var value = mock[4];

		stub.Verify();
		Assert.That(value, Is.SameAs(returnValue));
	}

	[Test]
	public static void MakeUsingGenericTypeWithInit()
	{
		var stub = new Stubs.IInterfaceGenericIndexerGetAndInit();
		IInterfaceGenericIndexerGetAndInit<int> mock = stub;
		var value = mock[4];

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateUsingGenericTypeParameterWithInit()
	{
		var returnValue = 3;
		var stub = new Stubs.IInterfaceGenericIndexerGetAndInit();
		stub.Indexer.OfInt32_Int32.Get((args) => returnValue).Verifiable();

		IInterfaceGenericIndexerGetAndInit<int> mock = stub;
		var value = mock[4, 5];

		stub.Verify();
		Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	public static void MakeUsingGenericTypeParameterWithInit()
	{
		var stub = new Stubs.IInterfaceGenericIndexerGetAndInit();
		IInterfaceGenericIndexerGetAndInit<int> mock = stub;
		var value = mock[4, 5];

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateUsingGenericTypeParameterAsReturnWithInit()
	{
		var returnValue = 3;
		var stub = new Stubs.IInterfaceGenericIndexerGetAndInit();
		stub.Indexer.OfString.Get((a) => returnValue).Verifiable();

		IInterfaceGenericIndexerGetAndInit<int> mock = stub;
		var value = mock["b"];

		stub.Verify();
		Assert.That(value, Is.EqualTo(returnValue));
	}

	[Test]
	public static void MakeUsingGenericTypeParameterAsReturnWithInit()
	{
		var stub = new Stubs.IInterfaceGenericIndexerGetAndInit();
		IInterfaceGenericIndexerGetAndInit<int> mock = stub;
		var value = mock["b"];

		Assert.That(value, Is.Default);
	}
}
