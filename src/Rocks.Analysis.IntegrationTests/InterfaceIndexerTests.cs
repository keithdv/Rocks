using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.InterfaceIndexerTestTypes;

public interface IInterfaceIndexerGetterInit
{
	int this[int a] { get; init; }
	int this[int a, string b] { get; init; }
}

public interface IInterfaceIndexerGetterSetter
{
	int this[int a] { get; set; }
	int this[int a, string b] { get; set; }
}

public interface IInterfaceIndexerGetter
{
	int this[int a] { get; }
	int this[int a, string b] { get; }

	event EventHandler MyEvent;
}

public interface IInterfaceIndexerInit
{
#pragma warning disable CA1044 // Properties should not be write only
	int this[int a] { init; }
	int this[int a, string b] { init; }
#pragma warning restore CA1044 // Properties should not be write only

	event EventHandler MyEvent;
}

public interface IInterfaceIndexerSetter
{
#pragma warning disable CA1044 // Properties should not be write only
	int this[int a] { set; }
	int this[int a, string b] { set; }
#pragma warning restore CA1044 // Properties should not be write only

	event EventHandler MyEvent;
}

[KnockOff<IInterfaceIndexerGetterInit>]
internal static partial class InterfaceIndexerGetterInitTests
{
	[Test]
	public static void CreateWithOneParameterGetterAndInit()
	{
		var stub = new Stubs.IInterfaceIndexerGetterInit(strict: true);
		stub.Indexer.OfInt32.Get((a) => default(int)).Verifiable();

		IInterfaceIndexerGetterInit mock = stub;
		var value = mock[3];

		stub.Verify();
		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeWithOneParameterGetterAndInit()
	{
		IInterfaceIndexerGetterInit mock = new Stubs.IInterfaceIndexerGetterInit();
		var value = mock[3];

		Assert.That(value, Is.Default);
	}
}

[KnockOff<IInterfaceIndexerGetterSetter>]
internal static partial class InterfaceIndexerGetterSetterTests
{
	[Test]
	public static void CreateWithOneParameterGetterAndSetter()
	{
		var stub = new Stubs.IInterfaceIndexerGetterSetter(strict: true);
		stub.Indexer.OfInt32.Get((a) => default(int)).Verifiable();
		stub.Indexer.OfInt32.Set((a, value) => { }).Verifiable();

		IInterfaceIndexerGetterSetter mock = stub;
		var value = mock[3];
		mock[3] = 4;

		stub.Verify();
		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeWithOneParameterGetterAndSetter()
	{
		IInterfaceIndexerGetterSetter mock = new Stubs.IInterfaceIndexerGetterSetter();
		var value = mock[3];

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
			Assert.That(() => mock[3] = 4, Throws.Nothing);
		}
	}

	[Test]
	public static void CreateWithMultipleParametersGetterAndSetter()
	{
		var stub = new Stubs.IInterfaceIndexerGetterSetter(strict: true);
		stub.Indexer.OfInt32_String.Get((args) => default(int)).Verifiable();
		stub.Indexer.OfInt32_String.Set((args, value) => { }).Verifiable();

		IInterfaceIndexerGetterSetter mock = stub;
		var value = mock[3, "b"];
		mock[3, "b"] = 4;

		stub.Verify();
		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeWithMultipleParametersGetterAndSetter()
	{
		IInterfaceIndexerGetterSetter mock = new Stubs.IInterfaceIndexerGetterSetter();
		var value = mock[3, "b"];

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
			Assert.That(() => mock[3, "b"] = 4, Throws.Nothing);
		}
	}
}

[KnockOff<IInterfaceIndexerGetter>]
internal static partial class InterfaceIndexerGetterTests
{
	[Test]
	public static void CreateWithOneParameterGetter()
	{
		var stub = new Stubs.IInterfaceIndexerGetter(strict: true);
		stub.Indexer.OfInt32.Get((a) => default(int)).Verifiable();

		IInterfaceIndexerGetter mock = stub;
		var value = mock[3];

		stub.Verify();
		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeWithOneParameterGetter()
	{
		IInterfaceIndexerGetter mock = new Stubs.IInterfaceIndexerGetter();
		var value = mock[3];

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithOneParameterGetterRaiseEvent()
	{
		var stub = new Stubs.IInterfaceIndexerGetter(strict: true);
		stub.Indexer.OfInt32.Get((a) =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
			return default(int);
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceIndexerGetter mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		var value = mock[3];

		stub.Verify();
		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
			Assert.That(wasEventRaised, Is.True);
		}
	}

	[Test]
	public static void CreateWithOneParameterGetterCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceIndexerGetter(strict: true);
		stub.Indexer.OfInt32.Get((a) =>
		{
			wasCallbackInvoked = true;
			return a;
		}).Verifiable();

		IInterfaceIndexerGetter mock = stub;
		var value = mock[3];

		stub.Verify();
		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.EqualTo(3));
			Assert.That(wasCallbackInvoked, Is.True);
		}
	}

