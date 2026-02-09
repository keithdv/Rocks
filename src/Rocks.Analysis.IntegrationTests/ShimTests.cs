using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.ShimTestTypes;

public interface IAuditTrail
{
	void Work() { }
}

public interface IAuditTrail<T>
	: IAuditTrail
{
	void Perform() { }
}

[KnockOff<IAuditTrail<string>>]
internal static partial class ShimTests
{
	[Test]
	public static void Create()
	{
		var stub = new Stubs.IAuditTrail();
		stub.Strict = true;
		stub.Perform.Call(() => { }).Verifiable();
		stub.Work.Call(() => { }).Verifiable();

		IAuditTrail<string> mock = stub;
		mock.Perform();
		mock.Work();

		stub.Verify();
	}
}
