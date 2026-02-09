using NUnit.Framework;
using KnockOff;

namespace Rocks.Analysis.IntegrationTests.ExpectationExceptionTestTypes;

public interface ISetAfterMock
{
	void Work();
	void WorkWithData(string data1, int data2, char[] data3);
	string Data { get; set; }
	int this[string Index] { get; set; }
}

[KnockOff<ISetAfterMock>]
internal static partial class ExpectationExceptionTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #23: Exception message format differs from Rocks")]
	public static void GetExceptionMessage()
	{
		// KNOCKOFF GAP #23: Strict mode exception message format
		// Rocks.ExpectationException format:
		//   No handlers match for Void WorkWithData(System.String, Int32, Char[])
		//     data1: b
		//     data2: 3
		//     data3: System.Char[], Count = 3
		// KnockOff.StubException format is different.
		// This test verifies the exact exception message format, which is implementation-specific.

		var stub = new Stubs.ISetAfterMock();
		stub.WorkWithData.When("a", 2, new[] { 'c', 'd' }).Call((d1, d2, d3) => { });
		stub.Strict = true;
		ISetAfterMock mock = stub;

		Assert.That(() => mock.WorkWithData("b", 3, ['e', 'f', 'g']),
			Throws.TypeOf<StubException>()
				.With.Message.EqualTo(
					"""
					No handlers match for Void WorkWithData(System.String, Int32, Char[])
						data1: b
						data2: 3
						data3: System.Char[], Count = 3
					"""));
	}

	[Test]
	[Ignore("KNOCKOFF GAP #24: No lifecycle restriction - can configure stub after creation")]
	public static void SetMethodExpectationAfterMockIsCreate()
	{
		// KNOCKOFF GAP #24: Lifecycle model difference
		// Rocks: Cannot add expectations after calling expectations.Instance()
		// KnockOff: Stubs can be configured at any time (before or after casting to interface)
		// This is a fundamental design difference - Rocks enforces setup-then-use,
		// KnockOff allows configuration at any point.

		var stub = new Stubs.ISetAfterMock();
		stub.Work.Call(() => { });

		ISetAfterMock mock = stub;

		// In Rocks, this would throw ExpectationException
		// In KnockOff, this is allowed
		Assert.That(() => stub.Work.Call(() => { }), Throws.TypeOf<Rocks.Exceptions.ExpectationException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #24: No lifecycle restriction - can configure stub after creation")]
	public static void SetPropertyGetterExpectationAfterMockIsCreate()
	{
		// KNOCKOFF GAP #24: Same as SetMethodExpectationAfterMockIsCreate
		var stub = new Stubs.ISetAfterMock();
		stub.Data.Get("initial");

		ISetAfterMock mock = stub;

		Assert.That(() => stub.Data.Get("changed"), Throws.TypeOf<Rocks.Exceptions.ExpectationException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #24: No lifecycle restriction - can configure stub after creation")]
	public static void SetPropertySetterExpectationAfterMockIsCreate()
	{
		// KNOCKOFF GAP #24: Same as SetMethodExpectationAfterMockIsCreate
		var stub = new Stubs.ISetAfterMock();
		stub.Data.Set((v) => { });

		ISetAfterMock mock = stub;

		Assert.That(() => stub.Data.Set((v) => { }), Throws.TypeOf<Rocks.Exceptions.ExpectationException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #24: No lifecycle restriction - can configure stub after creation")]
	public static void SetIndexerGetterExpectationAfterMockIsCreate()
	{
		// KNOCKOFF GAP #24: Same as SetMethodExpectationAfterMockIsCreate
		var stub = new Stubs.ISetAfterMock();
		stub.Indexer.Backing["a"] = 1;

		ISetAfterMock mock = stub;

		Assert.That(() => stub.Indexer.Backing["a"] = 2, Throws.TypeOf<Rocks.Exceptions.ExpectationException>());
	}

	[Test]
	[Ignore("KNOCKOFF GAP #24: No lifecycle restriction - can configure stub after creation")]
	public static void SetIndexerSetterExpectationAfterMockIsCreate()
	{
		// KNOCKOFF GAP #24: Same as SetMethodExpectationAfterMockIsCreate
		var stub = new Stubs.ISetAfterMock();
		stub.Indexer.Set((k, v) => { });

		ISetAfterMock mock = stub;

		Assert.That(() => stub.Indexer.Set((k, v) => { }), Throws.TypeOf<Rocks.Exceptions.ExpectationException>());
	}
}
