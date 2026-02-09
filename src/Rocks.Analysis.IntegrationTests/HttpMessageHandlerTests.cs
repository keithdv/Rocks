using KnockOff;
using NUnit.Framework;
using System.Net;

namespace Rocks.Analysis.IntegrationTests;

[KnockOff<HttpMessageHandler>]
internal static partial class HttpMessageHandlerTests
{
	[Test]
	public static async Task CreateAsync()
	{
		using var response = new HttpResponseMessage
		{
			StatusCode = HttpStatusCode.OK,
			Content = new StringContent("OK")
		};
		var stub = new Stubs.HttpMessageHandler();
#pragma warning disable CA2025 // Do not pass 'IDisposable' instances into unawaited tasks
		stub.SendAsync.Return((request, ct) => Task.FromResult(response));
#pragma warning restore CA2025 // Do not pass 'IDisposable' instances into unawaited tasks

		using var mock = stub.Object;
		using var client = new HttpClient(mock);
		var getResponse = await client.GetAsync(new Uri("https://localhost.com")).ConfigureAwait(false);

		using (Assert.EnterMultipleScope())
		{
			Assert.That(getResponse.StatusCode, Is.EqualTo(response.StatusCode));
			Assert.That(getResponse.Content, Is.EqualTo(response.Content));
		}
	}
}
