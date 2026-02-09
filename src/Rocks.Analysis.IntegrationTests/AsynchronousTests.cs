using KnockOff;
using NUnit.Framework;
using System.Runtime.CompilerServices;

namespace Rocks.Analysis.IntegrationTests.AsynchronousTestTypes;

public class AsyncEnumeration
{
	public virtual async IAsyncEnumerable<string> GetRecordsAsync(
		[EnumeratorCancellation] CancellationToken cancellationToken = default)
	{
#pragma warning disable CA2007 // Consider calling ConfigureAwait on the awaited task
		await Task.CompletedTask;
#pragma warning restore CA2007 // Consider calling ConfigureAwait on the awaited task
		yield return "y";
	}
}

public interface IAmAsynchronous
{
	Task FooAsync();
	ValueTask ValueFooAsync();
	Task<int> FooReturnAsync();
	ValueTask<int> ValueFooReturnAsync();
}

[KnockOff<AsyncEnumeration>]
[KnockOff<IAmAsynchronous>]
internal static partial class AsynchronousTests
{
	[Test]
	public static async Task CreateAsyncInteratorAsync()
	{
		static async IAsyncEnumerable<string> ReturnsAsyncIterator()
		{
#pragma warning disable CA2007 // Consider calling ConfigureAwait on the awaited task
			await Task.CompletedTask;
#pragma warning restore CA2007 // Consider calling ConfigureAwait on the awaited task
			yield return "x";
		}

		var stub = new Stubs.AsyncEnumeration();
		stub.GetRecordsAsync.Return(ReturnsAsyncIterator());
		var mock = stub.Object;

		var values = new List<string>();

		await foreach (var value in mock.GetRecordsAsync())
		{
			values.Add(value);
		}

		using (Assert.EnterMultipleScope())
		{
			Assert.That(values, Has.Count.EqualTo(1));
			Assert.That(values[0], Is.EqualTo("x"));
		}
	}

	[Test]
	public static async Task CreateAsynchronousMethodsAsync()
	{
		const int returnValue = 3;
		var stub = new Stubs.IAmAsynchronous();
		stub.FooAsync.Return(() => { });
		stub.FooReturnAsync.Return(returnValue);
		stub.ValueFooAsync.Return(() => { });
		stub.ValueFooReturnAsync.Return(returnValue);

		IAmAsynchronous mock = stub;
		await mock.FooAsync().ConfigureAwait(false);
		var value = await mock.FooReturnAsync().ConfigureAwait(false);
		await mock.ValueFooAsync().ConfigureAwait(false);
		var valueValue = await mock.ValueFooReturnAsync().ConfigureAwait(false);

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.EqualTo(returnValue));
			Assert.That(valueValue, Is.EqualTo(returnValue));
		}
	}

	[Test]
	public static async Task CreateAsynchronousMethodsWithAsyncCallbackAsync()
	{
		var stub = new Stubs.IAmAsynchronous();
		stub.FooAsync.Return(async () => await Task.Delay(10).ConfigureAwait(false));
		stub.FooReturnAsync.Return(async () =>
		{
			await Task.Delay(10).ConfigureAwait(false);
			return 3;
		});

		IAmAsynchronous mock = stub;
		await mock.FooAsync().ConfigureAwait(false);
		var value = await mock.FooReturnAsync().ConfigureAwait(false);

		Assert.That(value, Is.EqualTo(3));
	}

	[Test]
	public static async Task MakeAsynchronousMethodsAsync()
	{
		var stub = new Stubs.IAmAsynchronous();
		IAmAsynchronous mock = stub;
		await mock.FooAsync().ConfigureAwait(false);
		var value = await mock.FooReturnAsync().ConfigureAwait(false);
		await mock.ValueFooAsync().ConfigureAwait(false);
		var valueValue = await mock.ValueFooReturnAsync().ConfigureAwait(false);

		using (Assert.EnterMultipleScope())
		{
			Assert.That(value, Is.Default);
			Assert.That(valueValue, Is.Default);
		}
	}
}
