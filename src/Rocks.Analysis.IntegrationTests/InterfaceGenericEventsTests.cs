using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.InterfaceGenericEventsTestTypes;

public sealed class InterfaceEventArgs
	: EventArgs
{ }

public interface IInterfaceGenericEvents<T>
	where T : EventArgs
{
	void Foo();
	event EventHandler<T> MyEvent;
}

[KnockOff<IInterfaceGenericEvents<InterfaceEventArgs>>]
internal static partial class InterfaceGenericEventsTests
{
	[Test]
	public static void CreateUsingGenericType()
	{
		var stub = new Stubs.IInterfaceGenericEvents();
		stub.Foo.Call(() =>
		{
			stub.MyEvent.Raise(stub, new InterfaceEventArgs());
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceGenericEvents<InterfaceEventArgs> mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock.Foo();

		Assert.That(wasEventRaised, Is.True);
		stub.Verify();
	}
}
