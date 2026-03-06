namespace RoleService.Api.Clients;

public interface IUserServiceClient
{
    Task<UserDto?> GetUserByIdAsync(int userId, CancellationToken ct);
}