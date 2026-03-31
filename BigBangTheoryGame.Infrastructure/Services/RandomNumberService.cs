using BigBangTheoryGame.Infrastructure.Services.Interfaces;
using BigBangTheoryGame.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace BigBangTheoryGame.Infrastructure.Services;

public class RandomNumberService(HttpClient httpClient, IOptions<ExternalServicesOptions> options, ILogger<RandomNumberService> logger) : IRandomNumberService
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly string _randomUrl = options.Value.RandomNumberUrl;
    private readonly ILogger<RandomNumberService> _logger = logger;

    public async Task<int> GetRandomNumberAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<RandomNumberResponse>(_randomUrl, cancellationToken);

            if (response?.RandomNumber is >= 1 and <= 100)
                return response.RandomNumber;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Could not reach random number service, using local fallback.");
        }

        return Random.Shared.Next(1, 101);
    }

    private sealed class RandomNumberResponse
    {
        [JsonPropertyName("random_number")]
        public int RandomNumber { get; set; }
    }

}