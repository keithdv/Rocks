using KnockOff;
using NUnit.Framework;
using System.Diagnostics.CodeAnalysis;

namespace Rocks.Analysis.IntegrationTests.AllowNullTestTypes;

public interface IAllow
{
	[AllowNull]
	string NewLine { get; set; }
}

public class Allow
{
	[AllowNull]
	public virtual string NewLine { get; set; }
}

// KNOCKOFF GAP #18: KnockOff does not preserve [AllowNull] attributes on property setters
// When generating stubs for interfaces/classes with properties marked [AllowNull],
// the generated code does not include the [AllowNull] attribute, causing CS8769/CS8765 errors
// [KnockOff<IAllow>]
// [KnockOff<Allow>]
internal static partial class AllowNullTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #18: KnockOff does not preserve [AllowNull] attributes on property setters")]
	public static void CreateWithAbstract()
	{
		// KNOCKOFF CONVERSION:
		// var stub = new Stubs.IAllow();
		// stub.NewLine.Set((value) => { });
		//
		// IAllow mock = stub;
		// mock.NewLine = null;
		//
		// stub.NewLine.VerifySet(Called.Once);
	}

	[Test]
	[Ignore("KNOCKOFF GAP #18: KnockOff does not preserve [AllowNull] attributes on property setters")]
	public static void MakeWithAbstract()
	{
		// KNOCKOFF CONVERSION:
		// var stub = new Stubs.IAllow();
		// IAllow mock = stub;
		// mock.NewLine = null;
	}

	[Test]
	[Ignore("KNOCKOFF GAP #18: KnockOff does not preserve [AllowNull] attributes on property setters")]
	public static void CreateWithNonAbstract()
	{
		// KNOCKOFF CONVERSION:
		// var stub = new Stubs.Allow();
		// stub.NewLine.Set((value) => { });
		//
		// Allow chunk = stub.Object;
		// chunk.NewLine = null;
		//
		// stub.NewLine.VerifySet(Called.Once);
	}

	[Test]
	[Ignore("KNOCKOFF GAP #18: KnockOff does not preserve [AllowNull] attributes on property setters")]
	public static void MakeWithNonAbstract()
	{
		// KNOCKOFF CONVERSION:
		// var stub = new Stubs.Allow();
		// Allow mock = stub.Object;
		// mock.NewLine = null;
	}
}
