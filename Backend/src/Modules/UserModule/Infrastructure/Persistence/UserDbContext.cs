using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserModule.Domain.Entities;

namespace UserModule.Infrastructure.Persistence;

public class UserDbContext : IdentityDbContext<User>
{
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
    {
    }
    public DbSet<Role> roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolesPemessions => Set<RolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    // ? فنكشن جاهة من IdentityDbContext بتخليني اتحكم في Configration
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Owned<Address>();

        builder.Entity<User>()
            .OwnsOne(user => user.Address);

        builder.ApplyConfigurationsFromAssembly(
            typeof(UserDbContext).Assembly);
    }

}
