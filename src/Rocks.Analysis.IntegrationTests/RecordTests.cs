using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.RecordTestTypes;

public record MyRecord
{
	public virtual void Foo() { }
}

[KnockOff<MyRecord>]
internal static partial class RecordTests
{
	[Test]
	public static void Create()
	{
		var stub = new Stubs.MyRecord();
		stub.Strict();
		stub.Foo.Call(() => { }).Verifiable();

		MyRecord mock = stub.Object;
		mock.Foo();

		stub.Verify();
	}

	[Test]
	public static void Make()
	{
		var stub = new Stubs.MyRecord();
		MyRecord mock = stub.Object;

		// Virtual method calls base by default (which does nothing)
		Assert.That(() => mock.Foo(), Throws.Nothing);
	}
}
