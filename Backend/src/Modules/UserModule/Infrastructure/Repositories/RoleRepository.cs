
using Microsoft.EntityFrameworkCore;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly UserDbContext _context;
    public RoleRepository(UserDbContext context)
    {
        _context = context;
    }

    public async Task<ICollection<Role>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.roles.Include(role => role.RolePermissions).ToListAsync(cancellationToken);
    }
    public async Task<Role?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.roles.Include(role => role.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(role => role.Id == id, cancellationToken);
    }
    public async Task<Role?> GetByTitleAsync(string title)
    {
        return await _context.roles.Include(role => role.RolePermissions).ThenInclude(rp => rp.Permission).FirstOrDefaultAsync(role => role.Title == title);
    }
    public async Task<bool> ExistsByTitleAsync(string title)
    {
        return await _context.roles.AnyAsync(role => role.Title == title);
    }

    public async Task<Role?> FindDefaultRole(CancellationToken cancellationToken = default)
    {
        return await _context.roles.Include(role => role.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(role => role.IsDefault, cancellationToken);
    }
}
