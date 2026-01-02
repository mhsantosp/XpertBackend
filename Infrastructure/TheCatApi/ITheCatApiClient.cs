using System.Collections.Generic;
using System.Threading.Tasks;
using XpertBackend.Models.Cats;

namespace XpertBackend.Infrastructure.TheCatApi;

public interface ITheCatApiClient
{
    Task<IEnumerable<CatBreed>> GetBreedsAsync();

    Task<CatBreed?> GetBreedByIdAsync(string id);

    Task<IEnumerable<CatBreed>> SearchBreedsAsync(string query);

    Task<IEnumerable<CatImage>> GetImagesByBreedIdAsync(string breedId);
}