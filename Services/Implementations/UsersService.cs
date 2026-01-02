using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using XpertBackend.Infrastructure.Mongo;
using XpertBackend.Models.Users;
using XpertBackend.Services.Interfaces;

namespace XpertBackend.Services.Implementations;

public class UsersService : IUsersService
{
    private readonly IUserRepository _userRepository;

    public UsersService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return null;
        }

        var user = await _userRepository.GetByUsernameAsync(request.Username);
        if (user is null)
        {
            return null;
        }

        var providedHash = HashPassword(request.Password);
        if (!string.Equals(user.PasswordHash, providedHash, StringComparison.Ordinal))
        {
            return null;
        }

        return new LoginResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Token = $"mock-token-{user.Username}"
        };
    }

    public async Task<RegisterResponse?> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return null;
        }

        var existing = await _userRepository.GetByUsernameAsync(request.Username);
        if (existing is not null)
        {
            // Ya existe usuario con ese username
            return null;
        }

        var newUser = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = HashPassword(request.Password)
        };

        await _userRepository.CreateAsync(newUser);

        return new RegisterResponse
        {
            Id = newUser.Id,
            Username = newUser.Username,
            Email = newUser.Email
        };
    }

    private static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}
