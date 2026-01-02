using System.Collections.Generic;
using System.Threading.Tasks;
using XpertBackend.Infrastructure.TheCatApi;
using XpertBackend.Models.Cats;
using XpertBackend.Services.Interfaces;

namespace XpertBackend.Services.Implementations;

/// <summary>
/// Domain service for cat images, filtered by breed.
/// </summary>
public class ImagesService : IImagesService
{
    private readonly ITheCatApiClient _theCatApiClient;

    public ImagesService(ITheCatApiClient theCatApiClient)
    {
        _theCatApiClient = theCatApiClient;
    }

    public Task<IEnumerable<CatImage>> GetImagesByBreedIdAsync(string breedId)
        => _theCatApiClient.GetImagesByBreedIdAsync(breedId);
}