	[Test]
	public static void CreateWithOneParameterGetterRaiseEventWithCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceIndexerGetter(strict: true);
		stub.Indexer.OfInt32.Get((a) =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
			wasCallbackInvoked = true;
			return a;
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceIndexerGetter mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		var value = mock[3];

		stub.Verify();
		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.EqualTo(3));
			Assert.That(wasEventRaised, Is.True);
			Assert.That(wasCallbackInvoked, Is.True);
		}
	}

	[Test]
	public static void CreateWithOneParameterGetterMultipleCalls()
	{
		var stub = new Stubs.IInterfaceIndexerGetter(strict: true);
		stub.Indexer.OfInt32.Get((a) => default(int)).Verifiable(Called.Exactly(2));

		IInterfaceIndexerGetter mock = stub;
		_ = mock[3];
		var value = mock[3];

		stub.Verify();
		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithMultipleParametersGetter()
	{
		var stub = new Stubs.IInterfaceIndexerGetter(strict: true);
		stub.Indexer.OfInt32_String.Get((args) => default(int)).Verifiable();

		IInterfaceIndexerGetter mock = stub;
		var value = mock[3, "b"];

		stub.Verify();
		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeWithMultipleParametersGetter()
	{
		IInterfaceIndexerGetter mock = new Stubs.IInterfaceIndexerGetter();
		var value = mock[3, "b"];

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithMultipleParametersGetterRaiseEvent()
	{
		var stub = new Stubs.IInterfaceIndexerGetter(strict: true);
		stub.Indexer.OfInt32_String.Get((args) =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
			return default(int);
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceIndexerGetter mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		var value = mock[3, "b"];

		stub.Verify();
		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
			Assert.That(wasEventRaised, Is.True);
		}
	}

	[Test]
	public static void CreateWithMultipleParametersGetterCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceIndexerGetter(strict: true);
		stub.Indexer.OfInt32_String.Get((args) =>
		{
			wasCallbackInvoked = true;
			return args.a;
		}).Verifiable();

		IInterfaceIndexerGetter mock = stub;
		var value = mock[3, "b"];

		stub.Verify();
		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.EqualTo(3));
			Assert.That(wasCallbackInvoked, Is.True);
		}
	}

	[Test]
	public static void CreateWithMultipleParametersGetterRaiseEventWithCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceIndexerGetter(strict: true);
		stub.Indexer.OfInt32_String.Get((args) =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
			wasCallbackInvoked = true;
			return args.a;
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceIndexerGetter mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		var value = mock[3, "b"];

		stub.Verify();
		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.EqualTo(3));
			Assert.That(wasEventRaised, Is.True);
			Assert.That(wasCallbackInvoked, Is.True);
		}
	}

	[Test]
	public static void CreateWithMultipleParametersGetterMultipleCalls()
	{
		var stub = new Stubs.IInterfaceIndexerGetter(strict: true);
		stub.Indexer.OfInt32_String.Get((args) => default(int)).Verifiable(Called.Exactly(2));

		IInterfaceIndexerGetter mock = stub;
		_ = mock[3, "b"];
		var value = mock[3, "b"];

		stub.Verify();
		Assert.That(value, Is.Default);
	}
}

[KnockOff<IInterfaceIndexerInit>]
internal static partial class InterfaceIndexerInitTests
{
	[Test]
	public static void CreateWithOneParameterInit()
	{
		Assert.That(() => new Stubs.IInterfaceIndexerInit(), Throws.Nothing);
	}
}

[KnockOff<IInterfaceIndexerSetter>]
internal static partial class InterfaceIndexerSetterTests
{
	[Test]
	public static void CreateWithOneParameterSetter()
	{
		var stub = new Stubs.IInterfaceIndexerSetter(strict: true);
		stub.Indexer.OfInt32.Set((a, value) => { }).Verifiable();

		IInterfaceIndexerSetter mock = stub;
		mock[3] = 4;

		stub.Verify();
	}

