using Microsoft.EntityFrameworkCore;
using UserService.Api.Data;
using UserService.Api.Domain;

namespace UserService.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UserDbContext _db;

    public UserRepository(UserDbContext db) => _db = db;

    public async Task<User> AddAsync(User user, CancellationToken ct)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return user;
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken ct) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<User>> ListAsync(CancellationToken ct) =>
        _db.Users.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public Task<bool> UsernameExistsAsync(string username, CancellationToken ct) =>
        _db.Users.AnyAsync(x => x.Username == username, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct) =>
        _db.Users.AnyAsync(x => x.Email == email, ct);
}
