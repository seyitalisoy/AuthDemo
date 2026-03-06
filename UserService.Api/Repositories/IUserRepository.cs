using UserService.Api.Domain;

namespace UserService.Api.Repositories;

public interface IUserRepository
{
    Task<User> AddAsync(User user, CancellationToken ct);
    Task<User?> GetByIdAsync(int id, CancellationToken ct);
    Task<List<User>> ListAsync(CancellationToken ct);
    Task<bool> UsernameExistsAsync(string username, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
}