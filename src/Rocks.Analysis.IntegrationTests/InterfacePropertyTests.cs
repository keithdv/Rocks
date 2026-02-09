using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.InterfacePropertyTestTypes;

public interface IInterfaceProperty
{
	int GetData { get; }
	int GetAndInitData { get; set; }
	int GetAndSetData { get; set; }
#pragma warning disable CA1044 // Properties should not be write only
	int InitData { set; }
	int SetData { set; }
#pragma warning restore CA1044 // Properties should not be write only

	event EventHandler MyEvent;
}

[KnockOff<IInterfaceProperty>]
internal static partial class InterfacePropertyTests
{
	[Test]
	public static void CreateGet()
	{
		var stub = new Stubs.IInterfaceProperty();
		stub.GetData.Get(default(int));
		IInterfaceProperty mock = stub;

		var value = mock.GetData;

		Assert.That(value, Is.Default);
	}

	[Test]
	[Ignore("KNOCKOFF GAP #2: Property setter argument matching — Rocks Sets(3) only accepts value 3, KnockOff has no When() for setters")]
	public static void CreateSetWhenExpectationIsNotMet()
	{
		// Rocks: expectations.Setups.SetData.Sets(3); mock.SetData = 4; → throws ExpectationException
		// KnockOff: stub.SetData.Set(callback) receives ALL values, no way to reject value 4.
		var stub = new Stubs.IInterfaceProperty();
		stub.Strict = true;
		stub.SetData.Set(_ => { });

		IInterfaceProperty mock = stub;
		// In Rocks this would throw because 4 != 3. KnockOff accepts any value.
		mock.SetData = 4;
	}

	[Test]
	public static void MakeGet()
	{
		var stub = new Stubs.IInterfaceProperty();
		IInterfaceProperty mock = stub;
		var value = mock.GetData;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateGetWithRaiseEvent()
	{
		var stub = new Stubs.IInterfaceProperty();
		stub.GetData.Get(() =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
			return default(int);
		});
		IInterfaceProperty mock = stub;

		var wasEventRaised = false;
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
		var stub = new Stubs.IInterfaceProperty();
		stub.GetData.Get(() =>
		{
			wasCallbackInvoked = true;
			return 3;
		});
		IInterfaceProperty mock = stub;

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
		var stub = new Stubs.IInterfaceProperty();
		stub.GetData.Get(() =>
		{
			wasCallbackInvoked = true;
			stub.MyEvent.Raise(stub, EventArgs.Empty);
			return 3;
		});
		IInterfaceProperty mock = stub;

		var wasEventRaised = false;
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
		var stub = new Stubs.IInterfaceProperty();
		stub.SetData.Set((v) => { });
		IInterfaceProperty mock = stub;

		mock.SetData = 1;
	}

	[Test]
	public static void MakeSet()
	{
		var stub = new Stubs.IInterfaceProperty();
		IInterfaceProperty mock = stub;

		Assert.That(() => mock.SetData = 1, Throws.Nothing);
	}

	[Test]
	public static void CreateSetWithRaiseEvent()
	{
		var stub = new Stubs.IInterfaceProperty();
		stub.SetData.Set(_ =>
		{
			stub.MyEvent.Raise(stub, EventArgs.Empty);
		});
		IInterfaceProperty mock = stub;

		var wasEventRaised = false;
		mock.MyEvent += (s, e) => wasEventRaised = true;
		mock.SetData = 1;

		Assert.That(wasEventRaised, Is.True);
	}

	[Test]
	public static void CreateSetWithCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceProperty();
		stub.SetData.Set(_ => wasCallbackInvoked = true);
		IInterfaceProperty mock = stub;

		mock.SetData = 1;

		Assert.That(wasCallbackInvoked, Is.True);
	}

	[Test]
	public static void CreateSetWithRaiseEventAndCallback()
	{
		var wasCallbackInvoked = false;
		var stub = new Stubs.IInterfaceProperty();
		stub.SetData.Set(_ =>
		{
			wasCallbackInvoked = true;
			stub.MyEvent.Raise(stub, EventArgs.Empty);
		});
		IInterfaceProperty mock = stub;

		var wasEventRaised = false;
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
		var stub = new Stubs.IInterfaceProperty();
		stub.GetAndInitData.Get(default(int));
		IInterfaceProperty mock = stub;

		var value = mock.GetAndInitData;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateGetAndSet()
	{
		var stub = new Stubs.IInterfaceProperty();
		stub.GetAndSetData.Get(default(int));
		stub.GetAndSetData.Set((v) => { });
		IInterfaceProperty mock = stub;

		var value = mock.GetAndSetData;
		mock.GetAndSetData = value;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeGetAndInit()
	{
		var stub = new Stubs.IInterfaceProperty();
		IInterfaceProperty mock = stub;
		var value = mock.GetAndInitData;

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void MakeGetAndSet()
	{
		var stub = new Stubs.IInterfaceProperty();
		IInterfaceProperty mock = stub;
		var value = mock.GetAndSetData;

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
			Assert.That(() => mock.GetAndSetData = value, Throws.Nothing);
		}
	}
}