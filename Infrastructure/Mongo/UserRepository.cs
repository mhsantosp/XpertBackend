using System.Threading.Tasks;
using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using XpertBackend.Models.Users;

namespace XpertBackend.Infrastructure.Mongo;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _usersCollection;

    public UserRepository(IMongoClient mongoClient, IConfiguration configuration)
    {
        var databaseName = configuration["Mongo:DatabaseName"] ?? "XpertCatsDb";
        var collectionName = configuration["Mongo:UsersCollectionName"] ?? "Users";

        var database = mongoClient.GetDatabase(databaseName);
        _usersCollection = database.GetCollection<User>(collectionName);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _usersCollection
            .Find(u => u.Username == username)
            .FirstOrDefaultAsync();
    }

    public async Task CreateAsync(User user)
    {
        await _usersCollection.InsertOneAsync(user);
    }
}
