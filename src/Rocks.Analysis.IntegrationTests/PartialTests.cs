using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.PartialTestTypes;

public interface ITargetPartial
{
	void Work();
}

public interface IGenericTargetPartial<T>
{
	T Work();
}

// Rocks uses [RockPartial] for partial expectation classes.
// KnockOff just uses inline [KnockOff<T>] — there is no separate "partial" concept.

[KnockOff<ITargetPartial>]
[KnockOff<IGenericTargetPartial<int>>]
internal static partial class PartialTests
{
	[Test]
	public static void Create()
	{
		var stub = new Stubs.ITargetPartial();
		stub.Strict = true;
		stub.Work.Call(() => { }).Verifiable();

		ITargetPartial mock = stub;
		mock.Work();

		stub.Verify();
	}

	[Test]
	public static void CreateGeneric()
	{
		var stub = new Stubs.IGenericTargetPartial();
		stub.Strict = true;
		stub.Work.Return(() => 3).Verifiable();

		IGenericTargetPartial<int> mock = stub;
		Assert.That(mock.Work(), Is.EqualTo(3));

		stub.Verify();
	}

	[Test]
	public static void Make()
	{
		ITargetPartial mock = new Stubs.ITargetPartial();
		mock.Work();
	}

	[Test]
	public static void MakeGeneric()
	{
		IGenericTargetPartial<int> mock = new Stubs.IGenericTargetPartial();
		_ = mock.Work();
	}
}
