using Microsoft.EntityFrameworkCore;
using RoleService.Api.Domain;

namespace RoleService.Api.Data;

public sealed class RoleDbContext : DbContext
{
    public RoleDbContext(DbContextOptions<RoleDbContext> options) : base(options) { }
    public DbSet<UserRole> Roles => Set<UserRole>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var r = modelBuilder.Entity<UserRole>();

        r.HasKey(x => x.Id);
        r.Property(x => x.RoleName).HasMaxLength(64).IsRequired(); //başka bi servis dbye yazabilir, o yüzden kalacak.
        r.HasIndex(x => new { x.UserId, x.RoleName }).IsUnique();
    }
}