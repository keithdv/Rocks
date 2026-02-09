using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.InterfaceMethodVoidWithEventsTestTypes;

public interface IInterfaceMethodVoidWithEvents
{
	void NoParameters();
	event EventHandler MyEvent;
}

[KnockOff<IInterfaceMethodVoidWithEvents>]
internal static partial class InterfaceMethodVoidWithEventsTests
{
	[Test]
	public static void CreateEvent()
	{
		var stub = new Stubs.IInterfaceMethodVoidWithEvents();
		stub.NoParameters.Call(() =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceMethodVoidWithEvents mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock.NoParameters();

		Assert.That(wasEventRaised, Is.True);
		stub.Verify();
	}

	[Test]
	public static void CreateEventWithCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceMethodVoidWithEvents();
		stub.NoParameters.Call(() =>
		{
			wasCallbackInvoked = true;
			stub.MyEvent.Raise(stub, EventArgs.Empty);
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceMethodVoidWithEvents mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock.NoParameters();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(wasEventRaised, Is.True);
			Assert.That(wasCallbackInvoked, Is.True);
		}
		stub.Verify();
	}

	[Test]
	public static void CreateEventWithMultipleCalls()
	{
		var stub = new Stubs.IInterfaceMethodVoidWithEvents();
		stub.NoParameters.Call(() =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
		}).Verifiable(Called.Exactly(2));

		var eventRaisedCount = 0;
		IInterfaceMethodVoidWithEvents mock = stub;
		mock.MyEvent += (s, e) => eventRaisedCount++;
		mock.NoParameters();
		mock.NoParameters();

		Assert.That(eventRaisedCount, Is.EqualTo(2));
		stub.Verify();
	}

	[Test]
	public static void CreateEventWithMultipleCallsWithCallback()
	{
		var callbackInvokedCount = 0;
		var stub = new Stubs.IInterfaceMethodVoidWithEvents();
		stub.NoParameters.Call(() =>
		{
			callbackInvokedCount++;
			stub.MyEvent.Raise(stub, EventArgs.Empty);
		}).Verifiable(Called.Exactly(2));

		var eventRaisedCount = 0;
		IInterfaceMethodVoidWithEvents mock = stub;
		mock.MyEvent += (s, e) => eventRaisedCount++;
		mock.NoParameters();
		mock.NoParameters();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(eventRaisedCount, Is.EqualTo(2));
			Assert.That(callbackInvokedCount, Is.EqualTo(2));
		}
		stub.Verify();
	}
}
