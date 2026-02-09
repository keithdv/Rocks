using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.MultipleRockCallsTestTypes;

public interface IMultipleRockCalls
{
	void Foo();
}

/// <summary>
/// These tests exists because at one point in development,
/// the generator would happily create multiple versions of the mock
/// which would cause an error because the hint names were the same,
/// and I want to prevent a regression of that ever happening.
/// </summary>
[KnockOff<IMultipleRockCalls>]
internal static partial class MultipleRockCallsTests
{
	[Test]
	public static void CreateMocks()
	{
		var stub1 = new Stubs.IMultipleRockCalls();
		stub1.Strict = true;
		var stub2 = new Stubs.IMultipleRockCalls();
		stub2.Strict = true;

		stub1.Foo.Call(() => { }).Verifiable();
		stub2.Foo.Call(() => { }).Verifiable();

		IMultipleRockCalls mock1 = stub1;
		IMultipleRockCalls mock2 = stub2;

		mock1.Foo();
		mock2.Foo();

		stub1.Verify();
		stub2.Verify();
	}

	[Test]
	public static void MakeMocks()
	{
		IMultipleRockCalls mock1 = new Stubs.IMultipleRockCalls();
		IMultipleRockCalls mock2 = new Stubs.IMultipleRockCalls();
		mock1.Foo();
		mock2.Foo();
	}
}
