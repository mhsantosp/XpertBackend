using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using XpertBackend.Models.Cats;

namespace XpertBackend.Infrastructure.TheCatApi;

/// <summary>
/// HTTP client implementation that talks to https://api.thecatapi.com/v1
/// and maps responses into our domain models.
/// </summary>
public class TheCatApiClient : ITheCatApiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public TheCatApiClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;

        var baseUrl = configuration["TheCatApi:BaseUrl"] ?? "https://api.thecatapi.com/v1";

        // Aseguramos que la URL base termine en "/v1/" para que las rutas relativas
        // (por ejemplo "breeds") se resuelvan como "https://api.thecatapi.com/v1/breeds".
        if (!baseUrl.EndsWith("/", StringComparison.Ordinal))
        {
            baseUrl += "/";
        }

        _httpClient.BaseAddress = new Uri(baseUrl);

        _apiKey = configuration["TheCatApi:ApiKey"] ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(_apiKey))
        {
            _httpClient.DefaultRequestHeaders.Add("x-api-key", _apiKey);
        }
    }

    public async Task<IEnumerable<CatBreed>> GetBreedsAsync()
    {
        // Important: use relative path without leading slash so BaseAddress ".../v1" is preserved
        var breeds = await _httpClient.GetFromJsonAsync<List<CatBreed>>("breeds", JsonOptions())
                     ?? new List<CatBreed>();
        return breeds;
    }

    public async Task<CatBreed?> GetBreedByIdAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;

        // TheCatApi does not always expose /breeds/{id} directly.
        // Simple approach: fetch all and filter client-side.
        var breeds = await GetBreedsAsync();
        return breeds.FirstOrDefault(b => string.Equals(b.Id, id, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<CatBreed>> SearchBreedsAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Array.Empty<CatBreed>();
        }

        var endpoint = $"breeds/search?q={Uri.EscapeDataString(query)}";
        var breeds = await _httpClient.GetFromJsonAsync<List<CatBreed>>(endpoint, JsonOptions())
                     ?? new List<CatBreed>();
        return breeds;
    }

    public async Task<IEnumerable<CatImage>> GetImagesByBreedIdAsync(string breedId)
    {
        if (string.IsNullOrWhiteSpace(breedId))
        {
            return Array.Empty<CatImage>();
        }

        // Use images/search endpoint with breed_ids filter
        var endpoint = $"images/search?breed_ids={Uri.EscapeDataString(breedId)}&limit=10";

        var images = await _httpClient.GetFromJsonAsync<List<CatImage>>(endpoint, JsonOptions())
                     ?? new List<CatImage>();

        // Ensure BreedId is set if TheCatApi response omits it
        foreach (var img in images)
        {
            if (string.IsNullOrEmpty(img.BreedId))
            {
                img.BreedId = breedId;
            }
        }

        return images;
    }

    private static JsonSerializerOptions JsonOptions()
        => new()
        {
            PropertyNameCaseInsensitive = true
        };
}
