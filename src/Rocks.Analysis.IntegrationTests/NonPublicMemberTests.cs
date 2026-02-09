using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.NonPublicMemberTestTypes;

public abstract class HasProtectedMember
{
	protected HasProtectedMember() { }

	public void CallsDoSomething() => this.DoSomething(3);

	protected abstract void DoSomething(int data);
}

[KnockOff<HasProtectedMember>]
internal static partial class NonPublicMemberTests
{
	[Test]
	public static void ThrowExpectedException()
	{
		// Rocks: expects ExpectationException with specific formatted message
		// KnockOff: strict mode throws StubException with different message format
		var stub = new Stubs.HasProtectedMember();
		stub.Strict();

		HasProtectedMember mock = stub.Object;

		Assert.That(mock.CallsDoSomething, Throws.TypeOf<KnockOff.StubException>());
	}
}
