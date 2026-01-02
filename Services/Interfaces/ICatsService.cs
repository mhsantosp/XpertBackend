using System.Collections.Generic;
using System.Threading.Tasks;
using XpertBackend.Models.Cats;

namespace XpertBackend.Services.Interfaces;

public interface ICatsService
{
    Task<IEnumerable<CatBreed>> GetBreedsAsync();

    Task<CatBreed?> GetBreedByIdAsync(string id);

    Task<IEnumerable<CatBreed>> SearchBreedsAsync(string query);
}