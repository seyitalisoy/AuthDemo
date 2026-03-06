using Microsoft.EntityFrameworkCore;
using RoleService.Api.Data;
using RoleService.Api.Domain;

namespace RoleService.Api.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly RoleDbContext _db;

    public RoleRepository(RoleDbContext db) => _db = db;

    public async Task<UserRole> AddAsync(UserRole userRole, CancellationToken ct)
    {
        _db.Roles.Add(userRole);
        await _db.SaveChangesAsync(ct);
        return userRole;
    }

    public Task<bool> RoleExistsAsync(int userId, string roleName, CancellationToken ct) =>
        _db.Roles.AsNoTracking().AnyAsync(x => x.UserId == userId && x.RoleName == roleName, ct);
}
