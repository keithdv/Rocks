using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.AbstractClassMethodReturnWithEventsTestTypes;

public abstract class AbstractClassMethodReturnWithEvents
{
	public abstract int NoParameters();
	public abstract event EventHandler MyEvent;
}

[KnockOff<AbstractClassMethodReturnWithEvents>]
internal static partial class AbstractClassMethodReturnWithEventsTests
{
	[Test]
	public static void CreateRaiseEvent()
	{
		var stub = new Stubs.AbstractClassMethodReturnWithEvents();
		stub.NoParameters.Return(() =>
		{
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
			return default(int);
		}).Verifiable();

		var wasEventRaised = false;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		var value = mock.NoParameters();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(wasEventRaised, Is.True);
			Assert.That(value, Is.Default);
		}
		stub.Verify();
	}

	[Test]
	public static void CreateRaiseEventWithCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.AbstractClassMethodReturnWithEvents();
		stub.NoParameters.Return(() =>
		{
			wasCallbackInvoked = true;
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
			return 3;
		}).Verifiable();

		var wasEventRaised = false;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		var value = mock.NoParameters();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(wasEventRaised, Is.True);
			Assert.That(wasCallbackInvoked, Is.True);
			Assert.That(value, Is.EqualTo(3));
		}
		stub.Verify();
	}

	[Test]
	public static void CreateRaiseEventWithMultipleCalls()
	{
		var stub = new Stubs.AbstractClassMethodReturnWithEvents();
		stub.NoParameters.Return(() =>
		{
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
			return default(int);
		}).Verifiable(Called.Exactly(2));

		var eventRaisedCount = 0;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => eventRaisedCount++;
		var valueOne = mock.NoParameters();
		var valueTwo = mock.NoParameters();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(eventRaisedCount, Is.EqualTo(2));
			Assert.That(valueOne, Is.Default);
			Assert.That(valueTwo, Is.Default);
		}
		stub.Verify();
	}

	[Test]
	public static void CreateRaiseEventWithMultipleCallsWithCallback()
	{
		var callbackInvokedCount = 0;
		var stub = new Stubs.AbstractClassMethodReturnWithEvents();
		stub.NoParameters.Return(() =>
		{
			callbackInvokedCount++;
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
			return 3;
		}).Verifiable(Called.Exactly(2));

		var eventRaisedCount = 0;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => eventRaisedCount++;
		var valueOne = mock.NoParameters();
		var valueTwo = mock.NoParameters();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(eventRaisedCount, Is.EqualTo(2));
			Assert.That(callbackInvokedCount, Is.EqualTo(2));
			Assert.That(valueOne, Is.EqualTo(3));
			Assert.That(valueTwo, Is.EqualTo(3));
		}
		stub.Verify();
	}
}
