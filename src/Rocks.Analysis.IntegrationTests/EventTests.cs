using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.EventTestTypes;

#pragma warning disable CA1711 // Identifiers should not have incorrect suffix
public class NotEventArgs { }

public interface IUseNotEventArgs
{
	void A();
	event EventHandler<NotEventArgs> NotEvent;
}
#pragma warning restore CA1711 // Identifiers should not have incorrect suffix

[KnockOff<IUseNotEventArgs>]
internal static partial class EventTests
{
	[Test]
	public static void Create()
	{
		var eventArgs = new NotEventArgs();
		NotEventArgs? mockEventArgs = null;

		var stub = new Stubs.IUseNotEventArgs();
		stub.A.Call(() =>
		{
			// Workaround W1 (Gap #1): Raise event inside callback
			stub.NotEvent.Raise(stub, eventArgs);
		});

		IUseNotEventArgs mock = stub;
		mock.NotEvent += (sender, args) => mockEventArgs = args;
		mock.A();

		Assert.That(mockEventArgs, Is.SameAs(eventArgs));
	}
}