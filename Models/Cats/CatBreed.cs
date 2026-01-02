
namespace XpertBackend.Models.Cats;

/// <summary>
/// Domain model representing a cat breed as exposed by our API.
/// This is a simplified projection of TheCatApi response.
/// </summary>
public class CatBreed
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Origin { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Temperament { get; set; } = string.Empty;

    public string LifeSpan { get; set; } = string.Empty; // e.g. "12 - 15"
}

