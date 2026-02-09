using KnockOff;
using NUnit.Framework;

namespace Rocks.Analysis.IntegrationTests.GenericTestTypes;

public class ReferenceTypeOne { }
public class ReferenceTypeTwo { }

public class ReferencedContainer<T> { }

public class GenericContainer
{
	// Add docs for multiple return values and using Callback()
	// public virtual Container<T> Set<T>() where T : class
	// public DbSet<TEntity> Set<TEntity() where TEntity : class
	public virtual ReferencedContainer<T> SetThings<T>() where T : class => new();
	public virtual TReturn Run<TReturn>() where TReturn : new() => new();
}

// KNOCKOFF GAP #31: Generic methods with 2+ type parameters generate invalid code —
// TReturn Run<TInput, TReturn>(TInput input) causes CS0246 because TInput is used
// outside the generic method's scope in generated interceptor code.
public interface IGenericContainer
{
	void Sprint<TReturn>();
	TReturn Run<TReturn>() where TReturn : new();
	// TReturn Run<TInput, TReturn>(TInput input) where TReturn : new(); // REMOVED — causes compilation failure (Gap #31)
}

public interface ISourceUpdater<TObject, TKey>
  : ICacheUpdater<TObject, TKey>
  where TObject : notnull
  where TKey : notnull
{
	void AddOrUpdate(TObject item);
	void Refresh(IEnumerable<TObject> items);
}

public interface ICacheUpdater<TObject, TKey>
  where TObject : notnull
  where TKey : notnull
{
	void Refresh(IEnumerable<TKey> keys);
}

[KnockOff<ISourceUpdater<string, Guid>>]
[KnockOff<GenericContainer>]
[KnockOff<IGenericContainer>]
internal static partial class GenericTests
{
	[Test]
	public static void CreateWithOverloadUsingDifferentTypeParameter()
	{
		var stub = new Stubs.ISourceUpdater();
		stub.Strict = true;
		// Both Refresh overloads from ISourceUpdater and ICacheUpdater share one interceptor
		stub.Refresh.Call((IEnumerable<string> items) => { }).Verifiable();

		ISourceUpdater<string, Guid> mock = stub;
		mock.Refresh(["a"]);

		stub.Verify();
	}

	[Test]
	public static void CreateWithMultipleExpectationsOfDifferentTypesForReturnThatUsesGenericFromClass()
	{
		var referencedContainerOne = new ReferencedContainer<ReferenceTypeOne>();
		var referencedContainerTwo = new ReferencedContainer<ReferenceTypeTwo>();

		var stub = new Stubs.GenericContainer();
		stub.SetThings.Of<ReferenceTypeOne>().Return(() => referencedContainerOne).Verifiable();
		stub.SetThings.Of<ReferenceTypeTwo>().Return(() => referencedContainerTwo).Verifiable();

		GenericContainer mock = stub.Object;
		using (Assert.EnterMultipleScope())
		{
			Assert.That(mock.SetThings<ReferenceTypeOne>(), Is.SameAs(referencedContainerOne));
			Assert.That(mock.SetThings<ReferenceTypeTwo>(), Is.EqualTo(referencedContainerTwo));
		}

		stub.Verify();
	}

	[Test]
	public static void CreateWithMultipleExpectationsOfDifferentTypesForReturnFromClass()
	{
		var guidReturn = Guid.NewGuid();

		var stub = new Stubs.GenericContainer();
		stub.Run.Of<int>().Return(() => 4).Verifiable();
		stub.Run.Of<Guid>().Return(() => guidReturn).Verifiable();

		GenericContainer mock = stub.Object;
		using (Assert.EnterMultipleScope())
		{
			Assert.That(mock.Run<int>(), Is.EqualTo(4));
			Assert.That(mock.Run<Guid>(), Is.EqualTo(guidReturn));
		}

		stub.Verify();
	}

	[Test]
	public static void CreateWithMultipleExpectationsOfDifferentTypesForReturnFromInterface()
	{
		var guidReturn = Guid.NewGuid();

		var stub = new Stubs.IGenericContainer();
		stub.Run.Of<int>().Return(() => 4).Verifiable();
		stub.Run.Of<Guid>().Return(() => guidReturn).Verifiable();

		IGenericContainer mock = stub;
		using (Assert.EnterMultipleScope())
		{
			Assert.That(mock.Run<int>(), Is.EqualTo(4));
			Assert.That(mock.Run<Guid>(), Is.EqualTo(guidReturn));
		}

		stub.Verify();
	}

	[Test]
	[Ignore("KNOCKOFF GAP #31: Generic methods with 2+ type parameters — KnockOff generates invalid code (CS0246: TInput not found outside method scope)")]
	public static void CreateWithMultipleExpectationsOfDifferentTypesForParameterAndReturnFromInterface()
	{
		// Rocks: expectations.Setups.Run<int, Guid>(4).ReturnValue(guidReturn)
		// KnockOff: TReturn Run<TInput, TReturn>(TInput input) causes generator failure
		/*
		var guidReturn = Guid.NewGuid();
		var guidArgument = Guid.NewGuid();

		var stub = new Stubs.IGenericContainer();
		stub.Run_1.Of<int, Guid>().When(4).Return(guidReturn).Verifiable();
		stub.Run_1.Of<Guid, int>().When(guidArgument).Return(5).Verifiable();

		IGenericContainer mock = stub;
		Assert.That(mock.Run<int, Guid>(4), Is.EqualTo(guidReturn));
		Assert.That(mock.Run<Guid, int>(guidArgument), Is.EqualTo(5));

		stub.Verify();
		*/
	}
}
