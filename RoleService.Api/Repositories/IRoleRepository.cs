using RoleService.Api.Domain;

namespace RoleService.Api.Repositories;

public interface IRoleRepository
{
    Task<UserRole> AddAsync(UserRole userRole, CancellationToken ct);
    Task<bool> RoleExistsAsync(int userId, string roleName, CancellationToken ct);
}