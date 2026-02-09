using KnockOff;
using NUnit.Framework;
using System.Diagnostics.CodeAnalysis;

namespace Rocks.Analysis.IntegrationTests.ClassConstructorTestTypes;

public class ClassConstructorWithSpecialParameters
{
	public ClassConstructorWithSpecialParameters(int a, ref string b, out string c, params string[] d)
	{
		c = "42";
		(this.A, this.B, this.C, this.D) = (a, b, c, d);
	}

	public virtual void Foo() { }

	public int A { get; }

	public string B { get; }

	public string C { get; }

#pragma warning disable CA1819 // Properties should not return arrays
	public string[] D { get; }
#pragma warning restore CA1819 // Properties should not return arrays
}

public class ClassConstructor
{
	protected ClassConstructor(string stringData) =>
		this.StringData = stringData;
	public ClassConstructor(int intData) =>
		this.IntData = intData;

	public virtual int NoParameters() => default;

	public int IntData { get; }
	public string? StringData { get; }
}

public class ClassRequiredConstructor
{
	[SetsRequiredMembers]
	public ClassRequiredConstructor() { }

	public virtual void DoRequired() { }
}

// NOT adding [KnockOff<ClassRequiredConstructor>] — Gap #11: [SetsRequiredMembers] not copied to generated constructors
// NOT adding [KnockOff<ClassConstructorWithSpecialParameters>] — Gap #10: ref/out/params constructor params not forwarded
[KnockOff<ClassConstructor>]
internal static partial class ClassConstructorTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #11: [SetsRequiredMembers] not copied to generated constructors — generator produces CS9039")]
	public static void CreateRequiredConstructor()
	{
		// Cannot add [KnockOff<ClassRequiredConstructor>] — code below won't compile without it
		/*
		var stub = new Stubs.ClassRequiredConstructor();
		stub.DoRequired.Call(() => { }).Verifiable();
		stub.Strict();

		ClassRequiredConstructor mock = stub.Object;
		mock.DoRequired();

		stub.Verify();
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #10: Constructor ref/out/params not forwarded — generator produces CS1620/CS1503")]
	public static void CreateSpecialConstructor()
	{
		// Cannot add [KnockOff<ClassConstructorWithSpecialParameters>] — code below won't compile without it
		/*
		var bValue = "b";
		var d1Value = "d1";
		var d2Value = "d2";

		var stub = new Stubs.ClassConstructorWithSpecialParameters(2, ref bValue, out var cValue, d1Value, d2Value);
		stub.Foo.Call(() => { }).Verifiable();
		stub.Strict();

		ClassConstructorWithSpecialParameters mock = stub.Object;
		mock.Foo();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(mock.A, Is.EqualTo(2));
			Assert.That(mock.B, Is.EqualTo("b"));
			Assert.That(mock.C, Is.EqualTo("42"));
			Assert.That(cValue, Is.EqualTo("42"));
			Assert.That(mock.D, Is.EquivalentTo([d1Value, d2Value]));
		}

		stub.Verify();
		*/
	}

	[Test]
	[Ignore("KNOCKOFF GAP #10: Constructor ref/out/params not forwarded — generator produces CS1620/CS1503")]
	public static void MakeSpecialConstructor()
	{
		// Cannot add [KnockOff<ClassConstructorWithSpecialParameters>] — code below won't compile without it
		/*
		var bValue = "b";
		var d1Value = "d1";
		var d2Value = "d2";

		var stub = new Stubs.ClassConstructorWithSpecialParameters(2, ref bValue, out var cValue, d1Value, d2Value);
		ClassConstructorWithSpecialParameters mock = stub.Object;

		using (Assert.EnterMultipleScope())
		{
			Assert.That(mock.A, Is.EqualTo(2));
			Assert.That(mock.B, Is.EqualTo("b"));
			Assert.That(mock.C, Is.EqualTo("42"));
			Assert.That(cValue, Is.EqualTo("42"));
			Assert.That(mock.D, Is.EquivalentTo([d1Value, d2Value]));
		}
		*/
	}

	[Test]
	public static void CreateWithNoParametersAndPublicConstructor()
	{
		var stub = new Stubs.ClassConstructor(3);
		stub.NoParameters.Return(() => default(int)).Verifiable();
		stub.Strict();

		ClassConstructor mock = stub.Object;
		var value = mock.NoParameters();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(mock.IntData, Is.EqualTo(3));
			Assert.That(mock.StringData, Is.Null);
		}

		stub.Verify();
	}

	[Test]
	public static void MakeWithNoParametersAndPublicConstructor()
	{
		var stub = new Stubs.ClassConstructor(3);
		ClassConstructor mock = stub.Object;
		var value = mock.NoParameters();

		Assert.That(value, Is.Default);
	}

	[Test]
	public static void CreateWithNoParametersAndProtectedConstructor()
	{
		var stub = new Stubs.ClassConstructor("b");
		stub.NoParameters.Return(() => default(int)).Verifiable();
		stub.Strict();

		ClassConstructor mock = stub.Object;
		var value = mock.NoParameters();

		using (Assert.EnterMultipleScope())
		{
			Assert.That(mock.IntData, Is.Default);
			Assert.That(mock.StringData, Is.EqualTo("b"));
		}

		stub.Verify();
	}

	[Test]
	public static void MakeWithNoParametersAndProtectedConstructor()
	{
		var stub = new Stubs.ClassConstructor("b");
		ClassConstructor mock = stub.Object;
		var value = mock.NoParameters();

		Assert.That(value, Is.Default);
	}
}
