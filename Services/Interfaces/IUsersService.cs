using System.Threading.Tasks;
using XpertBackend.Models.Users;

namespace XpertBackend.Services.Interfaces;

public interface IUsersService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<RegisterResponse?> RegisterAsync(RegisterRequest request);
}
