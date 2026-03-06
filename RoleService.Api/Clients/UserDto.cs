namespace RoleService.Api.Clients;

public class UserDto
{
    public int Id { get; init; }
    
    public string Username { get; init; } 
    
    public string Email { get; init; } 
    
    public string FullName { get; init; }
    public bool IsActive { get; init; }
}

