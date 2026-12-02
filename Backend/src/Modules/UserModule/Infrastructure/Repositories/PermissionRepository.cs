using Microsoft.EntityFrameworkCore;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Repositories;

public class PermissionRepository(UserDbContext _context) : IPermissionRepository
{
    public async Task<ICollection<Permission>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.permissions.Include(permission => permission.RolesPermission).ToListAsync(cancellationToken);
    }
    public async Task<Permission?> GetAsync(Guid id)
    {
        return await _context.permissions.Include(permission => permission.RolesPermission).FirstOrDefaultAsync(permisison => permisison.Id == id);
    }
    public async Task<Permission?> GetByTitleAsync(string title)
    {
        return await _context.permissions.Include(permission => permission.RolesPermission).FirstOrDefaultAsync(permisison => permisison.Title == title);
    }
    public async Task<bool> ExistsByTitleAsync(string title)
    {
        return await _context.permissions.AnyAsync(permisison => permisison.Title == title);
    }
    
}
