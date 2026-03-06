using Microsoft.EntityFrameworkCore;
using UserService.Api.Domain;

namespace UserService.Api.Data;

public class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var user = modelBuilder.Entity<User>();

        user.HasKey(x => x.Id);
        user.Property(x => x.Username).HasMaxLength(64).IsRequired();
        user.Property(x => x.Email).HasMaxLength(256).IsRequired();
        user.Property(x => x.FullName).HasMaxLength(256).IsRequired();
        user.Property(x => x.IsActive).IsRequired();

        user.HasIndex(x => x.Username).IsUnique();
        user.HasIndex(x => x.Email).IsUnique();
    }
}