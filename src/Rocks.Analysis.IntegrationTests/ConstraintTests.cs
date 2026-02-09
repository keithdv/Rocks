using NUnit.Framework;
using KnockOff;

namespace Rocks.Analysis.IntegrationTests.ConstraintTestTypes;

public class BaseForConstraintCase { }

public abstract class BaseForConstraintCase<T>
	: BaseForConstraintCase where T : class
{
#pragma warning disable CA1716 // Identifiers should not match keywords
	public abstract BaseForConstraintCase<TTarget> As<TTarget>() where TTarget : class;
#pragma warning restore CA1716 // Identifiers should not match keywords
}

[KnockOff<BaseForConstraintCase<string>>]
internal static partial class ConstraintTests
{
	[Test]
	public static void Create()
	{
		var stub = new Stubs.BaseForConstraintCase();
		stub.As.Of<string>().Return(() => new TestConstraintCase()).Verifiable();
		BaseForConstraintCase<string> mock = stub.Object;

		mock.As<string>();

		stub.Verify();
	}

	// Helper class for the return value
	private sealed class TestConstraintCase : BaseForConstraintCase<string>
	{
		public override BaseForConstraintCase<TTarget> As<TTarget>() =>
			throw new System.NotImplementedException();
	}
}