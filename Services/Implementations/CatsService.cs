using System.Collections.Generic;
using System.Threading.Tasks;
using XpertBackend.Infrastructure.TheCatApi;
using XpertBackend.Models.Cats;
using XpertBackend.Services.Interfaces;

namespace XpertBackend.Services.Implementations;

/// <summary>
/// Domain service for cat breeds. It delegates HTTP details to ITheCatApiClient.
/// </summary>
public class CatsService : ICatsService
{
    private readonly ITheCatApiClient _theCatApiClient;

    public CatsService(ITheCatApiClient theCatApiClient)
    {
        _theCatApiClient = theCatApiClient;
    }

    public Task<IEnumerable<CatBreed>> GetBreedsAsync()
        => _theCatApiClient.GetBreedsAsync();

    public Task<CatBreed?> GetBreedByIdAsync(string id)
        => _theCatApiClient.GetBreedByIdAsync(id);

    public Task<IEnumerable<CatBreed>> SearchBreedsAsync(string query)
        => _theCatApiClient.SearchBreedsAsync(query);
}
