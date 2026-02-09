using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.AbstractClassPropertyTestTypes;

public abstract class AbstractClassProperty
{
	public abstract int GetData { get; }
	public abstract int GetAndInitData { get; init; }
	public abstract int GetAndSetData { get; set; }
#pragma warning disable CA1044 // Properties should not be write only
	public abstract int InitData { init; }
	public abstract int SetData { set; }
#pragma warning restore CA1044 // Properties should not be write only

	public abstract event EventHandler MyEvent;
}

[KnockOff<AbstractClassProperty>]
internal static partial class AbstractClassPropertyTests
{
	[Test]
	public static void CreateGet()
	{
		var stub = new Stubs.AbstractClassProperty();
		stub.Strict();
		stub.GetData.Get(() => default(int)).Verifiable();

		var mock = stub.Object;
		var value = mock.GetData;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeGet()
	{
		var stub = new Stubs.AbstractClassProperty();
		var mock = stub.Object;
		var value = mock.GetData;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateGetWithRaiseEvent()
	{
		var stub = new Stubs.AbstractClassProperty();
		stub.GetData.Get(() =>
		{
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
			return default(int);
		});

		var wasEventRaised = false;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		var value = mock.GetData;

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
			Assert.That(wasEventRaised, Is.True);
		}
	}

	[Test]
	public static void CreateGetWithCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.AbstractClassProperty();
		stub.Strict();
		stub.GetData.Get(() =>
		{
			wasCallbackInvoked = true;
			return 3;
		}).Verifiable();

		var mock = stub.Object;
		var value = mock.GetData;

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.EqualTo(3));
			Assert.That(wasCallbackInvoked, Is.True);
		}
	}

	[Test]
	public static void CreateGetWithRaiseEventAndCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.AbstractClassProperty();
		stub.GetData.Get(() =>
		{
			wasCallbackInvoked = true;
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
			return 3;
		});

		var wasEventRaised = false;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		var value = mock.GetData;

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.EqualTo(3));
			Assert.That(wasEventRaised, Is.True);
			Assert.That(wasCallbackInvoked, Is.True);
		}
	}

	[Test]
	public static void CreateSet()
	{
		var stub = new Stubs.AbstractClassProperty();
		stub.Strict();
		stub.SetData.Set(_ => { }).Verifiable();

		var mock = stub.Object;
		mock.SetData = 1;
	}

	[Test]
	public static void MakeSet()
	{
		var stub = new Stubs.AbstractClassProperty();
		var mock = stub.Object;

		Assert.That(() => mock.SetData = 1, Throws.Nothing);
	}

	[Test]
	public static void CreateSetWithRaiseEvent()
	{
		var stub = new Stubs.AbstractClassProperty();
		stub.SetData.Set(_ =>
		{
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
		});

		var wasEventRaised = false;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock.SetData = 1;

		Assert.That(wasEventRaised, Is.True);
	}

	[Test]
	public static void CreateSetWithCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.AbstractClassProperty();
		stub.Strict();
		stub.SetData.Set(_ => wasCallbackInvoked = true).Verifiable();

		var mock = stub.Object;
		mock.SetData = 1;

		Assert.That(wasCallbackInvoked, Is.True);
	}

	[Test]
	public static void CreateSetWithRaiseEventAndCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.AbstractClassProperty();
		stub.SetData.Set(_ =>
		{
			wasCallbackInvoked = true;
			stub.MyEvent.Raise(stub.Object, EventArgs.Empty);
		});

		var wasEventRaised = false;
		var mock = stub.Object;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock.SetData = 1;

		using (Assert.EnterMultipleScope())
		{
			Assert.That(wasEventRaised, Is.True);
			Assert.That(wasCallbackInvoked, Is.True);
		}
	}

	[Test]
	public static void CreateGetAndInit()
	{
		var stub = new Stubs.AbstractClassProperty();
		stub.Strict();
		stub.GetAndInitData.Get(() => default(int)).Verifiable();

		var mock = stub.Object;
		var value = mock.GetAndInitData;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateGetAndSet()
	{
		var stub = new Stubs.AbstractClassProperty();
		stub.Strict();
		stub.GetAndSetData.Get(() => default(int)).Verifiable();
		stub.GetAndSetData.Set(_ => { }).Verifiable();

		var mock = stub.Object;
		var value = mock.GetAndSetData;
		mock.GetAndSetData = value;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeGetAndInit()
	{
		var stub = new Stubs.AbstractClassProperty();
		var mock = stub.Object;
		var value = mock.GetAndInitData;

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
		}
	}

	[Test]
	public static void MakeGetAndSet()
	{
		var stub = new Stubs.AbstractClassProperty();
		var mock = stub.Object;
		var value = mock.GetAndSetData;

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
			Assert.That(() => mock.GetAndSetData = value, Throws.Nothing);
		}
	}
}
