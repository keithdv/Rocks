using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.ClassMethodVoidWithEventsTestTypes;

public class ClassMethodVoidWithEvents
{
	public virtual void NoParameters() { }

#pragma warning disable CA1070 // Do not declare event fields as virtual
#pragma warning disable CS0067
	public virtual event EventHandler? MyEvent;
#pragma warning restore CS0067
#pragma warning restore CA1070 // Do not declare event fields as virtual
}

[KnockOff<ClassMethodVoidWithEvents>]
internal static partial class ClassMethodVoidWithEventsTests
{
	[Test]
	public static void CreateEvent()
	{
		var stub = new Stubs.ClassMethodVoidWithEvents();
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
		var stub = new Stubs.ClassMethodVoidWithEvents();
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
		var stub = new Stubs.ClassMethodVoidWithEvents();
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
		var stub = new Stubs.ClassMethodVoidWithEvents();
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
