using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Repositories;

public class RoleCommandRepository : IRoleCommandRepository
{
    private readonly UserDbContext _context;
    public RoleCommandRepository(UserDbContext context)
    {
        _context = context;
    }

    public void Add(Role role)
    {
        ArgumentNullException.ThrowIfNull(role);
        _context.roles.Add(role);
    }

    public void Remove(Role role)
    {
        ArgumentNullException.ThrowIfNull(role);
        _context.roles.Remove(role);
    }
    
}