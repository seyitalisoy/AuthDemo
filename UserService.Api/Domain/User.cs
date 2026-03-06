using UserService.Api.Domain.Base;

namespace UserService.Api.Domain;

public class User:BaseEntity
{
    public string Username { get; set; } 
    public string Email { get; set; } 
    public string FullName { get; set; } 
    public bool IsActive { get; set; } 
}