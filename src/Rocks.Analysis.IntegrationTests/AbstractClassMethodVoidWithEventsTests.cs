using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.AbstractClassMethodVoidWithEventsTestTypes;

public abstract class AbstractClassMethodVoidWithEvents
{
	public abstract void NoParameters();
	public abstract event EventHandler MyEvent;
}

[KnockOff<AbstractClassMethodVoidWithEvents>]
internal static partial class AbstractClassMethodVoidWithEventsTests
{
	[Test]
	public static void CreateEvent()
	{
		var stub = new Stubs.AbstractClassMethodVoidWithEvents();
		stub.NoParameters.Call(() =>
		{
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
		}).Verifiable();

		var wasEventRaised = false;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock.NoParameters();

		Assert.That(wasEventRaised, Is.True);
		stub.Verify();
	}

	[Test]
	public static void CreateEventWithCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.AbstractClassMethodVoidWithEvents();
		stub.NoParameters.Call(() =>
		{
			wasCallbackInvoked = true;
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
		}).Verifiable();

		var wasEventRaised = false;
		var mock = stub.Object;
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
		var stub = new Stubs.AbstractClassMethodVoidWithEvents();
		stub.NoParameters.Call(() =>
		{
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
		}).Verifiable(Called.Exactly(2));

		var eventRaisedCount = 0;
		var mock = stub.Object;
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
		var stub = new Stubs.AbstractClassMethodVoidWithEvents();
		stub.NoParameters.Call(() =>
		{
			callbackInvokedCount++;
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
		}).Verifiable(Called.Exactly(2));

		var eventRaisedCount = 0;
		var mock = stub.Object;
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
