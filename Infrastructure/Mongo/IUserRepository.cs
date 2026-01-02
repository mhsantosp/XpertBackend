using System.Threading.Tasks;
using XpertBackend.Models.Users;

namespace XpertBackend.Infrastructure.Mongo;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task CreateAsync(User user);
}
