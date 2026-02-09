using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.VerificationTestTypes;

public interface IData
{
	int CalculateValue();
	void Calculate();
	string Value { get; set; }
}

[KnockOff<IData>]
internal static partial class VerificationTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #22: No RockContext equivalent - KnockOff doesn't verify on stub disposal")]
	public static void VerifyWhenExpectationsWereMadeButInstanceWasNeverCreated() =>
		Assert.That(() =>
		{
			var stub = new Stubs.IData();
			stub.Calculate.Call(() => throw new NotSupportedException()).Verifiable();
			// Rocks verifies on RockContext disposal - KnockOff requires explicit stub.Verify()
		}, Throws.TypeOf<KnockOff.VerificationException>());

	[Test]
	public static void VerifyWhenVoidCallbackThrowsException()
	{
		var stub = new Stubs.IData();
		stub.Calculate.Call(() => throw new NotSupportedException());

		IData data = stub;
		Assert.That(data.Calculate, Throws.TypeOf<NotSupportedException>());
	}

	[Test]
	public static void VerifyWhenIntCallbackThrowsException()
	{
		var stub = new Stubs.IData();
		stub.CalculateValue.Return(() => throw new NotSupportedException());

		IData data = stub;
		Assert.That(data.CalculateValue, Throws.TypeOf<NotSupportedException>());
	}

	[Test]
	public static void VerifyWhenGetterCallbackThrowsException()
	{
		var stub = new Stubs.IData();
		stub.Value.Get(() => throw new NotSupportedException());

		IData data = stub;
		Assert.That(() => data.Value, Throws.TypeOf<NotSupportedException>());
	}

	[Test]
	public static void VerifyWhenSetterCallbackThrowsException()
	{
		var stub = new Stubs.IData();
		stub.Value.Set((value) => throw new NotSupportedException());

		IData data = stub;
		Assert.That(() => data.Value = "x", Throws.TypeOf<NotSupportedException>());
	}

	[Test]
	public static void VerifyWhenPropertyExpectationIsNotMet()
	{
		var stub = new Stubs.IData();
		stub.Value.Set((value) => { }).Verifiable();

		IData data = stub;
		// Don't set the property

		Assert.That(stub.Verify,
			Throws.TypeOf<KnockOff.VerificationException>());
		// Note: KnockOff verification messages differ from Rocks, so we can't check exact message
	}
}
