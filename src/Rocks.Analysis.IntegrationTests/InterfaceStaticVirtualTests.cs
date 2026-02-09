using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.InterfaceStaticVirtualTestTypes;

// KNOCKOFF GAP #8: KnockOff tries to implement static virtual members on the instance stub,
// causing CS0539. Tested: adding [KnockOff<IHaveStaticVirtuals>] generates code that tries
// to implement StaticLift() and StaticPush on the stub instance. Cannot be worked around by
// removing static members (they're part of the interface being tested).
public interface IHaveStaticVirtuals
{
	string InstanceLift();

	string? InstancePush { get; set; }

	public static virtual string StaticLift() => "Lift";

	public static virtual string? StaticPush { get; set; }
}

internal static class InterfaceStaticVirtualTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #8: Static virtual interface members — KnockOff tries to implement them on instance stub (CS0539)")]
	public static void Create()
	{
		// Rocks: expectations.Setups.InstanceLift().ReturnValue("a")
		// KnockOff: Cannot add [KnockOff<IHaveStaticVirtuals>] — static virtual members cause CS0539
		/*
		var stub = new Stubs.IHaveStaticVirtuals();
		stub.Strict = true;
		stub.InstanceLift.Return("a");
		stub.InstancePush.Get("b");
		stub.InstancePush.Set(_ => { });

		IHaveStaticVirtuals mock = stub;
		mock.InstancePush = "c";

		Assert.That(mock.InstancePush, Is.EqualTo("b"));
		Assert.That(mock.InstanceLift(), Is.EqualTo("a"));
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #8: Static virtual interface members — KnockOff tries to implement them on instance stub (CS0539)")]
	public static void Make()
	{
		// Rocks: new IHaveStaticVirtualsMakeExpectations().Instance()
		// KnockOff: Cannot add [KnockOff<IHaveStaticVirtuals>] — static virtual members cause CS0539
		/*
		IHaveStaticVirtuals mock = new Stubs.IHaveStaticVirtuals();
		mock.InstancePush = "a";
		Assert.That(mock.InstanceLift(), Is.Null);
		Assert.That(mock.InstancePush, Is.Null);
		*/
	}
}