	[Test]
	public static void MakeWithOneParameterSetter()
	{
		IInterfaceIndexerSetter mock = new Stubs.IInterfaceIndexerSetter();

		Assert.That(() => mock[3] = 4, Throws.Nothing);
	}

	[Test]
	public static void CreateWithOneParameterSetterRaiseEvent()
	{
		var stub = new Stubs.IInterfaceIndexerSetter(strict: true);
		stub.Indexer.OfInt32.Set((a, value) =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceIndexerSetter mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock[3] = 4;

		stub.Verify();
		Assert.That(wasEventRaised, Is.True);
	}

	[Test]
	public static void CreateWithOneParameterSetterCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceIndexerSetter(strict: true);
		stub.Indexer.OfInt32.Set((a, value) => wasCallbackInvoked = true).Verifiable();

		IInterfaceIndexerSetter mock = stub;
		mock[3] = 4;

		stub.Verify();
		Assert.That(wasCallbackInvoked, Is.True);
	}

	[Test]
	public static void CreateWithOneParameterSetterRaiseEventWithCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceIndexerSetter(strict: true);
		stub.Indexer.OfInt32.Set((a, value) =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
			wasCallbackInvoked = true;
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceIndexerSetter mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock[3] = 4;

		stub.Verify();
		using (Assert.EnterMultipleScope())
		{
			Assert.That(wasEventRaised, Is.True);
			Assert.That(wasCallbackInvoked, Is.True);
		}
	}

	[Test]
	public static void CreateWithOneParameterSetterMultipleCalls()
	{
		var stub = new Stubs.IInterfaceIndexerSetter(strict: true);
		stub.Indexer.OfInt32.Set((a, value) => { }).Verifiable(Called.Exactly(2));

		IInterfaceIndexerSetter mock = stub;
		mock[3] = 4;
		mock[3] = 4;

		stub.Verify();
	}

	[Test]
	public static void CreateWithMultipleParametersSetter()
	{
		var stub = new Stubs.IInterfaceIndexerSetter(strict: true);
		stub.Indexer.OfInt32_String.Set((args, value) => { }).Verifiable();

		IInterfaceIndexerSetter mock = stub;
		mock[3, "b"] = 4;

		stub.Verify();
	}

	[Test]
	public static void MakeWithMultipleParametersSetter()
	{
		IInterfaceIndexerSetter mock = new Stubs.IInterfaceIndexerSetter();

		Assert.That(() => mock[3, "b"] = 4, Throws.Nothing);
	}

	[Test]
	public static void CreateWithMultipleParametersSetterRaiseEvent()
	{
		var stub = new Stubs.IInterfaceIndexerSetter(strict: true);
		stub.Indexer.OfInt32_String.Set((args, value) =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceIndexerSetter mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock[3, "b"] = 4;

		stub.Verify();
		Assert.That(wasEventRaised, Is.True);
	}

	[Test]
	public static void CreateWithMultipleParametersSetterCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceIndexerSetter(strict: true);
		stub.Indexer.OfInt32_String.Set((args, value) => wasCallbackInvoked = true).Verifiable();

		IInterfaceIndexerSetter mock = stub;
		mock[3, "b"] = 4;

		stub.Verify();
		Assert.That(wasCallbackInvoked, Is.True);
	}

	[Test]
	public static void CreateWithMultipleParametersSetterRaiseEventWithCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceIndexerSetter(strict: true);
		stub.Indexer.OfInt32_String.Set((args, value) =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
			wasCallbackInvoked = true;
		}).Verifiable();

		var wasEventRaised = false;
		IInterfaceIndexerSetter mock = stub;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock[3, "b"] = 4;

		stub.Verify();
		using (Assert.EnterMultipleScope())
		{
			Assert.That(wasEventRaised, Is.True);
			Assert.That(wasCallbackInvoked, Is.True);
		}
	}

	[Test]
	public static void CreateWithMultipleParametersSetterMultipleCalls()
	{
		var stub = new Stubs.IInterfaceIndexerSetter(strict: true);
		stub.Indexer.OfInt32_String.Set((args, value) => { }).Verifiable(Called.Exactly(2));

		IInterfaceIndexerSetter mock = stub;
		mock[3, "b"] = 4;
		mock[3, "b"] = 4;

		stub.Verify();
	}
}
