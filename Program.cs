using XpertBackend.Infrastructure.TheCatApi;
using XpertBackend.Services.Implementations;
using XpertBackend.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// HttpClient para TheCatApi
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<ITheCatApiClient, TheCatApiClient>();

// Registrar servicios de dominio (CatsService, ImagesService, UsersService, etc.)
builder.Services.AddScoped<ICatsService, CatsService>();
builder.Services.AddScoped<IImagesService, ImagesService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Endpoints de gatos (razas)
var breedsGroup = app.MapGroup("/breeds");

// GET /breeds - lista de razas
breedsGroup.MapGet("/", async (ICatsService catsService) =>
    {
        var breeds = await catsService.GetBreedsAsync();
        return Results.Ok(breeds);
    })
    .WithName("GetBreeds")
    .WithOpenApi();

// GET /breeds/{breedId} - una raza específica
breedsGroup.MapGet("/{breedId}", async (string breedId, ICatsService catsService) =>
    {
        var breed = await catsService.GetBreedByIdAsync(breedId);
        return breed is not null ? Results.Ok(breed) : Results.NotFound();
    })
    .WithName("GetBreedById")
    .WithOpenApi();

// GET /breeds/search?q=... - búsqueda de razas
breedsGroup.MapGet("/search", async (string q, ICatsService catsService) =>
    {
        var breeds = await catsService.SearchBreedsAsync(q);
        return Results.Ok(breeds);
    })
    .WithName("SearchBreeds")
    .WithOpenApi();

// Endpoint de imágenes por raza
// GET /imagesbybreedid?breed_id=abys
app.MapGet("/imagesbybreedid", async (string breed_id, IImagesService imagesService) =>
    {
        var images = await imagesService.GetImagesByBreedIdAsync(breed_id);
        return Results.Ok(images);
    })
    .WithName("GetImagesByBreedId")
    .WithOpenApi();

app.Run();