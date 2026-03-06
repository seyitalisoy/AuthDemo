using System.Net;

namespace RoleService.Api.Clients;

public class UserServiceClient : IUserServiceClient
{
    private readonly HttpClient _http;

    public UserServiceClient(HttpClient http) => _http = http;

    public async Task<UserDto?> GetUserByIdAsync(int id, CancellationToken ct)
    {
        using var res = await _http.GetAsync($"/api/users/{id}", ct);

        if (res.StatusCode == HttpStatusCode.NotFound)
            return null;

        res.EnsureSuccessStatusCode();

        return await res.Content.ReadFromJsonAsync<UserDto>(cancellationToken: ct);
    }
}