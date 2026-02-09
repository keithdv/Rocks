using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.OpenGenericsTestTypes;

public interface IService<T, TReturn>
{
	TReturn Service(T data);
}

[KnockOff<IService<int, string>>]
[KnockOff<IService<string, int>>]
internal static partial class OpenGenericsTests
{
	[Test]
	public static void CreateWithIntAndString()
	{
		var stub = new Stubs.IServiceInt32String(strict: true);
		stub.Service.When(3).Return("three").Verifiable();

		IService<int, string> mock = stub;
		Assert.That(mock.Service(3), Is.EqualTo("three"));
		stub.Verify();
	}

	[Test]
	public static void CreateWithStringAndInt()
	{
		var stub = new Stubs.IServiceStringInt32(strict: true);
		stub.Service.When("four").Return(4).Verifiable();

		IService<string, int> mock = stub;
		Assert.That(mock.Service("four"), Is.EqualTo(4));
		stub.Verify();
	}

	[Test]
	public static void MakeWithIntAndString()
	{
		IService<int, string> mock = new Stubs.IServiceInt32String();
		Assert.That(mock.Service(3), Is.Null);
	}

	[Test]
	public static void MakeWithStringAndInt()
	{
		IService<string, int> mock = new Stubs.IServiceStringInt32();
		Assert.That(mock.Service("four"), Is.Zero);
	}
}
