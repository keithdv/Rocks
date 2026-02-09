using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.AbstractClassGenericEventsTestTypes;

public sealed class AbstractClassEventArgs
	: EventArgs
{ }

public abstract class AbstractClassGenericEvents<T>
	where T : EventArgs
{
	public abstract void Foo();

	public abstract event EventHandler<T> MyEvent;
}

[KnockOff<AbstractClassGenericEvents<AbstractClassEventArgs>>]
internal static partial class AbstractClassGenericEventsTests
{
	[Test]
	public static void CreateUsingGenericType()
	{
		var stub = new Stubs.AbstractClassGenericEvents();
		stub.Foo.Call(() =>
		{
			stub.MyEvent.Raise(stub.Object, new AbstractClassEventArgs());
		}).Verifiable();

		var wasEventRaised = false;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock.Foo();

		Assert.That(wasEventRaised, Is.True);
		stub.Verify();
	}

	[Test]
	public static void MakeUsingGenericType()
	{
		var stub = new Stubs.AbstractClassGenericEvents();
		var mock = stub.Object;
		mock.Foo();
	}
}
