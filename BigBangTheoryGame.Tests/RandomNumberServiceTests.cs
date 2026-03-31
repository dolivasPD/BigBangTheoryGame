using System.Net;
using System.Text;
using BigBangTheoryGame.Infrastructure.Services;
using BigBangTheoryGame.Infrastructure.Settings;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace BigBangTheoryGame.Tests;

public class RandomNumberServiceTests
{
    private static RandomNumberService CreateService(HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler);
        var options = Options.Create(new ExternalServicesOptions
        {
            RandomNumberUrl = "https://example.com/random"
        });
        return new RandomNumberService(httpClient, options, NullLogger<RandomNumberService>.Instance);
    }

    [Fact]
    public async Task GetRandomNumberAsync_ReturnsNumberFromExternalService()
    {
        var handler = new StaticResponseHandler(HttpStatusCode.OK, """{"random_number":42}""");
        var svc = CreateService(handler);

        var result = await svc.GetRandomNumberAsync();

        Assert.Equal(42, result);
    }

    [Fact]
    public async Task GetRandomNumberAsync_FallsBackToLocalRandom_WhenServiceFails()
    {
        var handler = new StaticResponseHandler(HttpStatusCode.ServiceUnavailable, string.Empty);
        var svc = CreateService(handler);

        var result = await svc.GetRandomNumberAsync();

        Assert.InRange(result, 1, 100);
    }

    [Fact]
    public async Task GetRandomNumberAsync_FallsBackToLocalRandom_WhenResponseOutOfRange()
    {
        var handler = new StaticResponseHandler(HttpStatusCode.OK, """{"random_number":0}""");
        var svc = CreateService(handler);

        var result = await svc.GetRandomNumberAsync();

        Assert.InRange(result, 1, 100);
    }

    private sealed class StaticResponseHandler(HttpStatusCode statusCode, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }
}
