using System.Collections.Generic;
using System.Threading.Tasks;
using XpertBackend.Models.Cats;

namespace XpertBackend.Services.Interfaces;

public interface IImagesService
{
    Task<IEnumerable<CatImage>> GetImagesByBreedIdAsync(string breedId);
}