using KnockOff;
using NUnit.Framework;
using Rocks.Analysis.IntegrationTests.Referenced;

namespace Rocks.Analysis.IntegrationTests.VisibilityTestTypes;

[KnockOff<IDoInternalStuff>]
[KnockOff<IDoPublicStuff>]
internal static partial class VisibilityTests
{
	[Test]
	public static void CreateUsingInternalStuff()
	{
		var stub = new Stubs.IDoInternalStuff();
		stub.Strict = true;
		stub.Perform.Call((InternalDataStuff data) => { }).Verifiable();

		IDoInternalStuff mock = stub;
		mock.Perform(new());

		stub.Verify();
	}

	[Test]
	public static void CreateUsingPublicStuff()
	{
		var stub = new Stubs.IDoPublicStuff();
		stub.Strict = true;
		stub.Perform.Call((PublicDataStuff data) => { }).Verifiable();

		IDoPublicStuff mock = stub;
		mock.Perform(new());

		stub.Verify();
	}

	[Test]
	public static void MakeUsingInternalStuff()
	{
		IDoInternalStuff mock = new Stubs.IDoInternalStuff();
		mock.Perform(new());
	}

	[Test]
	public static void MakeUsingPublicStuff()
	{
		IDoPublicStuff mock = new Stubs.IDoPublicStuff();
		mock.Perform(new());
	}
}
