
namespace XpertBackend.Models.Cats;

/// <summary>
/// Domain model representing a cat image returned by TheCatApi.
/// </summary>
public class CatImage
{
    public string Id { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Optional breed identifier associated with this image.
    /// </summary>
    public string? BreedId { get; set; }
}

