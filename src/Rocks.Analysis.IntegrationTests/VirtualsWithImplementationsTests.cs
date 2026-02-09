using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.VirtualsWithImplementationsTestTypes;

public interface IIndexerPolygon
{
	int SideLength { get; }

	double this[int numberOfSides] => this.SideLength * numberOfSides;
}

public interface IMethodPolygon
{
	int NumberOfSides { get; }
	int SideLength { get; }

	double GetPerimeter() => this.SideLength * this.NumberOfSides;
}

public interface IPropertyPolygon
{
	int NumberOfSides { get; }
	int SideLength { get; }

	double Perimeter => this.SideLength * this.NumberOfSides;
}

public class IndexerPolygon
{
	public virtual int SideLength { get; }

	public virtual double this[int numberOfSides] => this.SideLength * numberOfSides;
}

public class MethodPolygon
{
	public virtual int NumberOfSides { get; }
	public virtual int SideLength { get; }

	public virtual double GetPerimeter() => this.SideLength * this.NumberOfSides;
}

public class PropertyPolygon
{
	public virtual int NumberOfSides { get; }
	public virtual int SideLength { get; }

	public virtual double Perimeter => this.SideLength * this.NumberOfSides;
}

[KnockOff<IIndexerPolygon>]
[KnockOff<IMethodPolygon>]
[KnockOff<IPropertyPolygon>]
[KnockOff<IndexerPolygon>]
[KnockOff<MethodPolygon>]
[KnockOff<PropertyPolygon>]
internal static partial class VirtualsWithImplementationsTests
{
	[Test]
	[Ignore("KNOCKOFF GAP #12: DIMs not executed — KnockOff returns default(T) instead of calling the DIM")]
	public static void CallVirtualIndexerOnInterfaceWithNoExpectation()
	{
		var stub = new Stubs.IIndexerPolygon();
		stub.SideLength.Get(3);

		IIndexerPolygon mock = stub;
		// DIM: double this[int numberOfSides] => this.SideLength * numberOfSides;
		// Expected: 15 (3 * 5), but KnockOff returns 0.0 (default)
		Assert.That(mock[5], Is.EqualTo(15));
	}

	[Test]
	[Ignore("KNOCKOFF GAP #12: DIMs not executed — KnockOff returns default(T) instead of calling the DIM")]
	public static void CallVirtualMethodOnInterfaceWithNoExpectation()
	{
		var stub = new Stubs.IMethodPolygon();
		stub.SideLength.Get(3);
		stub.NumberOfSides.Get(5);

		IMethodPolygon mock = stub;
		// DIM: double GetPerimeter() => this.SideLength * this.NumberOfSides;
		// Expected: 15 (3 * 5), but KnockOff returns 0.0 (default)
		Assert.That(mock.GetPerimeter(), Is.EqualTo(15));
	}

	[Test]
	[Ignore("KNOCKOFF GAP #12: DIMs not executed — KnockOff returns default(T) instead of calling the DIM")]
	public static void CallVirtualPropertyOnInterfaceWithNoExpectation()
	{
		var stub = new Stubs.IPropertyPolygon();
		stub.SideLength.Get(3);
		stub.NumberOfSides.Get(5);

		IPropertyPolygon mock = stub;
		// DIM: double Perimeter => this.SideLength * this.NumberOfSides;
		// Expected: 15 (3 * 5), but KnockOff returns 0.0 (default)
		Assert.That(mock.Perimeter, Is.EqualTo(15));
	}

	[Test]
	public static void CallVirtualIndexerOnClassWithNoExpectation()
	{
		var stub = new Stubs.IndexerPolygon();
		stub.SideLength.Get(3);

		IndexerPolygon mock = stub.Object;
		Assert.That(mock[5], Is.EqualTo(15));
	}

	[Test]
	public static void CallVirtualMethodOnClassWithNoExpectation()
	{
		var stub = new Stubs.MethodPolygon();
		stub.SideLength.Get(3);
		stub.NumberOfSides.Get(5);

		MethodPolygon mock = stub.Object;
		Assert.That(mock.GetPerimeter(), Is.EqualTo(15));
	}

	[Test]
	public static void CallVirtualPropertyOnClassWithNoExpectation()
	{
		var stub = new Stubs.PropertyPolygon();
		stub.SideLength.Get(3);
		stub.NumberOfSides.Get(5);

		PropertyPolygon mock = stub.Object;
		Assert.That(mock.Perimeter, Is.EqualTo(15));
	}
}
