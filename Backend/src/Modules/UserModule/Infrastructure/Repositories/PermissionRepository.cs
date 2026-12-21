using Microsoft.EntityFrameworkCore;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Repositories;

public class PermissionRepository(UserDbContext _context) : IPermissionRepository
{
    public async Task<ICollection<Permission>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Permissions.Include(permission => permission.RolesPermission).ToListAsync(cancellationToken);
    }
    public async Task<Permission?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Permissions.Include(permission => permission.RolesPermission).ThenInclude(rp => rp.Role).FirstOrDefaultAsync(permisison => permisison.Id == id, cancellationToken);
    }
    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.Permissions.AnyAsync(permission => permission.Id == id, cancellationToken);
    }

    public async Task<Permission?> GetByTitleAsync(string title, CancellationToken cancellationToken = default)
    {
        return await _context.Permissions.Include(permission => permission.RolesPermission).ThenInclude(rp => rp.Role).FirstOrDefaultAsync(permisison => permisison.Title == title, cancellationToken);
    }
    public async Task<bool> ExistsByTitleAsync(string title)
    {
        return await _context.Permissions.AnyAsync(permisison => permisison.Title == title);
    }

}
