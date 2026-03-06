using RoleService.Api.Domain.Base;

namespace RoleService.Api.Domain;

public class UserRole:BaseEntity
{
    public int UserId { get; set; }
    public string RoleName { get; set; } 
}