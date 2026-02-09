using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.ClassGenericEventsTestTypes;

public sealed class ClassEventArgs
	: EventArgs
{ }

public class ClassGenericEvents<T>
	where T : EventArgs
{
	public virtual void Foo() { }
#pragma warning disable CA1070 // Do not declare event fields as virtual
#pragma warning disable CS0067
	public virtual event EventHandler<T>? MyEvent;
#pragma warning restore CS0067
#pragma warning restore CA1070 // Do not declare event fields as virtual
}

[KnockOff<ClassGenericEvents<ClassEventArgs>>]
internal static partial class ClassGenericEventsTests
{
	[Test]
	public static void CreateUsingGenericType()
	{
		var stub = new Stubs.ClassGenericEvents();
		stub.Foo.Call(() =>
		{
			stub.MyEvent.Raise(stub.Object, new ClassEventArgs());
		}).Verifiable();

		var wasEventRaised = false;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock.Foo();

		Assert.That(wasEventRaised, Is.True);
		stub.Verify();
	}
}
